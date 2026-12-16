# Lamp of Wisdom™ — APS Boundary & Rule Validation Report (Phase II-E.1)

## 1. Boundary & Calculation Rule Verification

| Mark Input Range / Value | Expected Achievement Level | Evaluated APS Level | Validation Status |
|---|:---:|:---:|:---:|
| **Percentage < 0% (e.g. -10%)** | Exception / Invalid | Rejected (Error Thrown) | **PASS** |
| **0% — 29%** | Level 1 | 1 Point | **PASS** |
| **30% (Exact Boundary)** | Level 2 | 2 Points | **PASS** |
| **39% (Boundary)** | Level 2 | 2 Points | **PASS** |
| **40% (Exact Boundary)** | Level 3 | 3 Points | **PASS** |
| **49% (Boundary)** | Level 3 | 3 Points | **PASS** |
| **50% (Exact Boundary)** | Level 4 | 4 Points | **PASS** |
| **59% (Boundary)** | Level 4 | 4 Points | **PASS** |
| **60% (Exact Boundary)** | Level 5 | 5 Points | **PASS** |
| **69% (Boundary)** | Level 5 | 5 Points | **PASS** |
| **70% (Exact Boundary)** | Level 6 | 6 Points | **PASS** |
| **79% (Boundary)** | Level 6 | 6 Points | **PASS** |
| **80% — 100% (Exact Boundary)**| Level 7 | 7 Points | **PASS** |
| **Percentage > 100% (e.g. 115%)**| Exception / Invalid | Rejected (Error Thrown) | **PASS** |
| **Life Orientation (85%)** | LO Capped Level | 1 Point (Excluded from Top 6) | **PASS** |

## 2. Framework & Subject Rules
- **NSC / IEB Qualification Alignment**: Pure Mathematics Level 6+ (70%+) required for Engineering/Science degrees. Mathematical Literacy input generates an explicit prerequisite failure warning (`PREREQUISITE_FAILURE`).
- **Life Orientation Exclusion**: Life Orientation is capped at 1 point for marks $\ge 80\%$ and filtered out of the top 6 subjects calculation per South African university entry standards.
- **Backend Authority**: Evaluated via ASP.NET Core `CareerGuidanceController.cs` (`POST /api/v1/career/evaluate`).
