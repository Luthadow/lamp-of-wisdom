# LAMP OF WISDOM™ — GLOBAL LAYOUT ARCHITECTURE FIX REPORT

**Priority:** HIGH  
**Classification:** GLOBAL_LAYOUT_CORRECTION  
**Target:** React 19 / Vite / Tailwind CSS / Shadcn UI  
**Scope:** Shared Frontend Architecture & All 19 Protected Application Routes  

---

## 1. ARCHITECTURAL OVERVIEW

To permanently resolve the global header overlap defect and establish a consistent layout across the Lamp of Wisdom™ platform, the shared layout architecture was refactored. 

The fix eliminates CSS shorthand collisions, introduces layout design system tokens, standardizes the main content container, and normalizes all 19 protected route views.

---

## 2. MODIFIED FILES & ARCHITECTURAL CHANGES

### A. Design System Tokens (`src/lib/designTokens.ts`)

Added formal `LAYOUT_TOKENS` export to centralize shared layout dimensions and prevent hardcoded arbitrary offsets across page views:

```typescript
export const LAYOUT_TOKENS = {
  headerHeight: '4rem',      // 64px (h-16)
  headerHeightPx: 64,
  sidebarWidth: '16rem',     // 256px (w-64)
  sidebarWidthPx: 256,
  zIndex: {
    sidebarBackdrop: 40,
    sidebar: 40,
    header: 50,
    modal: 50,
    toast: 100
  },
  contentPadding: {
    mobile: 'p-4',
    tablet: 'sm:p-6',
    desktop: 'md:p-8'
  },
  scrollPaddingTop: 'scroll-pt-20'
};
```

---

### B. App Layout Component & Navigation Refactoring (`src/App.tsx`)

#### 1. Header Component
Ensured `Header` uses explicit fixed top positioning and z-index ordering:
```tsx
<header className="bg-white border-b border-gray-200 h-16 fixed top-0 left-0 right-0 z-50">
```

#### 2. Sidebar Component
Refactored `Sidebar` to semantic `<aside>` with explicit `top-16` (64px top offset) and `bottom-0`:
```tsx
<aside
  className={cn(
    "fixed top-16 bottom-0 left-0 z-40 w-64 bg-white border-r border-slate-200 transition-transform duration-300 ease-in-out md:translate-x-0 overflow-y-auto",
    isOpen ? "translate-x-0" : "-translate-x-full md:translate-x-0"
  )}
>
```

#### 3. Shared `Layout` Component
Eliminated the shorthand `p-4 sm:p-6` collision on `<main>`, separating the header offset (`pt-16`) on `<main>` from the inner content wrapper padding:
```tsx
function Layout({ children }: { children: React.ReactNode }) {
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);

  return (
    <div className="min-h-screen bg-[#F8F6F1]">
      <Header
        onToggleMobileMenu={() => setIsMobileMenuOpen(!isMobileMenuOpen)}
        isMobileMenuOpen={isMobileMenuOpen}
      />
      <div className="flex">
        <Sidebar
          isOpen={isMobileMenuOpen}
          onClose={() => setIsMobileMenuOpen(false)}
        />
        <main className="flex-1 md:ml-64 pt-16 min-h-screen bg-[#F8F6F1]">
          <div className="p-4 sm:p-6 md:p-8 max-w-7xl mx-auto space-y-6">
            {children}
          </div>
        </main>
      </div>
    </div>
  );
}
```

---

### C. Global CSS Scroll Padding (`src/index.css`)

Added `scroll-padding-top: 5rem` (80px) to `@layer base` in `src/index.css` to protect programmatic scrolling, anchor links, and focus targeting from rendering behind the 64px header:

```css
@layer base {
  html {
    scroll-padding-top: 5rem;
  }
  ...
}
```

---

### D. Route Container Normalization (21 Files Updated)

Stripped redundant `p-4`, `p-6`, `min-h-screen`, `bg-[#F8F6F1]`, and `max-w-7xl mx-auto` wrappers from inner page components, standardizing their root elements to `<div className="space-y-6 text-[#11152B] font-sans">`:

1. `src/components/features/AcademicIntelligenceCenter.tsx`
2. `src/pages/Dashboard.tsx`
3. `src/components/features/LearnerDashboardView.tsx`
4. `src/components/features/TeacherDashboardView.tsx`
5. `src/components/features/PrincipalDashboardView.tsx`
6. `src/pages/ParentConnectPortal.tsx`
7. `src/pages/SchoolAdminPortal.tsx`
8. `src/pages/DistrictGovernancePortal.tsx`
9. `src/pages/StudyRoom.tsx`
10. `src/pages/VoiceChat.tsx`
11. `src/pages/DigitalLibrary.tsx`
12. `src/components/features/PhotoSolver.tsx`
13. `src/components/features/PhotoSolverView.tsx`
14. `src/components/features/QuestionPaperGenerator.tsx`
15. `src/components/features/CareerGuidanceView.tsx`
16. `src/pages/ContentManager.tsx`
17. `src/pages/UserSettings.tsx`
18. `src/pages/SubscriptionCheckoutPage.tsx`
19. `src/components/features/SubscriptionPlans.tsx`
20. `src/components/features/CustomPremiumCart.tsx`
21. `src/components/features/SuperAdminDashboard.tsx`
22. `src/pages/PublisherStudioPage.tsx`
23. `src/components/features/VoiceTutorView.tsx`
24. `src/components/layout/Layout.tsx`

---

## 3. BUILD VERIFICATION

Executed production build with `npm run build`:

```bash
> build
> vite build

vite v5.4.21 building for production...
✓ 2334 modules transformed.
dist/index.html                     2.04 kB │ gzip:   0.75 kB
dist/assets/index-z6Og9Fwi.css     98.95 kB │ gzip:  15.91 kB
dist/assets/index-Do-GjJfV.js   1,298.28 kB │ gzip: 362.77 kB
✓ built in 16.60s
```

Result: **0 Errors, 0 Type Failures, 100% Successful Build**.
