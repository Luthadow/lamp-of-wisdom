# LAMP OF WISDOM™ — GLOBAL HEADER OVERLAP ROOT CAUSE REPORT

**Priority:** HIGH  
**Classification:** GLOBAL_LAYOUT_CORRECTION  
**Target:** React 19 / Vite / Tailwind CSS / Shadcn UI  
**Platform:** Lamp of Wisdom™ Frontend Architecture  

---

## 1. EXECUTIVE SUMMARY

An architectural defect in the shared application layout caused the fixed global header (`h-16` / 64px) to overlap page content across the Lamp of Wisdom™ platform, specifically identified on `/academic-intelligence` and affecting all protected routes. The defect caused the top 40px to 48px of page headings, logos, breadcrumbs, action tabs, and top-level content to be hidden underneath the global navigation header.

A full source code inspection revealed that the issue originated from **Tailwind CSS utility shorthand class collision**, **redundant page-level container padding and viewport height definitions**, and **improper sidebar positioning parameters**.

---

## 2. DETAILED ROOT CAUSE ANALYSIS

### Root Cause 1: Tailwind CSS Shorthand Padding Class Collision (`pt-16` vs `p-4` / `sm:p-6`)

In `src/App.tsx`, the `Layout` component wrapped page content inside `<main>`:

```tsx
// PREVIOUS DEFECTIVE CODE IN App.tsx
<main className="flex-1 md:ml-64 pt-16 p-4 sm:p-6 min-h-screen">
  {children}
</main>
```

#### Technical Mechanism:
1. The global `<Header>` component is rendered with `fixed top-0 left-0 right-0 h-16 z-50` (64px height).
2. The developer intended `pt-16` on `<main>` to provide 64px of top padding to offset the fixed header height.
3. However, `p-4` (`padding: 1rem;` / 16px) and `sm:p-6` (`padding: 1.5rem;` / 24px) were included in the same `className` string.
4. In CSS specification and Tailwind's compiled stylesheet rule order, the 4-side shorthand `padding` property overrides single-side `padding-top` rules defined earlier in the CSS cascade.
5. Consequently, `<main>` was computed with `padding-top: 1rem` (16px on mobile) or `padding-top: 1.5rem` (24px on desktop), completely ignoring `pt-16` (64px).
6. Because the fixed header extends from `y = 0px` to `y = 64px`, and content inside `<main>` started at `y = 16px` (mobile) or `y = 24px` (desktop), the upper **48px (mobile)** and **40px (desktop)** of page content rendered directly behind the fixed header.

---

### Root Cause 2: Redundant Inner Page Container Styling & Viewport Height Inflation

Most feature components (`AcademicIntelligenceCenter`, `Dashboard`, `DigitalLibrary`, `StudyRoom`, `VoiceChat`, `ParentConnectPortal`, `DistrictGovernancePortal`, `SchoolAdminPortal`, `UserSettings`, `SuperAdminDashboard`, `CareerGuidanceView`, `PublisherStudioPage`, `PhotoSolverView`, `VoiceTutorView`) applied their own outer container styling:

```tsx
// PREVIOUS DEFECTIVE PAGE CONTAINER
<div className="max-w-7xl mx-auto p-4 sm:p-6 space-y-6 bg-[#F8F6F1] text-[#11152B] min-h-screen">
```

#### Technical Mechanism:
- Combining `min-h-screen` (100vh) inside `<main>` (which was already styled with `min-h-screen`) created nested 100vh containers offset by header height. This caused double scrollbar behavior, inflated document scroll height, and blank bottom padding on long pages.
- Applying `p-4 sm:p-6` inside the page component created double padding when rendered inside a layout that already applied outer padding.
- Different page components defined varying container max-widths (`max-w-4xl`, `max-w-5xl`, `max-w-6xl`, `max-w-7xl`), causing horizontal alignment shifts when navigating between routes.

---

### Root Cause 3: Sidebar Positioning Offset (`inset-y-0 pt-16`)

In `src/App.tsx`, the `Sidebar` container was styled as:

```tsx
// PREVIOUS SIDEBAR CONTAINER
<div className="fixed inset-y-0 left-0 z-40 w-64 bg-white border-r border-slate-200 pt-16 ...">
```

#### Technical Mechanism:
- `inset-y-0` set `top: 0` and `bottom: 0`, forcing the sidebar DOM element to begin at `y = 0`.
- Relying on `pt-16` inside the sidebar to push navigation items down 64px created unnecessary overlap of the sidebar container background behind the global header.
- Refactoring to `fixed top-16 bottom-0 left-0` explicitly anchors the top edge of the sidebar at `y = 64px` (immediately below the header), establishing a clean stacking hierarchy.

---

## 3. IMPACT ANALYSIS

| Route / Component | Impact Before Fix | Status After Fix |
| :--- | :--- | :--- |
| `/academic-intelligence` | Header covered "Global Academic Intelligence..." title, logo, & badges | 100% Fully Visible |
| `/dashboard` | Welcome banner & brand header clipped by 40px | 100% Fully Visible |
| `/learner/dashboard` | Learner Identity Card top avatar border covered by header | 100% Fully Visible |
| `/teacher/dashboard` | Teacher Studio Identity Banner clipped | 100% Fully Visible |
| `/principal/dashboard` | School Command Centre title covered | 100% Fully Visible |
| `/parent-connect` | Guardian portal header clipped | 100% Fully Visible |
| `/school-admin` | Admin portal title covered | 100% Fully Visible |
| `/governance` | District Governance header covered | 100% Fully Visible |
| `/study-room` | Top Bar back button & Socratic AI title clipped | 100% Fully Visible |
| `/voice-chat` | Voice AI Tutor brand header clipped | 100% Fully Visible |
| `/library` | Digital Library header & encrypted stream badge clipped | 100% Fully Visible |
| `/photo-solver` | Visual AI title gradient clipped | 100% Fully Visible |
| `/question-generator` | Exam Intelligence title clipped | 100% Fully Visible |
| `/career-guidance` | APS Calculator header clipped | 100% Fully Visible |
| `/content-manager` | Content Manager title clipped | 100% Fully Visible |
| `/settings` | Profile & Security settings header clipped | 100% Fully Visible |
| `/subscriptions` | Commercial Subscription Catalogue tabs clipped | 100% Fully Visible |
| `/admin` | Super Admin Command Centre header clipped | 100% Fully Visible |

---

## 4. CONCLUSION

The global header overlap issue was caused by CSS shorthand class collision (`pt-16` overridden by `p-4`/`p-6`) on the `<main>` container in `src/App.tsx`, exacerbated by redundant page-level container classes. 

The fix restructures the shared layout architecture, establishes formal design system tokens for header height and offsets, normalizes all route root elements, and enforces clean scrolling behavior.
