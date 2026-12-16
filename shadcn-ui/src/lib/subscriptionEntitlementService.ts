// Lamp of Wisdom™ — Unified Subscription Entitlement & Feature Access Governance Service

import { SubscriptionTier, RESTRUCTURED_SUBSCRIPTION_CATALOGUE } from './commercialEngine';
import { EntitlementFeatureCode, LearnerEntitlementProfile, entitlementEngine } from './entitlementEngine';
import { customSubscriptionEngine, CustomPremiumCartQuantities } from './customSubscriptionEngine';

export interface ActiveCustomerSubscriptionRecord {
  subscriptionId: string;
  learnerId: string;
  payerId: string;
  productTier: SubscriptionTier | 'custom_premium' | 'institutional_contract';
  productName: string;
  billingFrequency: 'monthly' | 'annual';
  status: 'ACTIVE' | 'EXPIRED' | 'SUSPENDED' | 'CANCELLED';
  activeSubjects: string[];
  customAddOnQuantities?: CustomPremiumCartQuantities;
  familyBeneficiaryCount?: number;
  institutionalContractId?: string;
  startDate: string;
  validUntil: string;
}

export class SubscriptionEntitlementService {
  private static instance: SubscriptionEntitlementService;
  private activeSubscriptions: Map<string, ActiveCustomerSubscriptionRecord> = new Map();

  static getInstance(): SubscriptionEntitlementService {
    if (!SubscriptionEntitlementService.instance) {
      SubscriptionEntitlementService.instance = new SubscriptionEntitlementService();
    }
    return SubscriptionEntitlementService.instance;
  }

  /**
   * Authoritatively resolves total merged entitlements for any customer subscription (Essential, Plus, Premium, Custom Premium)
   */
  resolveUnifiedCustomerEntitlements(learnerId: string): LearnerEntitlementProfile {
    const sub = Array.from(this.activeSubscriptions.values()).find(s => s.learnerId === learnerId && s.status === 'ACTIVE');

    // Default to Essential if no active subscription record found
    const baseTier: SubscriptionTier = sub ? (sub.productTier === 'custom_premium' ? 'premium' : (sub.productTier as SubscriptionTier)) : 'essential';
    const activeSubjects = sub ? sub.activeSubjects : ['Mathematics', 'Physical Sciences'];

    let profile: LearnerEntitlementProfile;

    if (sub && sub.productTier === 'custom_premium' && sub.customAddOnQuantities) {
      profile = customSubscriptionEngine.resolveMergedEntitlementsWithUnitQuantities(learnerId, 'premium', activeSubjects, sub.customAddOnQuantities);
    } else {
      profile = entitlementEngine.resolveLearnerEntitlements(learnerId, baseTier, activeSubjects);
    }

    return profile;
  }

  /**
   * Registers or updates an active customer subscription record
   */
  registerSubscription(record: ActiveCustomerSubscriptionRecord): void {
    this.activeSubscriptions.set(record.subscriptionId, record);
  }

  /**
   * Enforces backend feature access authority (e.g. rejecting Essential access to Voice AI or Photo Solver)
   */
  authorizeFeatureAccess(learnerId: string, featureCode: EntitlementFeatureCode): { isAuthorized: boolean; reason?: string } {
    const profile = this.resolveUnifiedCustomerEntitlements(learnerId);
    const balance = profile.balances[featureCode];

    if (!balance || !balance.isAvailable || balance.remaining <= 0) {
      return {
        isAuthorized: false,
        reason: `Access to '${balance?.featureName || featureCode}' is denied under your ${profile.activeTier.toUpperCase()} subscription. Please upgrade or purchase an authorized add-on.`
      };
    }

    return { isAuthorized: true };
  }
}

export const subscriptionEntitlementService = SubscriptionEntitlementService.getInstance();
