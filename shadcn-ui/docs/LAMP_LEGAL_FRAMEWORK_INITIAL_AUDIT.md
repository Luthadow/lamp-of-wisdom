# Lamp of Wisdom™ — Enterprise Legal Framework Initial Audit

## 1. Executive Mandate & Legal Baseline
This initial audit evaluates legal document requirements, privacy architecture (POPIA / CPA / ECTA / GDPR), child safeguarding policies, tutor participation terms, subscription disclosures, and AI disclaimers for **Lamp of Wisdom™**.

All drafted legal documents are formally classified as:
`DRAFT — SUBJECT TO QUALIFIED LEGAL REVIEW`

## 2. Platform Alignment & Core Legal Controls
- **Enterprise Legal Engine (`enterpriseLegalGovernanceEngine.ts`)**: Manages the central legal document catalogue and user consent tracking (`recordUserConsent`, `verifyUserConsent`) for explicit versioned acceptance across all 6 web workspaces and 5 native Android applications.
- **Privacy & POPIA Compliance**:
  - Enforces least privilege data collection and guardian consent workflows for minor learners.
  - Payer/Guardian Isolation: Paying parents do not automatically receive unrestricted access to private learner notes or private AI study conversations.
- **Child Safeguarding**: Adult-to-minor unsolicited private messaging is strictly prohibited; live classrooms utilize teacher moderation and recording consent protocols.
- **Commercial & Pricing Compliance**: Terms accurately reflect approved pricing (Essential R149, Plus R249, Premium R349, Custom Premium R349 + Add-ons) and tutor compensation rules (R6/R7/R8 rates based on 30-minute verified attendance).
- **Commercial Activation Switches**: All 5 server-side switches (`subscriptionPaymentActivation`, `recurringBillingActivation`, `addOnPurchaseActivation`, `tutorPayoutActivation`, `bankTransferActivation`) remain strictly **BLOCKED**.
