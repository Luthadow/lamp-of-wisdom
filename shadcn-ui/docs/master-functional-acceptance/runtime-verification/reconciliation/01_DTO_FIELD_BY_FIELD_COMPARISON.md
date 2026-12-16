# Lamp of Wisdom™ — DTO Field-by-Field Comparison & Contract Reconciliation Report

## 1. DTO Discrepancy Resolution Overview
This report resolves the 4 reported DTO mapping ambiguities by separating request payloads from response models and aligning C# DTOs, React TypeScript interfaces, and Kotlin Android data classes.

## 2. Reconciled DTO Mapping Matrix

### 1. Endpoint 5: GET `/api/v1/guardians/summary`
- **Previous Report Discrepancy**: `UserLegalConsentRecord` was incorrectly listed as the response DTO.
- **Correction**: `UserLegalConsentRecord` represents POPIA legal consent entries. The authoritative response DTO for `/api/v1/guardians/summary` is `GuardianSummaryResponse` (C# `GuardianSummaryDto.cs`), containing `learnerDisplayName`, `reportingPeriod`, `approvedActivitySummary`, and `upcomingActivities`.

### 2. Endpoint 6: GET `/api/v1/governance/reports`
- **Previous Report Discrepancy**: `AcademicImpactDimensionMetrics` was listed directly as the response DTO.
- **Correction**: `AcademicImpactDimensionMetrics` represents raw learning research dimensions. The authoritative response DTO for `/api/v1/governance/reports` is `GovernanceReportResponse` (C# `GovernanceReportDto.cs`), wrapping aggregate metrics, district compliance scores, and incident logs.

### 3. Endpoint 7: POST `/api/v1/classroom/admit`
- **Previous Report Discrepancy**: `ClassroomAdmitRequestDto.cs` was compared directly against `LiveKitAdmissionResult`.
- **Correction**: `ClassroomAdmitRequestDto.cs` is the **request DTO** sent by the client (`sessionId`, `participantId`, `name`, `role`). `LiveKitAdmissionResult` (C# `ClassroomAdmitResponseDto.cs`) is the **response DTO** returned by the server (`success`, `roomToken`, `isPublisher`).

### 4. Endpoint 3: POST `/api/v1/materials/prepare`
- **Previous Report Discrepancy**: `TeachingMaterialRequestDto.cs` was compared directly against `TeachingMaterialItem`.
- **Correction**: `TeachingMaterialRequestDto.cs` is the **request DTO** (`title`, `materialType`, `academicContext`). `TeachingMaterialItem` (C# `TeachingMaterialResponseDto.cs`) is the **response DTO** returned after generation and database insertion.
