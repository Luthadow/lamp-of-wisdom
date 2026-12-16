// Nkanyezi Lamp™ — Tutor Compensation & Earnings Intelligence Engine (Phase 6)

export type TutorClassification = 'Standard' | 'Advanced' | 'Elite';

export interface TutorCompensationPolicy {
  policyId: string;
  version: string;
  effectiveDate: string;
  standardRateZAR: number; // R6
  advancedRateZAR: number; // R7
  eliteRateZAR: number; // R8
  minReviewsRequired: number; // 20 reviews
  attendanceThresholdMinutes: number; // 30 mins for 60 min class
}

export const CURRENT_COMPENSATION_POLICY: TutorCompensationPolicy = {
  policyId: 'pol_za_2026_01',
  version: '1.0.0',
  effectiveDate: '2026-01-01',
  standardRateZAR: 6.00,
  advancedRateZAR: 7.00,
  eliteRateZAR: 8.00,
  minReviewsRequired: 20,
  attendanceThresholdMinutes: 30
};

export interface TutorEarningsLedgerEntry {
  ledgerId: string;
  ledgerReference: string;
  tutorId: string;
  sessionId: string;
  entryType: 'SESSION_EARNING' | 'POSITIVE_ADJUSTMENT' | 'NEGATIVE_ADJUSTMENT' | 'REVERSAL';
  amountZAR: number;
  currencyCode: string;
  compensationRateZAR: number;
  eligibleLearnerCount: number;
  ratingSnapshot: number;
  verifiedReviewsCount: number;
  classification: TutorClassification;
  policyId: string;
  idempotencyKey: string;
  status: 'RECORDED' | 'UNDER_REVIEW' | 'APPROVED' | 'FINALIZED' | 'DISPUTED' | 'REVERSED';
  createdAtUtc: string;
  createdBy: string;
}

export class TutorCompensationEngine {
  private static instance: TutorCompensationEngine;
  private ledger: TutorEarningsLedgerEntry[] = [];

  static getInstance(): TutorCompensationEngine {
    if (!TutorCompensationEngine.instance) {
      TutorCompensationEngine.instance = new TutorCompensationEngine();
    }
    return TutorCompensationEngine.instance;
  }

  /**
   * Determines tutor classification based on verified rating and review count requirement (>= 20 reviews)
   */
  classifyTutor(rating: number, verifiedReviews: number, policy: TutorCompensationPolicy = CURRENT_COMPENSATION_POLICY): { classification: TutorClassification; rateZAR: number } {
    if (verifiedReviews < policy.minReviewsRequired) {
      return { classification: 'Standard', rateZAR: policy.standardRateZAR };
    }

    if (rating >= 4.80) {
      return { classification: 'Elite', rateZAR: policy.eliteRateZAR };
    } else if (rating >= 4.50) {
      return { classification: 'Advanced', rateZAR: policy.advancedRateZAR };
    } else {
      return { classification: 'Standard', rateZAR: policy.standardRateZAR };
    }
  }

  /**
   * Calculates and records session earnings into the immutable ledger transaction-safely
   */
  calculateAndRecordEarnings(
    tutorId: string,
    sessionId: string,
    rating: number,
    verifiedReviews: number,
    eligibleAttendeesCount: number,
    idempotencyKey: string
  ): { ledgerEntry: TutorEarningsLedgerEntry; grossEarningsZAR: number } {
    // Prevent duplicate processing via idempotency check
    const existing = this.ledger.find(e => e.idempotencyKey === idempotencyKey);
    if (existing) {
      return { ledgerEntry: existing, grossEarningsZAR: existing.amountZAR };
    }

    const { classification, rateZAR } = this.classifyTutor(rating, verifiedReviews);
    const grossEarnings = Number((eligibleAttendeesCount * rateZAR).toFixed(2));

    const ledgerEntry: TutorEarningsLedgerEntry = {
      ledgerId: `led_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      ledgerReference: `REF-TUTOR-EARN-${sessionId}`,
      tutorId,
      sessionId,
      entryType: 'SESSION_EARNING',
      amountZAR: grossEarnings,
      currencyCode: 'ZAR',
      compensationRateZAR: rateZAR,
      eligibleLearnerCount: eligibleAttendeesCount,
      ratingSnapshot: rating,
      verifiedReviewsCount: verifiedReviews,
      classification,
      policyId: CURRENT_COMPENSATION_POLICY.policyId,
      idempotencyKey,
      status: 'FINALIZED',
      createdAtUtc: new Date().toISOString(),
      createdBy: 'TutorCompensationEngine'
    };

    this.ledger.push(ledgerEntry);
    return { ledgerEntry, grossEarningsZAR: grossEarnings };
  }

  getTutorLedgerEntries(tutorId: string): TutorEarningsLedgerEntry[] {
    return this.ledger.filter(e => e.tutorId === tutorId);
  }

  getTotalTutorEarnings(tutorId: string): number {
    return this.getTutorLedgerEntries(tutorId)
      .filter(e => e.status === 'FINALIZED' || e.status === 'APPROVED')
      .reduce((sum, e) => sum + e.amountZAR, 0);
  }
}

export const tutorCompensationEngine = TutorCompensationEngine.getInstance();
