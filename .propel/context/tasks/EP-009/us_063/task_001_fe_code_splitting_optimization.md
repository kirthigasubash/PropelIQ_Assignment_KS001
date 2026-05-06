# Task - TASK_001

## Requirement Reference
- **User Story**: US_063 — Frontend Code Splitting & Performance Optimisation
- **Story Location**: `.propel/context/tasks/EP-009/us_063/us_063.md`
- **Acceptance Criteria**:
  - AC-1: Initial JS bundle <150KB gzipped; LCP ≤2.5s on 4G simulated.
  - AC-2: Lazy-loaded route chunks: `booking`, `intake`, `documents`, `staff-dashboard`; each chunk <200KB gzipped.
  - AC-3: Vercel static assets: `Cache-Control: public, max-age=31536000, immutable`.
  - AC-4: Lighthouse CI: Performance ≥90; Accessibility ≥95.
  - AC-5: Chunk load failure → user sees "Failed to load – please refresh" + retry button; no white screen.
- **Edge Cases**:
  - Route chunks that fail to load mid-session must be recoverable without full page reload.
  - Bundle analysis report must be committed or generated on CI for visibility.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes (error boundary UX) |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | Retry button accessible; visible error message |
| **Design Tokens** | `color-semantic-error`, `spacing-4`, `text-body` |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React 18.2+ | 18.2+ |
| Build Tool | Vite | 5.0+ |
| Styling | Tailwind CSS | 3.4+ |
| Bundle Analysis | vite-plugin-visualizer | latest |
| Lighthouse CI | `@lhci/cli` | latest |
| Deployment | Vercel | N/A |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | N/A |
| **AI Pattern** | N/A |
| **Prompt Template Path** | N/A |
| **Guardrails Config** | N/A |
| **Model Provider** | N/A |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Configure Vite `manualChunks` to split the application into a lean initial bundle (<150KB gzipped) and four lazy-loaded route chunks. Add a `ChunkErrorBoundary` component to handle dynamic-import failures gracefully. Set Vercel cache headers for immutable assets. Integrate Lighthouse CI into GitHub Actions.

## Dependent Tasks
- `EP-TECH/us_001/task_001_fe_frontend_scaffold.md` — existing `vite.config.ts` to extend.
- `EP-TECH/us_003/task_001_infra_cicd_pipeline.md` — existing CI workflow to extend with Lighthouse step.

## Impacted Components
- `client/vite.config.ts` — MODIFY (add `manualChunks`, `vite-plugin-visualizer`)
- `client/vercel.json` — CREATE (cache headers for `/assets/`)
- `client/src/components/ChunkErrorBoundary.tsx` — CREATE
- `client/src/App.tsx` — MODIFY (replace eager imports with `React.lazy` + `Suspense`)
- `.github/workflows/lighthouse.yml` — CREATE
- `lighthouserc.json` — CREATE

## Implementation Plan
1. **`vite.config.ts` — `manualChunks`**:
   ```ts
   build: {
     rollupOptions: {
       output: {
         manualChunks: {
           'booking':         ['./src/pages/BookingPage', './src/pages/CancellationPage'],
           'intake':          ['./src/pages/IntakeLaunchPage', './src/pages/IntakeChatPage', './src/pages/IntakeReviewPage'],
           'documents':       ['./src/pages/DocumentUploadPage', './src/pages/PatientView360Page'],
           'staff-dashboard': ['./src/pages/CodeVerificationDashboard', './src/pages/InsuranceReviewQueue', './src/pages/QueueView'],
           'vendor-react':    ['react', 'react-dom', 'react-router-dom'],
           'vendor-query':    ['@tanstack/react-query'],
         }
       }
     }
   }
   ```
   Add `vite-plugin-visualizer({ open: false, filename: 'dist/stats.html' })` to `plugins`.
2. **`client/src/components/ChunkErrorBoundary.tsx`**:
   - Class component implementing `componentDidCatch`; state `{ hasError: boolean }`.
   - On error: render `<div role="alert">Failed to load – please refresh <button onClick={() => window.location.reload()}>Retry</button></div>`.
   - `Retry` button: attempt `import()` of failed chunk once; if success, `setState({ hasError: false })`.
3. **`client/src/App.tsx`**:
   - Replace all route component imports with `React.lazy(() => import('./pages/...'))`.
   - Wrap routes in `<Suspense fallback={<PageSpinner />}><ChunkErrorBoundary>`.
4. **`client/vercel.json`**:
   ```json
   {
     "headers": [
       {
         "source": "/assets/(.*)",
         "headers": [
           { "key": "Cache-Control", "value": "public, max-age=31536000, immutable" }
         ]
       }
     ]
   }
   ```
5. **`lighthouserc.json`**:
   ```json
   {
     "ci": {
       "collect": { "url": ["https://staging.propeliq.app/"], "numberOfRuns": 3 },
       "assert": {
         "assertions": {
           "categories:performance": ["error", { "minScore": 0.9 }],
           "categories:accessibility": ["error", { "minScore": 0.95 }]
         }
       }
     }
   }
   ```
6. **`.github/workflows/lighthouse.yml`**: runs on `push` to `main`; deploy preview → `lhci autorun`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `client/vite.config.ts` | Add `manualChunks` + `vite-plugin-visualizer` |
| CREATE | `client/vercel.json` | Immutable cache headers for `/assets/` |
| CREATE | `client/src/components/ChunkErrorBoundary.tsx` | Graceful chunk-load failure UI |
| MODIFY | `client/src/App.tsx` | Convert to `React.lazy` + `Suspense` per route |
| CREATE | `lighthouserc.json` | Lighthouse CI thresholds |
| CREATE | `.github/workflows/lighthouse.yml` | Lighthouse CI workflow |

## Build Commands
```bash
# Build and inspect bundle
cd client
npm run build
npx vite-bundle-visualizer  # or see dist/stats.html

# Run Lighthouse CI locally
npx lhci autorun
```

## Implementation Validation Strategy
- Run `npm run build` → inspect `dist/stats.html`; verify `index.html` entry chunk <150KB gzipped.
- Navigate to `/booking` in browser → Network tab shows `booking.js` loaded lazily.
- Block chunk fetch in DevTools → `ChunkErrorBoundary` renders retry message; no white screen.
- Lighthouse `lhci autorun` locally → Performance ≥90, Accessibility ≥95.

## Implementation Checklist
- [ ] Add `manualChunks` to `vite.config.ts` splitting 4 route groups + vendor chunks
- [ ] Add `vite-plugin-visualizer` and verify `dist/stats.html` generated on build
- [ ] Create `ChunkErrorBoundary` with retry button; accessible `role="alert"`
- [ ] Convert all route imports in `App.tsx` to `React.lazy` + `Suspense`
- [ ] Add `vercel.json` with immutable `Cache-Control` header for `/assets/`
- [ ] Create `lighthouserc.json` with Performance ≥90 and Accessibility ≥95 thresholds
- [ ] Create `.github/workflows/lighthouse.yml` CI workflow
- [ ] Verify initial bundle <150KB gzipped; each lazy chunk <200KB gzipped
