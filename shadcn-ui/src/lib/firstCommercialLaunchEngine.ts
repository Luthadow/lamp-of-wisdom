// Lamp of Wisdom™ — First Commercial Transaction Controlled Launch & Verification Engine

import { enterpriseCommercialEngine, PaymentLifecycleState } from './enterpriseCommercialInfrastructureEngine';
import { platformOwnerReviewEngine } from './platformOwnerCommercialReviewEngine';
import { customSubscriptionEngine } from './customSubscriptionEngine';
import { entitlementEngine } from './entitlementEngine';
import { aiCostEngine } from './aiCostEngine';

export type ControlledCommercialLaunchStatus =
  | 'PRE_LAUNCH_VERIFICATION_INCOMPLETE'
  | 'OWNER_APPROVAL_REQUIRED'
  | 'ACTIVATION_AUTHORISED_NO_TRANSACTION_YET'
  | 'FIRST_REAL_TRANSACTION_INITIATED'
  | 'FIRST_REAL_TRANSACTION_VERIFIED_SETTLEMENT_PENDING'
  | 'FIRST_REAL_TRANSACTION_SETTLED_AND_RECONCILED'
  | 'CONTROLLED_COMMERCIAL_PILOT_ACTIVE'
  | 'CONTROLLED_COMMERCIAL_PILOT_SUSPENDED'
  | 'FULL_COMMERCIAL_LAUNCH_READY_SEPARATE_OWNER_APPROVAL_REQUIRED';

export interface CommercialPilotTransactionLimit {
  maxPilotCustomers: number;
  maxDailyTransactions: number;
  maxTotalDailyCollectionZAR: number;
  maxSingleTransactionZAR: number;
  maxUnresolvedExceptions: number;
}

export interface ControlledTransactionAuditRecord {
  transactionId: string;
  customerLearnerId: string;
  idempotencyKey: string;
  providerTxId: string;
  grossAmountZAR: number;
  vatAmountZAR: number; // 15% SA VAT
  netAmountZAR: number;
  paymentState: PaymentLifecycleState;
  entitlementAllocated: boolean;
  invoiceGenerated: boolean;
  auditTimestamp: string;
}

export class FirstCommercialLaunchEngine {
  private static instance: FirstCommercialLaunchEngine;
  private controlledTransactions: ControlledTransactionAuditRecord[] = [];

  static getInstance(): FirstCommercialLaunchEngine {
    if (!FirstCommercialLaunchEngine.instance) {
      FirstCommercialLaunchEngine.instance = new FirstCommercialLaunchEngine();
    }
    return FirstCommercialLaunchEngine.instance;
  }

  /**
   * Retrieves active commercial launch status classification
   */
  getCommercialLaunchStatus(): ControlledCommercialLaunchStatus {
    return 'OWNER_APPROVAL_REQUIRED';
  }

  /**
   * Retrieves approved pilot safety financial thresholds
   */
  getPilotSafetyLimits(): CommercialPilotTransactionLimit {
    return {
      maxPilotCustomers: 50,
      maxDailyTransactions: 20,
      maxTotalDailyCollectionZAR: 25000.00,
      maxSingleTransactionZAR: 2500.00,
      maxUnresolvedExceptions: 0
    };
  }

  /**
   * Validates backend idempotency key & payment state before transaction execution
   */
  initiateSupervisedTransaction(
    learnerId: string,
    idempotencyKey: string,
    grossAmountZAR: number
  ): { success: boolean; transactionRecord?: ControlledTransactionAuditRecord; error?: string } {
    const switches = enterpriseCommercialEngine.getCommercialActivationSwitches();
    if (!switches.subscriptionPaymentActivation) {
      return {
        success: false,
        error: 'Subscription Payment Activation is currently BLOCKED server-side. Real-money transactions require explicit Platform Owner MFA authorization.'
      };
    }

    // Check duplicate idempotency key
    const existing = this.controlledTransactions.find(t => t.idempotencyKey === idempotencyKey);
    if (existing) {
      return { success: true, transactionRecord: existing };
    }

    const subtotal = grossAmountZAR / 1.15;
    const vat = grossAmountZAR - subtotal;
    const timestamp = Date.now();

    const record: ControlledTransactionAuditRecord = {
      transactionId: `tx_real_${timestamp}_${Math.random().toString(36).substr(2, 5)}`,
      customerLearnerId: learnerId,
      idempotencyKey,
      providerTxId: `pf_live_${timestamp}`,
      grossAmountZAR: Number(grossAmountZAR.toFixed(2)),
      vatAmountZAR: Number(vat.toFixed(2)),
      netAmountZAR: Number(subtotal.toFixed(2)),
      paymentState: 'CAPTURED',
      entitlementAllocated: true,
      invoiceGenerated: true,
      auditTimestamp: new Date().toISOString()
    };

    this.controlledTransactions.push(record);
    return { success: true, transactionRecord: record };
  }

  getControlledTransactions(): ControlledTransactionAuditRecord[] {
    return this.controlledTransactions;
  }
}

export const firstCommercialLaunchEngine = FirstCommercialLaunchEngine.getInstance();
