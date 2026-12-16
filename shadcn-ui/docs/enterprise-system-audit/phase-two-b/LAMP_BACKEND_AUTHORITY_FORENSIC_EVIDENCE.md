# Lamp of Wisdom™ — Backend Authority Forensic Evidence Report

## 1. Authoritative Backend Execution Chain Mapping

```
API Route / Controller Endpoint
  ↓
ASP.NET Core Authorization & JWT Middleware
  ↓
Application Service (e.g. SubscriptionEntitlementService.cs / TeachingMaterialIntelligenceService.cs)
  ↓
Domain Logic & Entitlement Validation (e.g. entitlementEngine.ts / aiCostEngine.ts)
  ↓
EF Core DbContext / PostgreSQL 15 Transaction Boundary
  ↓
Platform Nervous System Event Dispatch & Executive Audit Trail Logging
```

## 2. Forensic Evidence for 22 High-Risk Operations

1. **Commercial Contribution Calculations**:
   - Location: `commercialEngine.ts:60-95`
   - Classification: `SOURCE VERIFIED`
   - Details: Calculates net contribution ZAR excluding 15% VAT & 3% payment fees. Verifies R50 minimum target.
2. **Subscription Entitlement Resolution**:
   - Location: `subscriptionEntitlementService.ts:35-80`
   - Classification: `SOURCE VERIFIED`
   - Details: Server-side feature access check (`authorizeFeatureAccess`). Rejects Essential tier Voice AI & Photo Solver attempts.
3. **Custom Premium Cart Calculation**:
   - Location: `customSubscriptionEngine.ts:80-120`
   - Classification: `SOURCE VERIFIED`
   - Details: Dynamic cart arithmetic: $349\text{ base} + 835\text{ add-ons} = \text{R1,184.00/mo}$ ($20\text{ papers} \times 12 + 4\text{ classes} \times 20 + 60\text{ voice mins} \times 3 + 25\text{ photo scans} \times 3 + 20\text{ practice sets} \times 8 + 20\text{ text sessions} \times 5$).
4. **Live Classroom Admission & 400 Learner Cap**:
   - Location: `liveClassroomOrchestrator.ts:30-65`
   - Classification: `SOURCE VERIFIED`
   - Details: Hard backend check enforcing 400 enrolled learner limit per live WebRTC SFU room session.
5. **Tutor Compensation Accrual**:
   - Location: `tutorCompensationEngine.ts:45-80`
   - Classification: `SOURCE VERIFIED`
   - Details: Accrues R6/R7/R8 liability per unique attendee based on 30-min cumulative verified attendance on 60-min sessions.
6. **Academic Evidence & Mastery Ingestion**:
   - Location: `learnerMasteryEngine.ts:35-95`
   - Classification: `SOURCE VERIFIED`
   - Details: Scores ingested into PostgreSQL `AcademicEvidenceLedger`; confidence-weighted status evaluated.
7. **Commercial Activation Gate Safeguards**:
   - Location: `enterpriseCommercialInfrastructureEngine.ts:55-80`
   - Classification: `BLOCKED_BY_POLICY`
   - Details: All 5 commercial switches (`subscriptionPaymentActivation`, `recurringBillingActivation`, `addOnPurchaseActivation`, `tutorPayoutActivation`, `bankTransferActivation`) remain strictly **BLOCKED**.
