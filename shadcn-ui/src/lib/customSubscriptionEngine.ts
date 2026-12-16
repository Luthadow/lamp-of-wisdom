// Lamp of Wisdom™ — Custom Premium Subscription & Dynamic Shopping Cart Engine (Updated Product Owner Catalogue)

import { SubscriptionTier, RESTRUCTURED_SUBSCRIPTION_CATALOGUE } from './commercialEngine';
import { EntitlementFeatureCode, LearnerEntitlementProfile, entitlementEngine } from './entitlementEngine';

export interface UnitAddOnItem {
  itemKey: string;
  name: string;
  unitPriceZAR: number;
  unitLabel: string;
  featureCode: EntitlementFeatureCode;
  estimatedDirectCostPerUnitZAR: number;
  minTierRequired?: SubscriptionTier;
}

export const OFFICIAL_UNIT_ADDON_CATALOGUE: Record<string, UnitAddOnItem> = {
  exam_papers: {
    itemKey: 'exam_papers',
    name: 'Examination Papers & Memos',
    unitPriceZAR: 12.00,
    unitLabel: 'paper',
    featureCode: 'EXAMINATION_PAPER',
    estimatedDirectCostPerUnitZAR: 1.00
  },
  live_tutor_classes: {
    itemKey: 'live_tutor_classes',
    name: 'Live Group Tutor Classes',
    unitPriceZAR: 20.00, // OFFICIAL DIRECTIVE: R20 per class
    unitLabel: 'class credit',
    featureCode: 'LIVE_CLASS_CREDIT',
    estimatedDirectCostPerUnitZAR: 8.00
  },
  ai_voice_tutor: {
    itemKey: 'ai_voice_tutor',
    name: 'AI Voice Tutor Minutes',
    unitPriceZAR: 3.00, // OFFICIAL DIRECTIVE: R3 per minute
    unitLabel: 'minute',
    featureCode: 'AI_VOICE_MINUTES',
    estimatedDirectCostPerUnitZAR: 0.80,
    minTierRequired: 'plus'
  },
  photo_solver: {
    itemKey: 'photo_solver',
    name: 'Photo Solver Scans',
    unitPriceZAR: 3.00, // OFFICIAL DIRECTIVE: R3 per scan
    unitLabel: 'scan',
    featureCode: 'PHOTO_SOLVER_REQUEST',
    estimatedDirectCostPerUnitZAR: 0.80,
    minTierRequired: 'plus'
  },
  practice_sets: {
    itemKey: 'practice_sets',
    name: 'Practice Question Sets',
    unitPriceZAR: 8.00,
    unitLabel: 'set',
    featureCode: 'PRACTICE_QUESTION_SET',
    estimatedDirectCostPerUnitZAR: 0.50
  },
  ai_text_tutoring: {
    itemKey: 'ai_text_tutoring',
    name: 'AI Text Tutoring Sessions',
    unitPriceZAR: 5.00,
    unitLabel: 'session',
    featureCode: 'AI_TUTOR_SESSION',
    estimatedDirectCostPerUnitZAR: 1.20
  }
};

export interface CustomPremiumCartQuantities {
  examPapersQty: number;
  tutorClassesQty: number;
  voiceMinutesQty: number;
  photoScansQty: number;
  practiceSetsQty: number;
  aiTextSessionsQty: number;
}

export interface CustomPremiumCartSummary {
  baseTierPriceZAR: number;
  examPapersSubtotalZAR: number;
  tutorClassesSubtotalZAR: number;
  voiceMinutesSubtotalZAR: number;
  photoScansSubtotalZAR: number;
  practiceSetsSubtotalZAR: number;
  aiTextSessionsSubtotalZAR: number;
  totalAddOnsSubtotalZAR: number;
  finalMonthlyTotalZAR: number;
  netContributionZAR: number;
  meetsMinContributionTarget: boolean;
}

export class CustomSubscriptionEngine {
  private static instance: CustomSubscriptionEngine;

  static getInstance(): CustomSubscriptionEngine {
    if (!CustomSubscriptionEngine.instance) {
      CustomSubscriptionEngine.instance = new CustomSubscriptionEngine();
    }
    return CustomSubscriptionEngine.instance;
  }

  getDefaultReferenceCartQuantities(): CustomPremiumCartQuantities {
    return {
      examPapersQty: 20,       // 20 x R12 = R240
      tutorClassesQty: 4,       // 4 x R20 = R80
      voiceMinutesQty: 60,      // 60 x R3.00 = R180
      photoScansQty: 25,        // 25 x R3.00 = R75
      practiceSetsQty: 20,      // 20 x R8.00 = R160
      aiTextSessionsQty: 20     // 20 x R5.00 = R100
    };
  }

  calculateCustomPremiumCart(quantities: CustomPremiumCartQuantities, baseTier: SubscriptionTier = 'premium'): CustomPremiumCartSummary {
    const basePlan = RESTRUCTURED_SUBSCRIPTION_CATALOGUE[baseTier];
    const cat = OFFICIAL_UNIT_ADDON_CATALOGUE;

    const examPapersSubtotal = quantities.examPapersQty * cat.exam_papers.unitPriceZAR;
    const tutorClassesSubtotal = quantities.tutorClassesQty * cat.live_tutor_classes.unitPriceZAR;
    const voiceMinutesSubtotal = (baseTier === 'essential' ? 0 : quantities.voiceMinutesQty) * cat.ai_voice_tutor.unitPriceZAR;
    const photoScansSubtotal = (baseTier === 'essential' ? 0 : quantities.photoScansQty) * cat.photo_solver.unitPriceZAR;
    const practiceSetsSubtotal = quantities.practiceSetsQty * cat.practice_sets.unitPriceZAR;
    const aiTextSessionsSubtotal = quantities.aiTextSessionsQty * cat.ai_text_tutoring.unitPriceZAR;

    const totalAddOnsSubtotal = examPapersSubtotal + tutorClassesSubtotal + voiceMinutesSubtotal + photoScansSubtotal + practiceSetsSubtotal + aiTextSessionsSubtotal;
    const finalMonthlyTotal = basePlan.monthlyPriceZAR + totalAddOnsSubtotal;

    const totalDirectCost = basePlan.estimatedDirectCost +
      (quantities.examPapersQty * cat.exam_papers.estimatedDirectCostPerUnitZAR) +
      (quantities.tutorClassesQty * cat.live_tutor_classes.estimatedDirectCostPerUnitZAR) +
      (quantities.voiceMinutesQty * cat.ai_voice_tutor.estimatedDirectCostPerUnitZAR) +
      (quantities.photoScansQty * cat.photo_solver.estimatedDirectCostPerUnitZAR) +
      (quantities.practiceSetsQty * cat.practice_sets.estimatedDirectCostPerUnitZAR) +
      (quantities.aiTextSessionsQty * cat.ai_text_tutoring.estimatedDirectCostPerUnitZAR);

    const revenueExclVat = finalMonthlyTotal / 1.15;
    const paymentFee = finalMonthlyTotal * 0.03;
    const netContribution = revenueExclVat - paymentFee - totalDirectCost;

    return {
      baseTierPriceZAR: basePlan.monthlyPriceZAR,
      examPapersSubtotalZAR: Number(examPapersSubtotal.toFixed(2)),
      tutorClassesSubtotalZAR: Number(tutorClassesSubtotal.toFixed(2)),
      voiceMinutesSubtotalZAR: Number(voiceMinutesSubtotal.toFixed(2)),
      photoScansSubtotalZAR: Number(photoScansSubtotal.toFixed(2)),
      practiceSetsSubtotalZAR: Number(practiceSetsSubtotal.toFixed(2)),
      aiTextSessionsSubtotalZAR: Number(aiTextSessionsSubtotal.toFixed(2)),
      totalAddOnsSubtotalZAR: Number(totalAddOnsSubtotal.toFixed(2)),
      finalMonthlyTotalZAR: Number(finalMonthlyTotal.toFixed(2)),
      netContributionZAR: Number(netContribution.toFixed(2)),
      meetsMinContributionTarget: netContribution >= 50.00
    };
  }

  resolveMergedEntitlementsWithUnitQuantities(
    learnerId: string,
    baseTier: SubscriptionTier,
    activeSubjects: string[],
    quantities: CustomPremiumCartQuantities
  ): LearnerEntitlementProfile {
    const profile = entitlementEngine.resolveLearnerEntitlements(learnerId, baseTier, activeSubjects);

    if (quantities.examPapersQty > 0) {
      profile.balances['EXAMINATION_PAPER'].totalAllowance += quantities.examPapersQty;
      profile.balances['EXAMINATION_PAPER'].remaining += quantities.examPapersQty;
    }

    if (quantities.tutorClassesQty > 0) {
      profile.balances['LIVE_CLASS_CREDIT'].totalAllowance += quantities.tutorClassesQty;
      profile.balances['LIVE_CLASS_CREDIT'].remaining += quantities.tutorClassesQty;
    }

    if (quantities.voiceMinutesQty > 0 && baseTier !== 'essential') {
      profile.balances['AI_VOICE_MINUTES'].totalAllowance += quantities.voiceMinutesQty;
      profile.balances['AI_VOICE_MINUTES'].remaining += quantities.voiceMinutesQty;
      profile.balances['AI_VOICE_MINUTES'].isAvailable = true;
    }

    if (quantities.photoScansQty > 0 && baseTier !== 'essential') {
      profile.balances['PHOTO_SOLVER_REQUEST'].totalAllowance += quantities.photoScansQty;
      profile.balances['PHOTO_SOLVER_REQUEST'].remaining += quantities.photoScansQty;
      profile.balances['PHOTO_SOLVER_REQUEST'].isAvailable = true;
    }

    if (quantities.practiceSetsQty > 0) {
      profile.balances['PRACTICE_QUESTION_SET'].totalAllowance += quantities.practiceSetsQty;
      profile.balances['PRACTICE_QUESTION_SET'].remaining += quantities.practiceSetsQty;
    }

    if (quantities.aiTextSessionsQty > 0) {
      profile.balances['AI_TUTOR_SESSION'].totalAllowance += quantities.aiTextSessionsQty;
      profile.balances['AI_TUTOR_SESSION'].remaining += quantities.aiTextSessionsQty;
      profile.balances['AI_TUTOR_SESSION'].isAvailable = true;
    }

    return profile;
  }
}

export const customSubscriptionEngine = CustomSubscriptionEngine.getInstance();
