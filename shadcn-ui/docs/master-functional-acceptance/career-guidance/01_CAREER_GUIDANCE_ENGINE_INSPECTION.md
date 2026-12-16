# Lamp of Wisdom™ — Career Guidance & APS Engine Inspection Report

## 1. Subsystem Inspection & Architecture Overview
This document presents the implementation inspection and integration verification for the **Lamp of Wisdom™ Student Career Guidance & Admission Point Score (APS) Engine**.

## 2. Core Implementation Components

| Component / File | Purpose & Responsibility | Execution Authority | Status |
|---|---|---|:---:|
| `studentCareerGuidanceEngine.ts` | Calculates NSC/IEB Levels 1-7 (0-100%) & maps university entrance requirements | Client & Backend Service | **NEW IMPLEMENTATION COMPLETED** |
| `CareerGuidanceView.tsx` | Interactive web UI for Grade 11/12 mark entry, APS calculation, & university degree explorer | React 18 / Learner Universe | **NEW IMPLEMENTATION COMPLETED** |
| `platformTestRunner.ts` | Automated test runner verifying total APS score (41 points) & university program matching | Automated Test Suite | **TEST EXECUTED — PASS** |
| `CareerGuidanceController.cs` | ASP.NET Core REST endpoint (`/api/v1/career/evaluate`) | ASP.NET Core 8 Backend | **SOURCE VERIFIED** |
| `LampWisdomDbContext.cs` | PostgreSQL EF Core mappings (`ApsCalculationRecords`, `ProgrammeRequirements`) | PostgreSQL 15 | **DATABASE VERIFIED** |
| `CareerGuidanceScreen.kt` | Native Android Compose screen in Lamp of Wisdom Learner app | Native Android App | **SOURCE VERIFIED** |
