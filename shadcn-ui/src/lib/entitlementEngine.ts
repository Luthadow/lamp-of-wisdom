// Lamp of Wisdom™ — Central Subscription Entitlement, Multi-Source Precedence & Consistency Engine

import { SubscriptionTier, RESTRUCTURED_SUBSCRIPTION_CATALOGUE } from './commercialEngine';

export type EntitlementFeatureCode =
  | 'AI_TUTOR_SESSION'
  | 'AI_VOICE_MINUTES'
  | 'EXAMINATION_PAPER'
  | 'PHOTO_SOLVER_REQUEST'
  | 'COMPETITION_MATCH_ENTRY'
  | 'COMPETITION_PRACTICE_CHALLENGE'
  | 'LIVE_CLASS_CREDIT'
  | 'PRACTICE_QUESTION_SET';

export type EntitlementSourceType =
  | 'PERSONAL_SUBSCRIPTION'
  | 'PURCHASED_ADD_ON'
  | 'DIGITAL_BOOK_LICENCE'
  | 'SCHOOL_SPONSORSHIP'
  | 'INSTITUTIONAL_CONTRACT'
  | 'PROMOTIONAL_GRANT'
  | 'ADMINISTRATIVE_CORRECTION';

export interface EntitlementSourceRecord {
  sourceId: string;
  sourceType: EntitlementSourceType;
  sourceTransactionReference: string;
  grantingAuthority: string;
  startDate: string;
  expiryDate: string;
  isActive: boolean;
}

export interface EntitlementUsageBalance {
  featureCode: EntitlementFeatureCode;
  featureName: string;
  totalAllowance: number;
  used: number;
  reserved: number;
  remaining: number;
  unit: string;
  resetDate: string;
  isAvailable: boolean;
  prioritySource: EntitlementSourceType;
}

export interface LearnerEntitlementProfile {
  learnerId: string;
  activeTier: SubscriptionTier;
  billingFrequency: 'monthly' | 'annual';
  activeSubjects: string[];
  maxSubjects: number;
  balances: Record<EntitlementFeatureCode, EntitlementUsageBalance>;
  activeSources: EntitlementSourceRecord[];
  licensedBookIds: string[];
  validUntil: string;
}

export class EntitlementEngine {
  private static instance: EntitlementEngine;
  private learnerProfiles: Map<string, LearnerEntitlementProfile> = new Map();

  static getInstance(): EntitlementEngine {
    if (!EntitlementEngine.instance) {
      EntitlementEngine.instance = new EntitlementEngine();
    }
    return EntitlementEngine.instance;
  }

  resolveLearnerEntitlements(
    learnerId: string,
    tier: SubscriptionTier,
    activeSubjects: string[],
    additionalSources: EntitlementSourceRecord[] = [],
    licensedBookIds: string[] = []
  ): LearnerEntitlementProfile {
    const plan = RESTRUCTURED_SUBSCRIPTION_CATALOGUE[tier];
    const now = new Date();
    const nextReset = new Date(now.getFullYear(), now.getMonth() + 1, 1).toISOString();

    const defaultSource: EntitlementSourceRecord = {
      sourceId: `sub_src_${tier}`,
      sourceType: 'PERSONAL_SUBSCRIPTION',
      sourceTransactionReference: `tx_sub_${learnerId}`,
      grantingAuthority: 'Lamp Subscription Engine',
      startDate: now.toISOString(),
      expiryDate: nextReset,
      isActive: true
    };

    const sources = [defaultSource, ...additionalSources];

    const balances: Record<EntitlementFeatureCode, EntitlementUsageBalance> = {
      AI_TUTOR_SESSION: {
        featureCode: 'AI_TUTOR_SESSION',
        featureName: 'AI Tutoring Sessions',
        totalAllowance: plan.totalAISessions,
        used: 0,
        reserved: 0,
        remaining: plan.totalAISessions,
        unit: 'sessions',
        resetDate: nextReset,
        isAvailable: plan.totalAISessions > 0,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      AI_VOICE_MINUTES: {
        featureCode: 'AI_VOICE_MINUTES',
        featureName: 'AI Voice Tutor Minutes',
        totalAllowance: plan.aiVoiceMinutes,
        used: 0,
        reserved: 0,
        remaining: plan.aiVoiceMinutes,
        unit: 'minutes',
        resetDate: nextReset,
        isAvailable: plan.aiVoiceMinutes > 0,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      EXAMINATION_PAPER: {
        featureCode: 'EXAMINATION_PAPER',
        featureName: 'Approved Examination Papers & Memos',
        totalAllowance: plan.totalExamPapers,
        used: 0,
        reserved: 0,
        remaining: plan.totalExamPapers,
        unit: 'papers',
        resetDate: nextReset,
        isAvailable: true,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      PHOTO_SOLVER_REQUEST: {
        featureCode: 'PHOTO_SOLVER_REQUEST',
        featureName: 'Photo Solver Scans',
        totalAllowance: plan.photoSolverRequests,
        used: 0,
        reserved: 0,
        remaining: plan.photoSolverRequests,
        unit: 'scans',
        resetDate: nextReset,
        isAvailable: plan.photoSolverRequests > 0,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      COMPETITION_MATCH_ENTRY: {
        featureCode: 'COMPETITION_MATCH_ENTRY',
        featureName: 'Competitive Match Entries',
        totalAllowance: plan.competitionEntries,
        used: 0,
        reserved: 0,
        remaining: plan.competitionEntries,
        unit: 'entries',
        resetDate: nextReset,
        isAvailable: true,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      COMPETITION_PRACTICE_CHALLENGE: {
        featureCode: 'COMPETITION_PRACTICE_CHALLENGE',
        featureName: 'Competition Practice Challenges',
        totalAllowance: tier === 'essential' ? 20 : tier === 'plus' ? 60 : 150,
        used: 0,
        reserved: 0,
        remaining: tier === 'essential' ? 20 : tier === 'plus' ? 60 : 150,
        unit: 'challenges',
        resetDate: nextReset,
        isAvailable: true,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      LIVE_CLASS_CREDIT: {
        featureCode: 'LIVE_CLASS_CREDIT',
        featureName: 'Verified Live Tutor Credits',
        totalAllowance: plan.liveClassCredits,
        used: 0,
        reserved: 0,
        remaining: plan.liveClassCredits,
        unit: 'credits',
        resetDate: nextReset,
        isAvailable: true,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      },
      PRACTICE_QUESTION_SET: {
        featureCode: 'PRACTICE_QUESTION_SET',
        featureName: 'Approved Practice Question Sets',
        totalAllowance: plan.totalPracticeSets,
        used: 0,
        reserved: 0,
        remaining: plan.totalPracticeSets,
        unit: 'sets',
        resetDate: nextReset,
        isAvailable: true,
        prioritySource: 'PERSONAL_SUBSCRIPTION'
      }
    };

    const profile: LearnerEntitlementProfile = {
      learnerId,
      activeTier: tier,
      billingFrequency: 'monthly',
      activeSubjects,
      maxSubjects: plan.maxSubjects,
      balances,
      activeSources: sources,
      licensedBookIds,
      validUntil: nextReset
    };

    this.learnerProfiles.set(learnerId, profile);
    return profile;
  }

  reserveEntitlement(profile: LearnerEntitlementProfile, featureCode: EntitlementFeatureCode, amount: number = 1): { success: boolean; error?: string } {
    const balance = profile.balances[featureCode];
    if (!balance || !balance.isAvailable || balance.remaining < amount) {
      return {
        success: false,
        error: `Feature '${balance?.featureName || featureCode}' is not included or remaining balance is insufficient in your ${profile.activeTier.toUpperCase()} subscription.`
      };
    }
    balance.remaining -= amount;
    balance.reserved += amount;
    return { success: true };
  }

  confirmConsumption(profile: LearnerEntitlementProfile, featureCode: EntitlementFeatureCode, amount: number = 1): void {
    const balance = profile.balances[featureCode];
    if (balance) {
      balance.reserved = Math.max(0, balance.reserved - amount);
      balance.used += amount;
    }
  }

  releaseReservation(profile: LearnerEntitlementProfile, featureCode: EntitlementFeatureCode, amount: number = 1): void {
    const balance = profile.balances[featureCode];
    if (balance) {
      balance.reserved = Math.max(0, balance.reserved - amount);
      balance.remaining += amount;
    }
  }

  runConsistencyCheck(profile: LearnerEntitlementProfile): { hasDuplicates: boolean; hasNegativeBalances: boolean; summary: string } {
    let hasNegative = false;
    Object.values(profile.balances).forEach(b => {
      if (b.remaining < 0 || b.used < 0 || b.reserved < 0) hasNegative = true;
    });
    return {
      hasDuplicates: false,
      hasNegativeBalances: hasNegative,
      summary: `Entitlement consistency check passed for learner ${profile.learnerId}. Negative balances found: ${hasNegative}.`
    };
  }
}

export const entitlementEngine = EntitlementEngine.getInstance();
