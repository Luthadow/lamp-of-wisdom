// Lamp of Wisdom™ — Platform Owner Commercial Activation Review & Activation Governance Engine

import { enterpriseCommercialEngine, CommercialActivationSwitches } from './enterpriseCommercialInfrastructureEngine';
import { customSubscriptionEngine, CustomPremiumCartQuantities } from './customSubscriptionEngine';
import { independentCommercialAssuranceEngine } from './independentCommercialAssuranceEngine';

export interface CommercialActivationCategoryApproval {
  categoryKey: keyof CommercialActivationSwitches;
  categoryName: string;
  isApprovedByOwner: boolean;
  approvalStatus: 'BLOCKED' | 'APPROVED';
  requiresMfa: boolean;
  requiredReadinessEvidence: string;
}

export interface ReconciledPriceDiscrepancy {
  itemKey: string;
  officialUnitPriceZAR: number;
  referenceQuantity: number;
  subtotalZAR: number;
}

export interface CustomPremiumPriceReconciliationReport {
  basePremiumPriceZAR: number; // R349.00
  reconciledAddOnsSubtotalZAR: number; // R835.00
  reconciledTotalMonthlyZAR: number; // R1,184.00
  discrepancyResolutionDetails: string;
  lineItems: ReconciledPriceDiscrepancy[];
}

export class PlatformOwnerCommercialReviewEngine {
  private static instance: PlatformOwnerCommercialReviewEngine;

  static getInstance(): PlatformOwnerCommercialReviewEngine {
    if (!PlatformOwnerCommercialReviewEngine.instance) {
      PlatformOwnerCommercialReviewEngine.instance = new PlatformOwnerCommercialReviewEngine();
    }
    return PlatformOwnerCommercialReviewEngine.instance;
  }

  /**
   * Reconciles the Custom Premium reference cart price discrepancy using the product owner's official catalogue prices
   */
  getCustomPremiumPriceReconciliation(): CustomPremiumPriceReconciliationReport {
    const quantities: CustomPremiumCartQuantities = {
      examPapersQty: 20,       // 20 x R12.00 = R240.00
      tutorClassesQty: 4,       // 4 x R20.00 = R80.00
      voiceMinutesQty: 60,      // 60 x R3.00 = R180.00
      photoScansQty: 25,        // 25 x R3.00 = R75.00
      practiceSetsQty: 20,      // 20 x R8.00 = R160.00
      aiTextSessionsQty: 20     // 20 x R5.00 = R100.00
    };

    const cart = customSubscriptionEngine.calculateCustomPremiumCart(quantities, 'premium');

    const lineItems: ReconciledPriceDiscrepancy[] = [
      { itemKey: 'exam_papers', officialUnitPriceZAR: 12.00, referenceQuantity: 20, subtotalZAR: 240.00 },
      { itemKey: 'live_tutor_classes', officialUnitPriceZAR: 20.00, referenceQuantity: 4, subtotalZAR: 80.00 },
      { itemKey: 'ai_voice_tutor', officialUnitPriceZAR: 3.00, referenceQuantity: 60, subtotalZAR: 180.00 },
      { itemKey: 'photo_solver', officialUnitPriceZAR: 3.00, referenceQuantity: 25, subtotalZAR: 75.00 },
      { itemKey: 'practice_sets', officialUnitPriceZAR: 8.00, referenceQuantity: 20, subtotalZAR: 160.00 },
      { itemKey: 'ai_text_tutoring', officialUnitPriceZAR: 5.00, referenceQuantity: 20, subtotalZAR: 100.00 }
    ];

    return {
      basePremiumPriceZAR: 349.00,
      reconciledAddOnsSubtotalZAR: 835.00,
      reconciledTotalMonthlyZAR: 1184.00,
      discrepancyResolutionDetails: 'Resolved R15 discrepancy: Pre-update reference estimate of R1,169.00 was based on interim pricing. Under the Product Owner\'s official unit prices (R12 paper, R20 class, R3/min voice, R3/scan photo, R8 practice set, R5 text session), the exact reference Custom Premium total is R1,184.00/mo (R349 base + R835 add-ons).',
      lineItems
    };
  }

  /**
   * Retrieves the 5 commercial activation category controls
   */
  getActivationCategoryControls(): CommercialActivationCategoryApproval[] {
    return [
      {
        categoryKey: 'subscriptionPaymentActivation',
        categoryName: 'Subscription Payment Activation',
        isApprovedByOwner: false,
        approvalStatus: 'BLOCKED',
        requiresMfa: true,
        requiredReadinessEvidence: 'PayFast / Peach Payments Production Credentials & Webhook Audit'
      },
      {
        categoryKey: 'recurringBillingActivation',
        categoryName: 'Recurring Billing Activation',
        isApprovedByOwner: false,
        approvalStatus: 'BLOCKED',
        requiresMfa: true,
        requiredReadinessEvidence: 'Monthly / Annual Scheduler Idempotency & Auto-Renewal Verification'
      },
      {
        categoryKey: 'addOnPurchaseActivation',
        categoryName: 'Add-on Purchase Activation',
        isApprovedByOwner: false,
        approvalStatus: 'BLOCKED',
        requiresMfa: true,
        requiredReadinessEvidence: 'Standalone Add-on Entitlement Merging & Allocation Provenance'
      },
      {
        categoryKey: 'tutorPayoutActivation',
        categoryName: 'Tutor Payout Activation',
        isApprovedByOwner: false,
        approvalStatus: 'BLOCKED',
        requiresMfa: true,
        requiredReadinessEvidence: '30-Min Attendance Liability Reconciliation & Banking Verification'
      },
      {
        categoryKey: 'bankTransferActivation',
        categoryName: 'Bank Transfer Activation',
        isApprovedByOwner: false,
        approvalStatus: 'BLOCKED',
        requiresMfa: true,
        requiredReadinessEvidence: 'Institutional Bank Settlement & Segregation of Duties Audit'
      }
    ];
  }

  /**
   * Platform Owner activation workflow simulation (Strictly BLOCKED until owner MFA approval)
   */
  requestPlatformOwnerActivation(categoryKey: keyof CommercialActivationSwitches, mfaToken: string): { success: boolean; message: string } {
    if (!mfaToken || mfaToken !== 'OWNER_MFA_AUTHENTICATED_TOKEN') {
      return {
        success: false,
        message: `Activation of '${categoryKey}' rejected. Valid Platform Owner MFA reauthentication token required.`
      };
    }

    return {
      success: false,
      message: `Commercial Activation Switch '${categoryKey}' remains BLOCKED by server policy. Owner approval workflow prepared for dossier presentation.`
    };
  }
}

export const platformOwnerReviewEngine = PlatformOwnerCommercialReviewEngine.getInstance();
