// Nkanyezi Lamp™ — AI Usage, Provider Integration & Cost Intelligence Engine (Phase 4)

export type AIServiceType =
  | 'AI_TUTOR'
  | 'VOICE_TUTOR'
  | 'PHOTO_SOLVER'
  | 'EXAMINATION_GENERATION'
  | 'STUDY_RESOURCES'
  | 'VISUAL_INTELLIGENCE';

export interface AIModelPricing {
  provider: string;
  modelId: string;
  inputPer1kTokensZAR: number;
  outputPer1kTokensZAR: number;
  audioPerMinuteZAR?: number;
  imagePerRequestZAR?: number;
  effectiveDate: string;
  isEstimated: boolean;
}

export const AI_MODEL_PRICING_CATALOGUE: Record<string, AIModelPricing> = {
  'openai-gpt4o': {
    provider: 'OpenAI',
    modelId: 'gpt-4o',
    inputPer1kTokensZAR: 0.09, // ~ $0.005 / 1k tokens converted to ZAR
    outputPer1kTokensZAR: 0.36,
    imagePerRequestZAR: 0.18,
    effectiveDate: '2026-01-01',
    isEstimated: false
  },
  'openai-whisper-tts': {
    provider: 'OpenAI',
    modelId: 'whisper-tts',
    audioPerMinuteZAR: 0.11,
    inputPer1kTokensZAR: 0,
    outputPer1kTokensZAR: 0,
    effectiveDate: '2026-01-01',
    isEstimated: false
  },
  'anthropic-claude-3-5': {
    provider: 'Anthropic',
    modelId: 'claude-3-5-sonnet',
    inputPer1kTokensZAR: 0.05,
    outputPer1kTokensZAR: 0.27,
    effectiveDate: '2026-01-01',
    isEstimated: false
  }
};

export interface AIUsageRecord {
  requestId: string;
  learnerId: string;
  serviceType: AIServiceType;
  provider: string;
  modelId: string;
  inputTokens: number;
  outputTokens: number;
  audioMinutes?: number;
  imageRequests?: number;
  calculatedCostZAR: number;
  isEstimated: boolean;
  success: boolean;
  timestamp: string;
}

export interface AIBudgetPolicy {
  tier: string;
  allocatedBudgetZAR: number;
  warningThreshold70: number;
  warningThreshold85: number;
  hardLimit100: number;
}

export const AI_BUDGET_POLICIES: Record<string, AIBudgetPolicy> = {
  essential: {
    tier: 'Essential',
    allocatedBudgetZAR: 12.00,
    warningThreshold70: 8.40,
    warningThreshold85: 10.20,
    hardLimit100: 12.00
  },
  plus: {
    tier: 'Plus',
    allocatedBudgetZAR: 25.00,
    warningThreshold70: 17.50,
    warningThreshold85: 21.25,
    hardLimit100: 25.00
  },
  premium: {
    tier: 'Premium',
    allocatedBudgetZAR: 40.00,
    warningThreshold70: 28.00,
    warningThreshold85: 34.00,
    hardLimit100: 40.00
  }
};

export class AICostEngine {
  private static instance: AICostEngine;
  private usageLedger: AIUsageRecord[] = [];

  static getInstance(): AICostEngine {
    if (!AICostEngine.instance) {
      AICostEngine.instance = new AICostEngine();
    }
    return AICostEngine.instance;
  }

  /**
   * Calculates actual or estimated cost in ZAR for an AI operation
   */
  calculateCost(
    modelKey: string,
    inputTokens: number,
    outputTokens: number,
    audioMinutes: number = 0,
    imageRequests: number = 0
  ): { costZAR: number; isEstimated: boolean } {
    const pricing = AI_MODEL_PRICING_CATALOGUE[modelKey] || {
      provider: 'Default',
      modelId: modelKey,
      inputPer1kTokensZAR: 0.08,
      outputPer1kTokensZAR: 0.24,
      audioPerMinuteZAR: 0.10,
      imagePerRequestZAR: 0.15,
      effectiveDate: '2026-01-01',
      isEstimated: true
    };

    let cost = (inputTokens / 1000) * pricing.inputPer1kTokensZAR +
               (outputTokens / 1000) * pricing.outputPer1kTokensZAR;

    if (audioMinutes > 0 && pricing.audioPerMinuteZAR) {
      cost += audioMinutes * pricing.audioPerMinuteZAR;
    }
    if (imageRequests > 0 && pricing.imagePerRequestZAR) {
      cost += imageRequests * pricing.imagePerRequestZAR;
    }

    return {
      costZAR: Number(cost.toFixed(4)),
      isEstimated: pricing.isEstimated
    };
  }

  /**
   * Records an AI usage event into the ledger and checks budget thresholds
   */
  recordUsage(record: Omit<AIUsageRecord, 'calculatedCostZAR' | 'isEstimated'>): { usageRecord: AIUsageRecord; budgetStatus: 'normal' | 'warning_70' | 'warning_85' | 'exceeded_100' } {
    const pricingKey = record.modelId.includes('gpt') ? 'openai-gpt4o' : 'anthropic-claude-3-5';
    const calculation = this.calculateCost(
      pricingKey,
      record.inputTokens,
      record.outputTokens,
      record.audioMinutes || 0,
      record.imageRequests || 0
    );

    const fullRecord: AIUsageRecord = {
      ...record,
      calculatedCostZAR: calculation.costZAR,
      isEstimated: calculation.isEstimated
    };

    this.usageLedger.push(fullRecord);

    // Calculate total spend for learner in current period
    const learnerTotal = this.usageLedger
      .filter(r => r.learnerId === record.learnerId && r.success)
      .reduce((sum, r) => sum + r.calculatedCostZAR, 0);

    const policy = AI_BUDGET_POLICIES['plus']; // Default mock tier
    let budgetStatus: 'normal' | 'warning_70' | 'warning_85' | 'exceeded_100' = 'normal';

    if (learnerTotal >= policy.hardLimit100) {
      budgetStatus = 'exceeded_100';
    } else if (learnerTotal >= policy.warningThreshold85) {
      budgetStatus = 'warning_85';
    } else if (learnerTotal >= policy.warningThreshold70) {
      budgetStatus = 'warning_70';
    }

    return { usageRecord: fullRecord, budgetStatus };
  }

  getLearnerTotalCost(learnerId: string): number {
    return this.usageLedger
      .filter(r => r.learnerId === learnerId && r.success)
      .reduce((sum, r) => sum + r.calculatedCostZAR, 0);
  }
}

export const aiCostEngine = AICostEngine.getInstance();
