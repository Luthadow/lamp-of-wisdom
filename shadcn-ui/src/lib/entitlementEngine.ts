// Lamp of Wisdom™ — Central Subscription Entitlement & Usage Engine (Restructured Baseline)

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
}

export interface LearnerEntitlementProfile {
  learnerId: string;
  activeTier: SubscriptionTier;
  billingFrequency: 'monthly' | 'annual';
  activeSubjects: string[];
  maxSubjects: number;
  balances: Record<EntitlementFeatureCode, EntitlementUsageBalance>;
  validUntil: string;
}

export class EntitlementEngine {
  private static instance: EntitlementEngine;

  static getInstance(): EntitlementEngine {
    if (!EntitlementEngine.instance) {
      EntitlementEngine.instance = new EntitlementEngine();
    }
    return EntitlementEngine.instance;
  }

  /**
   * Resolves authoritative learner entitlement balances according to the restructured baseline
   */
  resolveLearnerEntitlements(learnerId: string, tier: SubscriptionTier, activeSubjects: string[]): LearnerEntitlementProfile {
    const plan = RESTRUCTURED_SUBSCRIPTION_CATALOGUE[tier];
    const now = new Date();
    const nextReset = new Date(now.getFullYear(), now.getMonth() + 1, 1).toISOString();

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
        isAvailable: plan.totalAISessions > 0
      },
      AI_VOICE_MINUTES: {
        featureCode: 'AI_VOICE_MINUTES',
        featureName: 'AI Voice Tutor Minutes',
        totalAllowance: plan.aiVoiceMinutes, // Essential: 0, Plus: 15, Premium: 30
        used: 0,
        reserved: 0,
        remaining: plan.aiVoiceMinutes,
        unit: 'minutes',
        resetDate: nextReset,
        isAvailable: plan.aiVoiceMinutes > 0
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
        isAvailable: true
      },
      PHOTO_SOLVER_REQUEST: {
        featureCode: 'PHOTO_SOLVER_REQUEST',
        featureName: 'Photo Solver Scans',
        totalAllowance: plan.photoSolverRequests, // Essential: 0, Plus: 10, Premium: 25
        used: 0,
        reserved: 0,
        remaining: plan.photoSolverRequests,
        unit: 'scans',
        resetDate: nextReset,
        isAvailable: plan.photoSolverRequests > 0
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
        isAvailable: true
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
        isAvailable: true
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
        isAvailable: true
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
        isAvailable: true
      }
    };

    return {
      learnerId,
      activeTier: tier,
      billingFrequency: 'monthly',
      activeSubjects,
      maxSubjects: plan.maxSubjects,
      balances,
      validUntil: new Date(now.getFullYear(), now.getMonth() + 1, 1).toISOString()
    };
  }

  /**
   * Atomic reservation check enforcing strict zero-allowance rejection (e.g. Essential Voice AI or Photo Solver)
   */
  reserveEntitlement(profile: LearnerEntitlementProfile, featureCode: EntitlementFeatureCode, amount: number = 1): { success: boolean; error?: string } {
    const balance = profile.balances[featureCode];
    if (!balance || !balance.isAvailable || balance.remaining < amount) {
      return {
        success: false,
        error: `Feature '${balance?.featureName || featureCode}' is not included in your ${profile.activeTier.toUpperCase()} subscription. Please upgrade to access this service.`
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
}

export const entitlementEngine = EntitlementEngine.getInstance();
