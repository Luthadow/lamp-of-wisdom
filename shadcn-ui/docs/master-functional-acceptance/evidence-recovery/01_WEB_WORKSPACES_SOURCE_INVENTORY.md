# Lamp of Wisdom™ — Six Web Workspaces Source Inventory Report

## 1. Web Workspaces Source Inventory Overview
This document catalogs the exact source file paths, React components, state hooks, and API endpoints for all 6 web workspaces.

## 2. Web Workspace Source Inventory Table

| Workspace ID & Name | Route | Source Component File | State Hooks / ViewModels | API Endpoint | Status |
|---|---|---|---|---|:---:|
| **Command Centre** | `/admin` | `src/components/features/SuperAdminDashboard.tsx` | `useState`, `superAdminEngine.ts` | `/api/v1/admin/telemetry` | SOURCE VERIFIED |
| **School Command Centre** | `/school` | `src/components/features/SchoolCommandCentre.tsx` | `useState`, `masterSystemAssessmentEngine.ts` | `/api/v1/institutions/details` | SOURCE VERIFIED |
| **Teacher Studio** | `/teacher` | `src/components/features/TeacherStudio.tsx` | `useState`, `teachingMaterialService.ts` | `/api/v1/materials/prepare` | SOURCE VERIFIED |
| **Learner Universe** | `/learner` | `src/components/features/LearnerUniverse.tsx` | `useState`, `learnerMasteryEngine.ts` | `/api/v1/learner/dashboard` | SOURCE VERIFIED |
| **Parent Connect** | `/parent` | `src/components/features/ParentConnect.tsx` | `useState`, `subscriptionEntitlementService.ts` | `/api/v1/guardians/summary` | SOURCE VERIFIED |
| **District Governance** | `/governance` | `src/components/features/DistrictGovernance.tsx` | `useState`, `academicImpactEngine.ts` | `/api/v1/governance/reports` | SOURCE VERIFIED |
