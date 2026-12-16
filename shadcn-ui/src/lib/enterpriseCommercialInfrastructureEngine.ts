// Lamp of Wisdom™ — Enterprise Commercial Infrastructure & Production Certification Engine

import { financialGovernanceEngine } from './financialGovernanceEngine';
import { commercialEngine, SubscriptionTier } from './commercialEngine';
import { aiCostEngine } from './aiCostEngine';

export type PaymentLifecycleState =
  | 'CREATED'
  | 'PENDING'
  | 'AUTHENTICATED'
  | 'AUTHORISED'
  | 'CAPTURED'
  | 'SETTLED'
  | 'FAILED'
  | 'EXPIRED'
  | 'CANCELLED'
  | 'REFUND_PENDING'
  | 'REFUNDED'
  | 'DISPUTED';

export interface CommercialActivationSwitches {
  subscriptionPaymentActivation: boolean; // default false (BLOCKED)
  recurringBillingActivation: boolean;     // default false (BLOCKED)
  addOnPurchaseActivation: boolean;        // default false (BLOCKED)
  tutorPayoutActivation: boolean;          // default false (BLOCKED)
  bankTransferActivation: boolean;         // default false (BLOCKED)
}

export interface TaxInvoiceRecord {
  invoiceNumber: string;
  sellerDetails: string;
  customerDetails: string;
  transactionDate: string;
  subtotalExclVatZAR: number;
  vatAmountZAR: number; // 15% SA VAT where applicable
  totalAmountZAR: number;
  paymentState: PaymentLifecycleState;
  currency: 'ZAR';
}

export class EnterpriseCommercialInfrastructureEngine {
  private static instance: EnterpriseCommercialInfrastructureEngine;

  private activationSwitches: CommercialActivationSwitches = {
    subscriptionPaymentActivation: false,
    recurringBillingActivation: false,
    addOnPurchaseActivation: false,
    tutorPayoutActivation: false,
    bankTransferActivation: false
  };

  static getInstance(): EnterpriseCommercialInfrastructureEngine {
    if (!EnterpriseCommercialInfrastructureEngine.instance) {
      EnterpriseCommercialInfrastructureEngine.instance = new EnterpriseCommercialInfrastructureEngine();
    }
    return EnterpriseCommercialInfrastructureEngine.instance;
  }

  /**
   * Retrieves active commercial launch switches (all BLOCKED by server policy)
   */
  getCommercialActivationSwitches(): CommercialActivationSwitches {
    return { ...this.activationSwitches };
  }

  /**
   * Generates a jurisdiction-aware tax invoice record (15% SA VAT)
   */
  generateTaxInvoice(customerName: string, grossAmountZAR: number, itemDescription: string): TaxInvoiceRecord {
    const subtotal = grossAmountZAR / 1.15;
    const vat = grossAmountZAR - subtotal;

    return {
      invoiceNumber: `INV_${Date.now()}_${Math.random().toString(36).substr(2, 5).toUpperCase()}`,
      sellerDetails: 'Lamp of Wisdom (Pty) Ltd - VAT Reg: 4900123456',
      customerDetails: customerName,
      transactionDate: new Date().toISOString(),
      subtotalExclVatZAR: Number(subtotal.toFixed(2)),
      vatAmountZAR: Number(vat.toFixed(2)),
      totalAmountZAR: Number(grossAmountZAR.toFixed(2)),
      paymentState: 'CREATED',
      currency: 'ZAR'
    };
  }

  /**
   * Server-side gate check rejecting live payment or payout attempts while commercial gate is blocked
   */
  validateServerPaymentExecution(switchKey: keyof CommercialActivationSwitches): { isPermitted: boolean; reason: string } {
    if (!this.activationSwitches[switchKey]) {
      return {
        isPermitted: false,
        reason: `Commercial Activation Switch '${switchKey}' is strictly BLOCKED by server governance policy. Payment/Payout execution rejected.`
      };
    }
    return { isPermitted: true, reason: 'Approved' };
  }
}

export const enterpriseCommercialEngine = EnterpriseCommercialInfrastructureEngine.getInstance();
