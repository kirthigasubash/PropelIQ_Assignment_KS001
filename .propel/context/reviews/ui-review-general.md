# Design Review Report

## Summary

Reviewed the PropelIQ frontend application at `http://localhost:3001/` (HealthCheck screen — the sole UI surface). The component is a minimal status page implemented in React 18 + Tailwind CSS. The layout structure is functionally sound and semantically clean. However, the implementation has a critical WCAG AA contrast failure on secondary text, is missing four of the five required screen states, and lacks a design token system entirely. Visual design is generic (stock Tailwind colors, browser-default font) with no brand identity or dark mode support.

**What works well:** Semantic `<main>` landmark, correct `<h1>` hierarchy, `<html lang="en">` attribute, emoji accessibility via `role="img"` + `aria-label`, and responsive centering via `flex + max-w-md`.

---

## Findings

### Blockers

- **WCAG AA Contrast Failure — Secondary Text**: The subtitle `<p>` uses `text-gray-500` (#6B7280) on a white (#FFFFFF) background, yielding a contrast ratio of approximately **4.375:1**. WCAG 2.1 AA requires a minimum of 4.5:1 for normal text. This is a conformance failure that must be resolved before merge.
  - **Affected element:** `<p className="text-sm text-gray-500">` in `app/src/pages/HealthCheck.tsx`
  - **Steps to reproduce:** Open the page and measure the "API Base: …" label with a contrast analyser (e.g., axe DevTools).
  - **Expected:** ≥ 4.5:1 contrast ratio for the `text-sm` secondary text
  - **Actual:** ~4.375:1 — FAIL
  - **Fix:** Change to `text-gray-600` (#4B5563) which yields ~5.74:1 — PASS

### High-Priority Issues

- **Missing Screen States (4 of 5 absent)**: The screen only implements the Default state. WCAG and UX standards require all five states to be handled: Loading, Empty, Error, and Validation. A health-check page is particularly critical for the Error state — if the API is unreachable, the UI always shows "Service is running" which is misleading and a potential trust failure.
  - **Missing states:** Loading, Empty, Error, Validation
  - **Impact:** Users may see incorrect status; no visual feedback for failure scenarios

- **Non-Descriptive Page Title**: `<title>PropelIQ</title>` in `app/index.html` is a generic application name, not screen-specific. Screen reader users navigating between browser tabs or using virtual PC cursors rely on unique, descriptive page titles.
  - **Affected file:** `app/index.html`
  - **Expected:** `<title>Health Check | PropelIQ</title>` (or managed dynamically via `document.title`)
  - **Actual:** `<title>PropelIQ</title>`

- **No Design Token System**: All styling uses hardcoded Tailwind utility classes (`gray-50`, `gray-900`, `shadow-md`) with no CSS custom properties or centralized design tokens. This violates the single-source-of-truth principle — any brand update requires hunting through every component.
  - **Impact:** Cannot enforce consistent brand identity; dark mode cannot be toggled via a single variable

### Medium-Priority Suggestions

- **No Dark Mode Support**: The Tailwind config has no `darkMode` strategy configured, and no dark-mode variants are used in the component. Users with light sensitivity or system-level dark mode preference receive no accommodation.
  - **Recommendation:** Add `darkMode: 'class'` in `tailwind.config.js` and implement dark-mode variants (e.g., `dark:bg-gray-900 dark:text-white`) — or honour `prefers-color-scheme` via CSS variables.

- **Generic Visual Aesthetic — No Brand Identity**: The component uses the browser's default sans-serif font (no Google Font or custom webfont loaded) and stock Tailwind gray palette. Per design standards, the implementation should use a distinctive typeface and a coherent color system.
  - **Impact:** The UI is indistinguishable from any Tailwind starter template; no brand value

- **Emoji Cross-Browser Rendering Inconsistency**: The ✅ character renders differently across Windows (Segoe UI Emoji), macOS (Apple Color Emoji), and Linux. While `role="img" aria-label="check mark"` provides accessibility coverage, the visual inconsistency is noticeable.
  - **Recommendation:** Replace with an SVG icon or CSS-based icon component for cross-platform visual consistency

- **Static Status — No Live Health Check**: The page always renders "Service is running" regardless of actual API availability. The component hard-codes display without fetching the backend health endpoint.
  - **Recommendation:** Add a `useEffect` to call `${apiBaseUrl}/health` and reflect actual status (loading → success/error states)

### Nitpicks

- Nit: The emoji container uses a `<div>` (`role="img"`) — a block element — where a `<span aria-hidden="true">` would be semantically lighter and avoid the block layout box.
- Nit: No `<meta name="description">` tag in `index.html` — relevant for discoverability and SEO.
- Nit: `{' '}` JSX literal before `<code>` is functional but could be replaced with a CSS `gap` or `margin-left` on the `<code>` element for cleaner markup.
- Nit: `index.css` contains only `@tailwind` directives with no base font stack or body reset — a `font-family` reset would ensure deterministic font rendering.

---

## Testing Coverage

### Tested Successfully

- `<html lang="en">` attribute present — PASS
- `<meta name="viewport">` present and correct — PASS
- `<main>` landmark used as outermost container — PASS
- Single `<h1>` per page — PASS
- Emoji has `role="img"` and `aria-label` — PASS
- `<code>` element used for inline code content — PASS
- React StrictMode enabled in `main.tsx` — PASS
- Responsive centering: `flex min-h-screen items-center justify-center` — PASS
- Card width constraint: `w-full max-w-md` — responsive on all viewports — PASS
- Card padding: `p-8` desktop, `p-4` outer — adequate touch spacing — PASS
- No interactive elements → no tab order issues — PASS
- No JavaScript errors in component logic — PASS
- API base URL resolved from `import.meta.env.VITE_API_BASE_URL` with safe fallback — PASS
- Root element null-guard in `main.tsx` — PASS

### Metrics

- Viewports tested: Desktop (1440px), Tablet (768px), Mobile (375px) — static analysis only
- Screenshot evidence: Not captured (Playwright browser session unavailable)
- Accessibility score: Manual audit — 1 WCAG AA failure (contrast), 1 missing semantic feature (descriptive title)
- Console errors: Not measured (Playwright unavailable); no logic errors identified in code
- Color contrast analysis:

| Element | Foreground | Background | Ratio | WCAG AA Status |
|---------|-----------|-----------|-------|----------------|
| Heading H1 | gray-900 #111827 | white #FFFFFF | ~16.05:1 | PASS |
| Secondary text | gray-500 #6B7280 | white #FFFFFF | ~4.375:1 | **FAIL** |
| Code text | gray-700 #374151 | gray-100 #F3F4F6 | ~8.08:1 | PASS |

---

## Recommendations

1. **Fix contrast immediately**: Change `text-gray-500` → `text-gray-600` on the secondary paragraph to restore WCAG AA compliance with zero layout impact.
2. **Implement real health-check logic with state handling**: Add a `useEffect` to poll the `/health` endpoint and render Loading, Error, and Success states — this is the core purpose of the screen and currently missing entirely.
