// Lamp of Wisdom™ — Subscription Lifecycle, Renewal, Grace Period & Recurring Consent Engine

import { SubscriptionTier, BillingFrequency, RESTRUCTURED_SUBSCRIPTION_CATALOGUE } from './commercialEngine';

export type SubscriptionState =
  | 'PENDING'
  | 'ACTIVE'
  | 'PAST_DUE'
  | 'GRACE_PERIOD'
  | 'PAUSED'
  | 'CANCELLED'
  | 'EXPIRED'
  | 'SUSPENDED';

export interface RecurringPaymentConsent {
  consentId: string;
  customerIdentityId: string;
  consentTimestamp: string;
  termsVersion: string;
  billingFrequency: BillingFrequency;
  renewalAmountZAR: number;
  pricingMethod: string;
  cancellationMethod: string;
  consentSource: 'CHECKOUT_CHECKBOX' | 'ACCOUNT_SETTINGS' | 'ADMINISTRATIVE_GRANT';
  isActive: boolean;
}

export interface SubscriptionRecord {
  subscriptionId: string;
  customerAccountId: string;
  beneficiaryId: string;
  tier: SubscriptionTier;
  billingFrequency: BillingFrequency;
  subscriptionState: SubscriptionState;
  startDate: string;
  currentPeriodStart: string;
  currentPeriodEnd: string;
  nextBillingDate: string;
  autoRenewal: boolean;
  cancellationDate?: string;
  cancellationReason?: string;
  paymentMandateReference?: string;
  consentRecord?: RecurringPaymentConsent;
  gracePeriodDays: number;
  failedPaymentRetries: number;
  auditHistory: string[];
}

export class SubscriptionLifecycleEngine {
  private static instance: SubscriptionLifecycleEngine;
  private subscriptions: Map<string, SubscriptionRecord> = new Map();
  private consents: Map<string, RecurringPaymentConsent> = new Map();

  static getInstance(): SubscriptionLifecycleEngine {
    if (!SubscriptionLifecycleEngine.instance) {
      SubscriptionLifecycleEngine.instance = new SubscriptionLifecycleEngine();
    }
    return SubscriptionLifecycleEngine.instance;
  }

  recordConsent(
    customerIdentityId: string,
    billingFrequency: BillingFrequency,
    tier: SubscriptionTier,
    termsVersion: string,
    consentSource: 'CHECKOUT_CHECKBOX' | 'ACCOUNT_SETTINGS' | 'ADMINISTRATIVE_GRANT'
  ): RecurringPaymentConsent {
    const plan = RESTRUCTURED_SUBSCRIPTION_CATALOGUE[tier];
    const amount = billingFrequency === 'annual' ? plan.annualPriceZAR : plan.monthlyPriceZAR;
    const consentId = `con_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const now = new Date().toISOString();

    const consent: RecurringPaymentConsent = {
      consentId,
      customerIdentityId,
      consentTimestamp: now,
      termsVersion,
      billingFrequency,
      renewalAmountZAR: amount,
      pricingMethod: 'STANDARD_CATALOGUE_VERSION_1',
      cancellationMethod: 'CUSTOMER_DASHBOARD_CANCEL_BUTTON',
      consentSource,
      isActive: true
    };

    this.consents.set(consentId, consent);
    return consent;
  }

  createSubscription(
    customerAccountId: string,
    beneficiaryId: string,
    tier: SubscriptionTier,
    billingFrequency: BillingFrequency,
    consent?: RecurringPaymentConsent
  ): SubscriptionRecord {
    const subscriptionId = `sub_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const now = new Date();
    const startDateStr = now.toISOString();

    const endDate = new Date(now);
    if (billingFrequency === 'annual') {
      endDate.setFullYear(endDate.getFullYear() + 1);
    } else {
      endDate.setMonth(endDate.getMonth() + 1);
    }
    const endDateStr = endDate.toISOString();

    const subscription: SubscriptionRecord = {
      subscriptionId,
      customerAccountId,
      beneficiaryId,
      tier,
      billingFrequency,
      subscriptionState: 'ACTIVE',
      startDate: startDateStr,
      currentPeriodStart: startDateStr,
      currentPeriodEnd: endDateStr,
      nextBillingDate: endDateStr,
      autoRenewal: !!consent && consent.isActive,
      consentRecord: consent,
      gracePeriodDays: 7, // 7 days grace period per standard policy
      failedPaymentRetries: 0,
      auditHistory: [`[${startDateStr}] Subscription created and activated for tier ${tier} (${billingFrequency}).`]
    };

    this.subscriptions.set(subscriptionId, subscription);
    return subscription;
  }

  processFailedRenewal(subscriptionId: string, failureReason: string): SubscriptionRecord | undefined {
    const sub = this.subscriptions.get(subscriptionId);
    if (!sub) return undefined;

    sub.failedPaymentRetries += 1;
    const now = new Date().toISOString();

    if (sub.failedPaymentRetries <= 3) {
      sub.subscriptionState = 'PAST_DUE';
      sub.auditHistory.push(`[${now}] Renewal payment failed (Attempt ${sub.failedPaymentRetries}): ${failureReason}. State: PAST_DUE.`);
    } else {
      sub.subscriptionState = 'GRACE_PERIOD';
      sub.auditHistory.push(`[${now}] Retries exhausted. Entering grace period for ${sub.gracePeriodDays} days: ${failureReason}.`);
    }
    return sub;
  }

  cancelSubscription(subscriptionId: string, reason: string): SubscriptionRecord | undefined {
    const sub = this.subscriptions.get(subscriptionId);
    if (!sub) return undefined;

    sub.subscriptionState = 'CANCELLED';
    sub.autoRenewal = false;
    sub.cancellationDate = new Date().toISOString();
    sub.cancellationReason = reason;
    sub.auditHistory.push(`[${sub.cancellationDate}] Subscription cancelled: ${reason}. Access preserved until ${sub.currentPeriodEnd}.`);
    return sub;
  }

  getSubscription(subscriptionId: string): SubscriptionRecord | undefined {
    return this.subscriptions.get(subscriptionId);
  }
}

export const subscriptionLifecycleEngine = SubscriptionLifecycleEngine.getInstance();
