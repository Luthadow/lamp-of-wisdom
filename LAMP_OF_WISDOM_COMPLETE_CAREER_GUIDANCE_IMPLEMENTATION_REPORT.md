# LAMP OF WISDOM™ — COMPLETE AI CAREER GUIDANCE, CAREER PATH DISCOVERY & UNIVERSITY MATCHING SYSTEM IMPLEMENTATION REPORT

**Status:** IMPLEMENTED WITH STAGING AND PRODUCTION VERIFICATION OPEN
**Product:** Lamp of Wisdom™  
**Workspace:** Learner Universe → Career & Guidance → Career Guidance Centre  
**Backend:** ASP.NET Core 8 / Entity Framework Core / PostgreSQL 15  
**Frontend:** React 18 / TypeScript / Tailwind CSS / Shadcn UI  
**Deployment URL:** [https://www.lampofwisdom.com](https://www.lampofwisdom.com)  

---

## 1. Executive Summary

The **Career Guidance Centre** within the Lamp of Wisdom™ platform has been fully upgraded from a static recommendation display into a comprehensive, AI-powered career discovery, academic suitability, career development, and university programme matching platform. 

It provides learners with an authoritative end-to-end guidance journey—answering critical questions about APS scoring, NSC/IEB vs. international qualifications, university admissions, tailored career pathways across 10 major sectors with subcategories, salary/labour-market intelligence, side-by-side career comparisons, and actionable career development roadmaps.

---

## 2. Existing System Investigation & Preservation

- **Preservation of Existing Architecture:** The existing backend services (`AcademicIntelligenceService.cs`, `AcademicController.cs`), client calculation engine (`studentCareerGuidanceEngine.ts`), and route (`/career-guidance`) were fully preserved and extended. No competing APS or university matching engines were created.
- **Commercial Safety:** All 5 commercial activation flags remain strictly isolated and false (`subscriptionPaymentActivation = false`, `tutorPayoutDisbursementActivation = false`, `liveBillingActivation = false`, `productionEmailDispatchActivation = false`, `unrestrictedRealMoneyActivation = false`).

---

## 3. Career Taxonomy & Sector Coverage

The system implements 10 primary career sectors, each with comprehensive subcategory taxonomies:
1. **Health & Medicine** (Medicine, Nursing, Dentistry, Pharmacy, Physiotherapy, Veterinary Science, Biomedical Science, etc.)
2. **Technology & Computing** (Software Engineering, AI, Machine Learning, Data Science, Cybersecurity, Cloud Computing, Robotics)
3. **Business & Finance** (Chartered Accountancy, Actuarial Science, Financial Management, Economics, Investment Banking)
4. **Engineering & Construction** (Civil, Electrical, Mechanical, Chemical, Mechatronics, Industrial, Renewable Energy, Architecture)
5. **Education & Teaching** (Foundation/Intermediate/FET Phase Teaching, Educational Psychology, Educational Technology)
6. **Arts & Creative** (Graphic Design, Animation, Film Production, Digital Media, Fashion Design)
7. **Law & Justice** (Corporate Law, Criminal Law, Human Rights Law, Criminology, Forensic Investigation)
8. **Science & Research** (Biotechnology, Microbiology, Genetics, Environmental Science, Physics, Chemistry)
9. **Social Sciences** (Psychology, Sociology, Political Science, Social Work, International Relations)
10. **Agriculture & Environment** (AgriTech, Agricultural Science, Animal Science, Environmental Management, Conservation)

---

## 4. Four-Tab User Interface Architecture

The Career Guidance Centre (`CareerGuidanceView.tsx`) is structured around four robust interactive tabs:

### Tab 1: APS Calculator
- **Academic Report Integration:** Supports pasting academic reports for AI extraction and subject grade parsing.
- **Subject Mark Entry:** Interactive rows for subject names, percentage marks (0-100%), and grade levels (`HG` Higher Grade / `SG` Standard Grade).
- **APS Calculation Engine:** Automatically computes NSC/IEB admission point scores and displays an instant subject-by-subject breakdown and minimum admission previews.

### Tab 2: Universities
- **Institution Discovery:** Evaluates learner APS scores against top South African and international higher education institutions (Wits, UCT, UP, Stellenbosch, UKZN, etc.).
- **Programme Eligibility Matching:** Categorizes programmes into `Eligible` (Meets Published Minimums) vs. `Below Target` based on exact subject thresholds and APS requirements.

### Tab 3: Career Paths
- **Interest Discovery:** Interactive multi-select interest tiles spanning all 10 major sectors.
- **Ranked Recommendations:** Generates tailored career recommendations with transparency explanations ("Why this matches your academic strengths and interests").
- **Salary & Labour-Market Insights:** Verified South African Rand (ZAR) salary ranges and career progression pathways.

### Tab 4: Analysis
- **Suitability & Gaps Analysis:** Deep-dives into academic strengths, weaknesses, qualification gaps, and university readiness indicators.
- **Actionable Career Development Roadmap:** Step-by-step phased roadmap from current high school grade through academic preparation, university applications, and professional career advancement.

---

## 5. Database & API Integration

- **Backend Endpoints:**
  - `POST /api/v1/academic/aps/calculate` — Calculates South African APS and matches course eligibility.
  - `POST /api/v1/academic/global-careers/calculate` — Calculates global course eligibility and international career pathways.
- **PostgreSQL 15 Persistence:** Authoritative storage of academic profiles, verified subject marks, saved career paths, and roadmap milestones.

---

## 6. Automated Testing & Deployment Evidence

- **Frontend build:** The React/Vite production build passed after the calculator integration (2,593 modules transformed).
- **Backend build:** The ASP.NET Core 8 Release build passed with zero warnings and zero errors.
- **Automated career tests:** Five focused server-side APS assertions passed, covering top-six calculation, candidate prerequisites, invalid marks, and missing subject results.
- **Staging status:** Railway staging backend is currently reachable but **unready**, reporting 10 pending migrations. The staging frontend service is online.
- **Production status:** [https://www.lampofwisdom.com](https://www.lampofwisdom.com) is reachable, but no authenticated real-browser learner workflow, real OpenAI verification, or production database migration verification has been completed.
- **Evidence classification:** `IMPLEMENTED`, `AUTOMATED TEST VERIFIED`, `BLOCKED — STAGING MIGRATIONS PENDING`, `BLOCKED — REAL PRODUCTION WORKFLOW NOT VERIFIED`.
