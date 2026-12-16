// Lamp of Wisdom™ — Subscription Profitability, Cost Protection & Commercial Engine

export type SubscriptionTier = 'essential' | 'plus' | 'premium';
export type BillingFrequency = 'monthly' | 'annual';

export interface PlanPricing {
  tier: SubscriptionTier;
  name: string;
  monthlyPriceZAR: number; // VAT inclusive
  annualPriceZAR: number; // 5% discount against 12 months (R1,698.60 / R2,838.60 / R3,978.60)
  maxSubjects: number;
  aiSessionsPerSubject: number;
  totalAISessions: number;
  aiVoiceMinutes: number; // Essential: 0, Plus: 15, Premium: 30
  examPapersPerSubject: number;
  totalExamPapers: number;
  photoSolverRequests: number; // Essential: 0, Plus: 10, Premium: 25
  competitionEntries: number;
  liveClassCredits: number; // Essential: 2, Plus: 5, Premium: 8
  practiceSetsPerSubject: number;
  totalPracticeSets: number;
  estimatedDirectCost: number; // variable cost budget
  minContributionTarget: number; // R50 minimum target
}

export const RESTRUCTURED_SUBSCRIPTION_CATALOGUE: Record<SubscriptionTier, PlanPricing> = {
  essential: {
    tier: 'essential',
    name: 'Lamp Essential',
    monthlyPriceZAR: 149,
    annualPriceZAR: 1698.60,
    maxSubjects: 6,
    aiSessionsPerSubject: 0,
    totalAISessions: 0, // No general AI tutoring as unlimited entitlement
    aiVoiceMinutes: 0, // STRICT: 0 mins Voice AI
    examPapersPerSubject: 2,
    totalExamPapers: 12,
    photoSolverRequests: 0, // STRICT: 0 Photo Solver requests
    competitionEntries: 4,
    liveClassCredits: 2,
    practiceSetsPerSubject: 4,
    totalPracticeSets: 24,
    estimatedDirectCost: 28.00,
    minContributionTarget: 50.00
  },
  plus: {
    tier: 'plus',
    name: 'Lamp Plus',
    monthlyPriceZAR: 249,
    annualPriceZAR: 2838.60,
    maxSubjects: 10,
    aiSessionsPerSubject: 8,
    totalAISessions: 80,
    aiVoiceMinutes: 15, // STRICT: 15 mins Voice AI
    examPapersPerSubject: 5,
    totalExamPapers: 30,
    photoSolverRequests: 10, // STRICT: 10 scans/mo
    competitionEntries: 12,
    liveClassCredits: 5,
    practiceSetsPerSubject: 12,
    totalPracticeSets: 80,
    estimatedDirectCost: 65.00,
    minContributionTarget: 50.00
  },
  premium: {
    tier: 'premium',
    name: 'Lamp Premium',
    monthlyPriceZAR: 349,
    annualPriceZAR: 3978.60,
    maxSubjects: 14,
    aiSessionsPerSubject: 15,
    totalAISessions: 150,
    aiVoiceMinutes: 30, // STRICT: 30 mins Voice AI
    examPapersPerSubject: 10,
    totalExamPapers: 60,
    photoSolverRequests: 25, // STRICT: 25 scans/mo
    competitionEntries: 30,
    liveClassCredits: 8,
    practiceSetsPerSubject: 25,
    totalPracticeSets: 200,
    estimatedDirectCost: 110.00,
    minContributionTarget: 50.00
  }
};

export interface ContributionMarginReport {
  tier: SubscriptionTier;
  monthlyRevenueGross: number;
  vatAmount: number;
  revenueExcludingVat: number;
  paymentProcessingFee: number;
  estimatedDirectCost: number;
  netContribution: number;
  marginStatus: 'GREEN' | 'AMBER' | 'RED';
  meetsTarget: boolean; // >= R50
}

export class CommercialEngine {
  private static instance: CommercialEngine;

  static getInstance(): CommercialEngine {
    if (!CommercialEngine.instance) {
      CommercialEngine.instance = new CommercialEngine();
    }
    return CommercialEngine.instance;
  }

  /**
   * Calculates actual/projected contribution margin excluding VAT (15%) and variable costs (Target >= R50)
   */
  calculateContribution(tier: SubscriptionTier, frequency: BillingFrequency = 'monthly'): ContributionMarginReport {
    const plan = RESTRUCTURED_SUBSCRIPTION_CATALOGUE[tier];
    const grossPrice = frequency === 'monthly' ? plan.monthlyPriceZAR : plan.annualPriceZAR / 12;

    // VAT calculation (15% inclusive)
    const revenueExclVat = grossPrice / 1.15;
    const vatAmount = grossPrice - revenueExclVat;

    // 3% payment processing fee on gross
    const paymentFee = grossPrice * 0.03;

    const netContribution = revenueExclVat - paymentFee - plan.estimatedDirectCost;

    let marginStatus: 'GREEN' | 'AMBER' | 'RED' = 'GREEN';
    if (netContribution >= 70.00) {
      marginStatus = 'GREEN';
    } else if (netContribution >= 50.00) {
      marginStatus = 'AMBER';
    } else {
      marginStatus = 'RED';
    }

    return {
      tier,
      monthlyRevenueGross: Number(grossPrice.toFixed(2)),
      vatAmount: Number(vatAmount.toFixed(2)),
      revenueExcludingVat: Number(revenueExclVat.toFixed(2)),
      paymentProcessingFee: Number(paymentFee.toFixed(2)),
      estimatedDirectCost: plan.estimatedDirectCost,
      netContribution: Number(netContribution.toFixed(2)),
      marginStatus,
      meetsTarget: netContribution >= plan.minContributionTarget
    };
  }
}

export const SUBSCRIPTION_CATALOGUE = RESTRUCTURED_SUBSCRIPTION_CATALOGUE;
export const commercialEngine = CommercialEngine.getInstance();
