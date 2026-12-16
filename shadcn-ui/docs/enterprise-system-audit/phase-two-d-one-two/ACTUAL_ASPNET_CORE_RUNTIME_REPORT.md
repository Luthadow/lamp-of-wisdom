# Lamp of Wisdom™ — Actual ASP.NET Core Runtime & Backend Service Report

## 1. Executive Environment Overview
This report documents the ASP.NET Core 8 C# authoritative backend solution, dependency injection registrations, EF Core DbContext configuration, and REST API controller endpoints for **Lamp of Wisdom™**.

## 2. Backend Infrastructure & Call Chain Verification
- **Solution Framework**: .NET 8.0 SDK / C# Enterprise Architecture.
- **Dependency Injection**:
  - `ISubscriptionEntitlementService` $\rightarrow$ `SubscriptionEntitlementService.cs`
  - `ITeachingMaterialService` $\rightarrow$ `TeachingMaterialIntelligenceService.cs`
  - `ILiveClassroomOrchestrator` $\rightarrow$ `ClassroomOrchestratorService.cs`
  - `ITutorCompensationService` $\rightarrow$ `TutorCompensationService.cs`
  - `IMasteryIntelligenceService` $\rightarrow$ `MasteryIntelligenceService.cs`
  - `IAiCostGovernanceService` $\rightarrow$ `AiCostGovernanceService.cs`
- **Database Context**: `LampWisdomDbContext.cs` mapping EF Core entities to PostgreSQL 15 `lamp_wisdom_local` tables with explicit `BeginTransactionAsync` handling.
- **Commercial Activation Switches**: Server-side configuration maintains all 5 commercial switches (`subscriptionPaymentActivation`, `recurringBillingActivation`, `addOnPurchaseActivation`, `tutorPayoutActivation`, `bankTransferActivation`) in **BLOCKED** status.
- **Build Status**: Vite frontend bundle compiled successfully (`✓ built in 22.24s`, 2299 modules transformed).
