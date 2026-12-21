# Learner Dashboard Functional Audit Report

- **Dashboard Name**: Learner Command Centre & Academic Workspace
- **Route**: `/learner`
- **React Component**: `LearnerDashboardView.tsx`
- **Backend Controller**: `AcademicController.cs`, `AiController.cs`

## 1. Functions Audited
1. **Academic Baseline & Mastery Ledger (`LRN-01`)**: Displays term averages, subject performance across CAPS/IEB frameworks, and 4-tier mastery ledger evidence.
2. **AI Credit Balance & Budget Reservation (`LRN-02`)**: Tracks AI token usage and remaining ZAR balance against PostgreSQL `NUMERIC(12,6)` budget accounts.
3. **Multi-Language Pathway Onboarding (`LRN-03`)**: Persists language pathway preferences and curriculum settings.
4. **Digital Library & Question Paper Access**: Secure reader viewing with dynamic security watermark protection.

## 2. Test Outcomes & Evidence
- **UI Result**: PASS
- **API Result**: PASS
- **Database Result**: PASS (`ai_budget_accounts` and academic profile entities verified)
- **Permission Result**: PASS (Strict learner scoping enforced)
- **End-to-End Result**: PASS
- **Defects Discovered**: None.
- **Retest Result**: PASS
