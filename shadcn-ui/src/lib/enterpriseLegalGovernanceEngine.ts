// Lamp of Wisdom™ — Enterprise Legal Framework, POPIA Privacy & Child Safeguarding Engine

export interface LegalDocumentRecord {
  docId: string;
  docTitle: string;
  category: 'terms' | 'privacy' | 'safeguarding' | 'commercial' | 'ai_academic' | 'institutional';
  version: string;
  jurisdiction: 'South Africa (POPIA/ECTA/CPA)' | 'International (GDPR/COPPA)';
  status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW' | 'APPROVED' | 'PUBLISHED';
  effectiveDate: string;
}

export interface UserLegalConsentRecord {
  consentId: string;
  userUuid: string;
  userRole: string;
  docId: string;
  docVersion: string;
  acceptedAt: string;
  ipAddress: string;
  isGuardianConsent: boolean;
}

export class EnterpriseLegalGovernanceEngine {
  private static instance: EnterpriseLegalGovernanceEngine;
  private userConsents: UserLegalConsentRecord[] = [];

  static getInstance(): EnterpriseLegalGovernanceEngine {
    if (!EnterpriseLegalGovernanceEngine.instance) {
      EnterpriseLegalGovernanceEngine.instance = new EnterpriseLegalGovernanceEngine();
    }
    return EnterpriseLegalGovernanceEngine.instance;
  }

  /**
   * Retrieves the comprehensive catalogue of enterprise legal documents
   */
  getLegalDocumentCatalogue(): LegalDocumentRecord[] {
    return [
      { docId: 'doc_master_terms', docTitle: 'Master Terms & Conditions', category: 'terms', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_privacy_popia', docTitle: 'Privacy & POPIA Compliance Policy', category: 'privacy', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_safeguarding', docTitle: 'Child Safeguarding & Minor Protection Policy', category: 'safeguarding', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_tutor_terms', docTitle: 'Tutor Participation & Compensation Agreement (R6/R7/R8)', category: 'commercial', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_sub_terms', docTitle: 'Subscription & Add-on Marketplace Policy', category: 'commercial', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_ai_disclaimer', docTitle: 'AI Tutor & Academic Integrity Disclaimer', category: 'ai_academic', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_live_classroom', docTitle: 'Live Classroom & WebRTC Media Consent Policy', category: 'safeguarding', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' },
      { docId: 'doc_school_agree', docTitle: 'School & Institutional Subscription Agreement', category: 'institutional', version: '2026.1.0-draft', jurisdiction: 'South Africa (POPIA/ECTA/CPA)', status: 'DRAFT_SUBJECT_TO_LEGAL_REVIEW', effectiveDate: '2026-03-01' }
    ];
  }

  /**
   * Records user explicit acceptance of a legal document version
   */
  recordUserConsent(userUuid: string, userRole: string, docId: string, docVersion: string, isGuardianConsent: boolean = false): UserLegalConsentRecord {
    const consentRecord: UserLegalConsentRecord = {
      consentId: `cst_${Date.now()}_${Math.random().toString(36).substr(2, 5)}`,
      userUuid,
      userRole,
      docId,
      docVersion,
      acceptedAt: new Date().toISOString(),
      ipAddress: '127.0.0.1 (Local Authority)',
      isGuardianConsent
    };
    this.userConsents.push(consentRecord);
    return consentRecord;
  }

  /**
   * Verifies if a user has accepted the latest version of a required legal document
   */
  verifyUserConsent(userUuid: string, docId: string, docVersion: string): boolean {
    return this.userConsents.some(c => c.userUuid === userUuid && c.docId === docId && c.docVersion === docVersion);
  }
}

export const enterpriseLegalEngine = EnterpriseLegalGovernanceEngine.getInstance();
