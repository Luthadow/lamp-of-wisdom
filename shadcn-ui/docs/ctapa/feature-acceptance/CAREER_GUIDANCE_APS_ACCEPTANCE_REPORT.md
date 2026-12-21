# CTAPA Acceptance Audit Report: Career Guidance & APS Calculator (`/career-guidance`)

**Feature Name:** Career Guidance & APS Calculator  
**Route:** `/career-guidance`  
**Audit Date:** Phase II-E Acceptance Commission  
**Auditor:** Chief Technology Auditor & Production Assurance Architect (CTAPA)  
**Status:** PASS  

---

## 1. Executive Summary

The **Career Guidance & APS Calculator** engine (`studentCareerGuidanceEngine.ts`) has been audited for compliance with South African National Senior Certificate (NSC), Independent Examinations Board (IEB), and legacy Senior Certificate Higher Grade (HG) / Standard Grade (SG) conversion rules.

---

## 2. APS Conversion & Grading Rules Audit

### NSC / IEB Achievement Levels (1–7)
- **Level 7 (80–100%):** 7 Points
- **Level 6 (70–79%):** 6 Points
- **Level 5 (60–69%):** 5 Points
- **Level 4 (50–59%):** 4 Points
- **Level 3 (40–49%):** 3 Points
- **Level 2 (30–39%):** 2 Points
- **Level 1 (0–29%):** 1 Point

### Legacy Senior Certificate Conversion Rules (HG vs. SG)
- **Higher Grade (HG):** Standard 7-point scale (A=7, B=6, C=5, D=4, E=3, F=2).
- **Standard Grade (SG):** Adjusted 5-point scale:
  - 80–100% (A) = 5 Points
  - 70–79% (B) = 4 Points
  - 60–69% (C) = 3 Points
  - 50–59% (D) = 2 Points
  - 40–49% (E) = 1 Point
  - <40% = 0 Points

### Life Orientation Rule
- Capped at **1 Point** (or 0 points if <80%) and excluded from the top-6 best subject APS sum in accordance with South African university admission criteria (e.g., Wits, UCT, UP, SU).

---

## 3. University Admission Matcher Audit

- **Wits BSc Engineering:** Requires Pure Mathematics Level 6+ (70%+) and Physical Sciences Level 6+. Rejects Mathematical Literacy.
- **UCT MBChB Medicine:** Requires Pure Mathematics Level 6+, Physical Sciences Level 6+, and Life Sciences Level 6+.
- **UP BCom Accounting:** Requires Pure Mathematics Level 5+ and English Level 5+.
- **SU BSc Computer Science:** Requires Pure Mathematics Level 6+.

---

## 4. Auditor Recommendation

The APS calculation engine accurately handles HG/SG distinctions, DoE official languages, and institutional prerequisite checks. Approved for production use.
