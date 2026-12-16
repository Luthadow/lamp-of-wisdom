# Lamp of Wisdom™ — Frontend vs. Backend Authority Reconciliation Report

## 1. Authority Reconciliation Matrix

| TypeScript Engine / File | Role & Authority Classification | ASP.NET Core 8 Backend Counterpart | PostgreSQL Entity | Server-Side Enforcement Check |
|---|---|---|---|---|
| `commercialEngine.ts` | Frontend Calculation & Presentation | `CommercialService.cs` | `SubscriptionPlans` | Server calculates all invoices & net contribution margins |
| `entitlementEngine.ts` | Frontend Usage & Balance View | `EntitlementService.cs` | `EntitlementBalances` | Server checks remaining allowances before operation execution |
| `customSubscriptionEngine.ts` | Dynamic Shopping Cart Calculator | `QuotationService.cs` | `SubscriptionQuotations` | Server recalculates line subtotals & R1,184/mo reference cart |
| `liveClassroomOrchestrator.ts` | Media Session Orchestration | `ClassroomOrchestratorService.cs` | `ClassroomSessions` | Server enforces 400-learner limit & issues LiveKit JWT tokens |
| `tutorCompensationEngine.ts` | Compensation Liability Calculator | `TutorCompensationService.cs` | `TutorCompensationLedger` | Server calculates 30-min attendance & accrues R6/R7/R8 liabilities |
| `learnerMasteryEngine.ts` | Mastery Evaluation & Ingestion | `MasteryIntelligenceService.cs` | `AcademicEvidenceLedger` | Server evaluates confidence-weighted status & updates mastery |
| `teachingMaterialService.ts` | AI Content Package Generation | `TeachingMaterialIntelligenceService.cs` | `TeachingMaterials` | Server manages tutor approval states & class distribution |
| `subscriptionEntitlementService.ts` | Entitlement & Access Check | `SubscriptionEntitlementService.cs` | `UserSubscriptions` | Server blocks Essential tier access to Voice AI & Photo Solver |
| `aiCostEngine.ts` | AI Budget & Cost Governance | `AiCostGovernanceService.cs` | `AiCostLedger` | Server tracks ZAR spend and enforces 70/85/100% budget alerts |
| `enterpriseCommercialInfrastructureEngine.ts` | Commercial Switch Governance | `CommercialActivationService.cs` | Server Activation Policy | Server enforces BLOCKED status for all 5 activation switches |

## 2. Server-Side Bypass Protection
Client applications (React 18 & Kotlin/Compose Android apps) consume backend REST APIs (`/api/v1/...`). Direct API requests that manipulate client state or attempt to bypass entitlements are rejected server-side with 403 Forbidden or 400 Bad Request.
