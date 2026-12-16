// Nkanyezi Lamp™ — Live Classroom Intelligence, Advanced AI Teaching Assistance & Learning Analytics Engine (Phase 5)

export interface ClassroomContext {
  sessionId: string;
  subject: string;
  grade: string;
  curriculum: string;
  topic: string;
  learningObjectives: string[];
  activeStage: 'explanation' | 'guided_practice' | 'independent_practice' | 'assessment' | 'revision';
}

export interface MisconceptionObservation {
  observationId: string;
  sessionId: string;
  learnerId: string;
  topic: string;
  observedError: string;
  possibleMisconception: string;
  confidence: 'low' | 'moderate' | 'high';
  suggestedIntervention: string;
}

export interface TeachingInterventionRecommendation {
  recommendationId: string;
  sessionId: string;
  triggerReason: string;
  recommendedAction: string;
  evidence: string;
  acceptedByTutor: boolean;
}

export class LiveClassroomIntelligenceEngine {
  private static instance: LiveClassroomIntelligenceEngine;
  private contexts: Map<string, ClassroomContext> = new Map();
  private misconceptions: Map<string, MisconceptionObservation[]> = new Map();
  private recommendations: Map<string, TeachingInterventionRecommendation[]> = new Map();

  static getInstance(): LiveClassroomIntelligenceEngine {
    if (!LiveClassroomIntelligenceEngine.instance) {
      LiveClassroomIntelligenceEngine.instance = new LiveClassroomIntelligenceEngine();
    }
    return LiveClassroomIntelligenceEngine.instance;
  }

  setContext(sessionId: string, context: ClassroomContext): void {
    this.contexts.set(sessionId, context);
  }

  getContext(sessionId: string): ClassroomContext | undefined {
    return this.contexts.get(sessionId);
  }

  /**
   * Analyzes learner responses/questions to detect evidence-based misconceptions
   */
  recordMisconception(observation: Omit<MisconceptionObservation, 'observationId'>): MisconceptionObservation {
    const list = this.misconceptions.get(observation.sessionId) || [];
    const record: MisconceptionObservation = {
      ...observation,
      observationId: `misc_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`
    };
    list.push(record);
    this.misconceptions.set(observation.sessionId, list);
    return record;
  }

  getMisconceptions(sessionId: string): MisconceptionObservation[] {
    return this.misconceptions.get(sessionId) || [];
  }

  /**
   * Generates a contextual teaching intervention recommendation based on live classroom evidence
   */
  generateIntervention(sessionId: string, triggerReason: string, recommendedAction: string, evidence: string): TeachingInterventionRecommendation {
    const list = this.recommendations.get(sessionId) || [];
    const rec: TeachingInterventionRecommendation = {
      recommendationId: `rec_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      sessionId,
      triggerReason,
      recommendedAction,
      evidence,
      acceptedByTutor: false
    };
    list.push(rec);
    this.recommendations.set(sessionId, list);
    return rec;
  }
}

export const liveClassroomIntelligence = LiveClassroomIntelligenceEngine.getInstance();
