// Lamp of Wisdom™ — Persistent Order Management, Mixed-Order Fulfilment & Transaction Lifecycle Engine

import { SubscriptionTier, BillingFrequency, commercialEngine } from './commercialEngine';
import { CustomPremiumCartQuantities, customSubscriptionEngine } from './customSubscriptionEngine';
import { entitlementEngine } from './entitlementEngine';

export type OrderStatus =
  | 'DRAFT'
  | 'PENDING_PAYMENT'
  | 'PAYMENT_PROCESSING'
  | 'PAID'
  | 'PARTIALLY_FULFILLED'
  | 'FULFILLED'
  | 'PAYMENT_FAILED'
  | 'CANCELLED'
  | 'PARTIALLY_REFUNDED'
  | 'REFUNDED'
  | 'DISPUTED'
  | 'RECONCILIATION_REQUIRED';

export type FulfilmentStatus = 'PENDING' | 'FULFILLED' | 'FAILED' | 'RECONCILIATION_REQUIRED';

export interface OrderItemLine {
  itemId: string;
  productType: 'SUBSCRIPTION' | 'ADD_ON' | 'BOOK_LICENCE';
  productCode: string;
  productName: string;
  productVersion: number;
  priceVersion: number;
  quantity: number;
  unitPriceZAR: number;
  discountZAR: number;
  taxTreatment: string;
  subtotalZAR: number;
  vatZAR: number;
  totalZAR: number;
  billingFrequency: BillingFrequency | 'once-off' | 'annual';
  licenceDurationMonths?: number;
  fulfilmentStatus: FulfilmentStatus;
  fulfilmentError?: string;
}

export interface CommercialOrder {
  orderId: string;
  customerAccountId: string;
  payerId: string;
  beneficiaryId: string;
  cartReferenceId: string;
  orderItems: OrderItemLine[];
  currency: string;
  subtotalZAR: number;
  vatZAR: number;
  totalZAR: number;
  paymentReferences: string[];
  orderStatus: OrderStatus;
  entitlementAllocationStatus: FulfilmentStatus;
  creationTimestamp: string;
  completionTimestamp?: string;
  auditHistory: string[];
  idempotencyKey: string;
}

export class OrderManagementEngine {
  private static instance: OrderManagementEngine;
  private orders: Map<string, CommercialOrder> = new Map();

  static getInstance(): OrderManagementEngine {
    if (!OrderManagementEngine.instance) {
      OrderManagementEngine.instance = new OrderManagementEngine();
    }
    return OrderManagementEngine.instance;
  }

  createOrderFromCustomCart(
    customerAccountId: string,
    payerId: string,
    beneficiaryId: string,
    baseTier: SubscriptionTier,
    billingFrequency: BillingFrequency,
    quantities: CustomPremiumCartQuantities,
    selectedBookIds: string[],
    idempotencyKey: string
  ): CommercialOrder {
    // Check idempotency
    for (const existing of this.orders.values()) {
      if (existing.idempotencyKey === idempotencyKey) {
        return existing;
      }
    }

    const orderId = `ord_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const now = new Date().toISOString();
    const items: OrderItemLine[] = [];

    // 1. Subscription item
    const baseSummary = customSubscriptionEngine.calculateCustomPremiumCart(quantities, baseTier);
    const subGross = billingFrequency === 'annual' ? baseSummary.baseTierPriceZAR * 12 * 0.95 : baseSummary.baseTierPriceZAR;
    const subVat = subGross - (subGross / 1.15);

    items.push({
      itemId: `item_${Date.now()}_sub`,
      productType: 'SUBSCRIPTION',
      productCode: baseTier,
      productName: `Lamp ${baseTier.charAt(0).toUpperCase() + baseTier.slice(1)} Subscription (${billingFrequency})`,
      productVersion: 1,
      priceVersion: 1,
      quantity: 1,
      unitPriceZAR: subGross,
      discountZAR: billingFrequency === 'annual' ? (baseSummary.baseTierPriceZAR * 12 * 0.05) : 0,
      taxTreatment: 'VAT-inclusive 15%',
      subtotalZAR: Number((subGross - subVat).toFixed(2)),
      vatZAR: Number(subVat.toFixed(2)),
      totalZAR: Number(subGross.toFixed(2)),
      billingFrequency,
      fulfilmentStatus: 'PENDING'
    });

    // 2. Add-on items
    const addonDetails = [
      { code: 'exam_papers', name: 'Examination Papers & Memos', qty: quantities.examPapersQty, price: 12.00 },
      { code: 'live_tutor_classes', name: 'Live Group Tutor Classes', qty: quantities.tutorClassesQty, price: 20.00 },
      { code: 'ai_voice_tutor', name: 'AI Voice Tutor Minutes', qty: baseTier === 'essential' ? 0 : quantities.voiceMinutesQty, price: 3.00 },
      { code: 'photo_solver', name: 'Photo Solver Scans', qty: baseTier === 'essential' ? 0 : quantities.photoScansQty, price: 3.00 },
      { code: 'practice_sets', name: 'Practice Question Sets', qty: quantities.practiceSetsQty, price: 8.00 },
      { code: 'ai_text_tutoring', name: 'AI Text Tutoring Sessions', qty: quantities.aiTextSessionsQty, price: 5.00 }
    ];

    addonDetails.forEach(ad => {
      if (ad.qty > 0) {
        const gross = ad.qty * ad.price;
        const vat = gross - (gross / 1.15);
        items.push({
          itemId: `item_${Date.now()}_${ad.code}`,
          productType: 'ADD_ON',
          productCode: ad.code,
          productName: ad.name,
          productVersion: 1,
          priceVersion: 1,
          quantity: ad.qty,
          unitPriceZAR: ad.price,
          discountZAR: 0,
          taxTreatment: 'VAT-inclusive 15%',
          subtotalZAR: Number((gross - vat).toFixed(2)),
          vatZAR: Number(vat.toFixed(2)),
          totalZAR: Number(gross.toFixed(2)),
          billingFrequency: 'once-off',
          fulfilmentStatus: 'PENDING'
        });
      }
    });

    // 3. Model B Book Licence items (Individual pricing per book)
    selectedBookIds.forEach(bookId => {
      const book = commercialEngine.getBookPrice(bookId);
      if (book) {
        const gross = book.annualLicencePriceZAR;
        const vat = gross - (gross / 1.15);
        items.push({
          itemId: `item_${Date.now()}_${book.bookId}`,
          productType: 'BOOK_LICENCE',
          productCode: book.bookId,
          productName: book.title,
          productVersion: book.priceVersion,
          priceVersion: book.priceVersion,
          quantity: 1,
          unitPriceZAR: gross,
          discountZAR: 0,
          taxTreatment: book.vatTreatment,
          subtotalZAR: Number((gross - vat).toFixed(2)),
          vatZAR: Number(vat.toFixed(2)),
          totalZAR: Number(gross.toFixed(2)),
          billingFrequency: 'annual',
          licenceDurationMonths: book.licenceDurationMonths,
          fulfilmentStatus: 'PENDING'
        });
      }
    });

    const totalZAR = items.reduce((sum, item) => sum + item.totalZAR, 0);
    const vatZAR = items.reduce((sum, item) => sum + item.vatZAR, 0);
    const subtotalZAR = totalZAR - vatZAR;

    const order: CommercialOrder = {
      orderId,
      customerAccountId,
      payerId,
      beneficiaryId,
      cartReferenceId: `cart_${Date.now()}`,
      orderItems: items,
      currency: 'ZAR',
      subtotalZAR: Number(subtotalZAR.toFixed(2)),
      vatZAR: Number(vatZAR.toFixed(2)),
      totalZAR: Number(totalZAR.toFixed(2)),
      paymentReferences: [],
      orderStatus: 'DRAFT',
      entitlementAllocationStatus: 'PENDING',
      creationTimestamp: now,
      auditHistory: [`[${now}] Order created in DRAFT state for customer ${customerAccountId}. Total: R${totalZAR.toFixed(2)}`],
      idempotencyKey
    };

    this.orders.set(orderId, order);
    return order;
  }

  updateOrderStatus(orderId: string, status: OrderStatus, note: string): CommercialOrder | undefined {
    const order = this.orders.get(orderId);
    if (!order) return undefined;

    order.orderStatus = status;
    const now = new Date().toISOString();
    order.auditHistory.push(`[${now}] Status changed to ${status}: ${note}`);
    if (status === 'FULFILLED') {
      order.completionTimestamp = now;
      order.entitlementAllocationStatus = 'FULFILLED';
    } else if (status === 'RECONCILIATION_REQUIRED' || status === 'PARTIALLY_FULFILLED') {
      order.entitlementAllocationStatus = 'RECONCILIATION_REQUIRED';
    }
    return order;
  }

  getOrder(orderId: string): CommercialOrder | undefined {
    return this.orders.get(orderId);
  }
}

export const orderManagementEngine = OrderManagementEngine.getInstance();
