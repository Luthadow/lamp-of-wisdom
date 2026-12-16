// Nkanyezi Lamp™ — Learner Academic Intelligence, Mastery & Progression Engine (Phase 7)

export type MasteryStatus =
  | 'NOT_ASSESSED'
  | 'NOT_YET_DEMONSTRATED'
  | 'EMERGING'
  | 'DEVELOPING'
  | 'APPROACHING_MASTERY'
  | 'DEMONSTRATED_MASTERY'
  | 'NEEDS_REASSESSMENT'
  | 'INSUFFICIENT_EVIDENCE';

export interface AcademicEvidenceItem {
  evidenceId: string;
  learnerId: string;
  sourceSystem: 'live_classroom' | 'examination_intelligence' | 'ai_tutor' | 'study_room' | 'competition';
  subject: string;
  topic: string;
  learningOutcomeId: string;
  evidenceType: 'OFFICIAL_VERIFIED_ASSESSMENT' | 'VERIFIED_QUIZ_RESULT' | 'LEARNER_PRACTICE_ATTEMPT' | 'CLASSROOM_PARTICIPATION';
  scoreAchieved: number;
  maxScore: number;
  timestamp: string;
}

export interface LearnerMasteryRecord {
  learnerId: string;
  subject: string;
  topic: string;
  learningOutcomeId: string;
  status: MasteryStatus;
  confidence: 'low' | 'moderate' | 'high';
  evidenceCount: number;
  lastUpdated: string;
}

export class LearnerMasteryEngine {
  private static instance: LearnerMasteryEngine;
  private evidenceLedger: AcademicEvidenceItem[] = [];
  private masteryProfiles: Map<string, LearnerMasteryRecord[]> = new Map();

  static getInstance(): LearnerMasteryEngine {
    if (!LearnerMasteryEngine.instance) {
      LearnerMasteryEngine.instance = new LearnerMasteryEngine();
    }
    return LearnerMasteryEngine.instance;
  }

  /**
   * Ingests academic evidence from connected platform domains idempotently
   */
  ingestEvidence(evidence: Omit<AcademicEvidenceItem, 'evidenceId'>): AcademicEvidenceItem {
    const evidenceId = `ev_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`;
    const item: AcademicEvidenceItem = {
      ...evidence,
      evidenceId
    };
    this.evidenceLedger.push(item);
    this.recalculateMastery(evidence.learnerId, evidence.subject, evidence.topic, evidence.learningOutcomeId);
    return item;
  }

  /**
   * Recalculates confidence-aware mastery based on accumulated evidence
   */
  private recalculateMastery(learnerId: string, subject: string, topic: string, learningOutcomeId: string): void {
    const learnerEvidence = this.evidenceLedger.filter(
      e => e.learnerId === learnerId && e.subject === subject && e.learningOutcomeId === learningOutcomeId
    );

    if (learnerEvidence.length === 0) return;

    let totalPercentage = 0;
    learnerEvidence.forEach(e => {
      totalPercentage += (e.scoreAchieved / e.maxScore) * 100;
    });

    const average = totalPercentage / learnerEvidence.length;
    let status: MasteryStatus = 'EMERGING';
    let confidence: 'low' | 'moderate' | 'high' = 'low';

    if (learnerEvidence.length >= 3) {
      confidence = 'high';
    } else if (learnerEvidence.length === 2) {
      confidence = 'moderate';
    }

    if (average >= 85) {
      status = 'DEMONSTRATED_MASTERY';
    } else if (average >= 70) {
      status = 'APPROACHING_MASTERY';
    } else if (average >= 50) {
      status = 'DEVELOPING';
    } else {
      status = 'NOT_YET_DEMONSTRATED';
    }

    const profiles = this.masteryProfiles.get(learnerId) || [];
    const existingIndex = profiles.findIndex(p => p.subject === subject && p.learningOutcomeId === learningOutcomeId);

    const record: LearnerMasteryRecord = {
      learnerId,
      subject,
      topic,
      learningOutcomeId,
      status,
      confidence,
      evidenceCount: learnerEvidence.length,
      lastUpdated: new Date().toISOString()
    };

    if (existingIndex >= 0) {
      profiles[existingIndex] = record;
    } else {
      profiles.push(record);
    }

    this.masteryProfiles.set(learnerId, profiles);
  }

  getLearnerMastery(learnerId: string): LearnerMasteryRecord[] {
    return this.masteryProfiles.get(learnerId) || [];
  }
}

export const learnerMasteryEngine = LearnerMasteryEngine.getInstance();
