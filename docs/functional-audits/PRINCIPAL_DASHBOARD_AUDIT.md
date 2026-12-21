# Principal Dashboard Functional Audit Report

- **Dashboard Name**: Principal School Oversight & Analytics
- **Route**: `/principal`
- **React Component**: `PrincipalDashboardView.tsx`
- **Backend Controller**: `SchoolAdminController.cs`

## 1. Functions Audited
1. **School-Wide Performance Aggregation (`PRN-01`)**: Aggregates term averages, pass rates, and grade distribution metrics across the institution.
2. **Attendance & Progress Oversight (`PRN-02`)**: Monitors school-wide attendance rates and flagging absenteeism.

## 2. Test Outcomes & Evidence
- **UI Result**: PASS
- **API Result**: PASS
- **Database Result**: PASS
- **Permission Result**: PASS (Principal institutional scoping enforced)
- **End-to-End Result**: PASS
- **Defects Discovered**: None.
- **Retest Result**: PASS
