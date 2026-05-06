# Task - TASK_001

## Requirement Reference
- **User Story**: US_001 — React Frontend Project Scaffolding
- **Story Location**: `.propel/context/tasks/EP-TECH/us_001/us_001.md`
- **Acceptance Criteria**:
  - AC-1: `npm install && npm run dev` starts the app on port 3000 with health-check page and no console errors.
  - AC-2: Folder structure contains `src/components/`, `src/pages/`, `src/hooks/`, `src/services/`, `src/store/`, `src/utils/` with barrel files.
  - AC-3: Tailwind CSS utility classes render correctly in dev and production builds.
  - AC-4: `npm run build` output is <500KB gzipped with correct relative asset paths.
  - AC-5: `.env.development` / `.env.production` correctly inject `VITE_API_BASE_URL` at build time.
- **Edge Cases**:
  - Missing `node_modules`: `npm install` re-creates; document in README.
  - Secrets protection: `.env.*` in `.gitignore`; only `.env.example` committed.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | No |
| **Figma URL** | N/A |
| **Wireframe Status** | N/A |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Build | Vite | 5.0+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| Frontend Runtime | Node.js | 18+ LTS |
| Backend | N/A | N/A |
| Database | N/A | N/A |
| AI/ML | N/A | N/A |
| Vector Store | N/A | N/A |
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
Bootstrap the React 18 + Vite 5 + Tailwind CSS 3 frontend project with a reproducible folder structure, environment variable support, and a health-check landing page. Establishes the shared development baseline that all feature stories build upon. Includes TypeScript template, path aliases, ESLint/Prettier config, and a barrel-file pattern for all top-level source directories.

## Dependent Tasks
- None — this is the foundational frontend task.

## Impacted Components
- `app/` — new top-level frontend project directory
- `app/src/` — all source directories and barrel files
- `app/vite.config.ts` — build configuration
- `app/tailwind.config.js` — styling configuration
- `app/.env.example` — environment variable documentation

## Implementation Plan
1. Initialize Vite + React 18 TypeScript project: `npm create vite@latest app -- --template react-ts`
2. Install and configure Tailwind CSS 3: `npm install -D tailwindcss postcss autoprefixer && npx tailwindcss init -p`; add `content` globs in `tailwind.config.js`; inject `@tailwind` directives into `src/index.css`.
3. Create the six source directories with barrel `index.ts` files: `components/`, `pages/`, `hooks/`, `services/`, `store/`, `utils/`.
4. Configure Vite path alias `@/` → `src/` in `vite.config.ts` and mirror in `tsconfig.json` `paths`.
5. Create `.env.example` with `VITE_API_BASE_URL=http://localhost:5000` and add `.env.*` (except `.env.example`) to `.gitignore`.
6. Create `src/pages/HealthCheck.tsx` — returns a simple "Service is running" page rendered at `/`.
7. Add ESLint (typescript-eslint) + Prettier config; add `lint` and `format` scripts to `package.json`.
8. Validate build: `npm run build` and verify gzipped output < 500KB.

## Current Project State
```
/ (workspace root)
├── .propel/
├── tests/
├── package.json          ← Playwright config only
├── playwright.config.ts
└── README.md
```
*(No `app/` directory exists yet — to be created by this task.)*

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/package.json` | npm project manifest with React 18, Vite 5, Tailwind CSS 3 dependencies |
| CREATE | `app/vite.config.ts` | Vite config with React plugin, `@/` path alias, port 3000 |
| CREATE | `app/tsconfig.json` | TypeScript config with React JSX, path aliases mirroring Vite |
| CREATE | `app/tsconfig.node.json` | Node.js TypeScript config for Vite tooling |
| CREATE | `app/tailwind.config.js` | Tailwind CSS content globs for `src/**` |
| CREATE | `app/postcss.config.js` | PostCSS with Tailwind + Autoprefixer |
| CREATE | `app/index.html` | Vite HTML entry point importing `src/main.tsx` |
| CREATE | `app/src/main.tsx` | React 18 `createRoot` entry; renders `<App />` |
| CREATE | `app/src/App.tsx` | Root app component; routes `/` to `HealthCheck` page |
| CREATE | `app/src/index.css` | Tailwind base/component/utilities directives |
| CREATE | `app/src/components/index.ts` | Empty barrel re-export file |
| CREATE | `app/src/pages/index.ts` | Barrel re-export; exports `HealthCheck` |
| CREATE | `app/src/pages/HealthCheck.tsx` | Health-check landing page component |
| CREATE | `app/src/hooks/index.ts` | Empty barrel re-export |
| CREATE | `app/src/services/index.ts` | Empty barrel re-export |
| CREATE | `app/src/store/index.ts` | Empty barrel re-export |
| CREATE | `app/src/utils/index.ts` | Empty barrel re-export |
| CREATE | `app/.env.example` | Documents `VITE_API_BASE_URL` variable |
| CREATE | `app/.env.development` | Local dev API URL (`http://localhost:5000`) |
| CREATE | `app/.gitignore` | Excludes `.env.*` (except `.env.example`), `node_modules`, `dist` |
| CREATE | `app/.eslintrc.cjs` | ESLint config with typescript-eslint rules |
| CREATE | `app/.prettierrc` | Prettier formatting config |

## External References
- [React 18.2 Documentation](https://react.dev/)
- [Vite 5.0 Guide](https://vitejs.dev/guide/)
- [Vite Environment Variables](https://vitejs.dev/guide/env-and-mode)
- [Tailwind CSS v3 Installation with Vite](https://tailwindcss.com/docs/guides/vite)
- [typescript-eslint Getting Started](https://typescript-eslint.io/getting-started)
- [React TypeScript Cheatsheet](https://react-typescript-cheatsheet.netlify.app/)

## Build Commands
```bash
# Install dependencies
npm install

# Start development server (port 3000)
npm run dev

# Production build
npm run build

# Preview production build
npm run preview

# Lint
npm run lint

# Format
npm run format
```

## Implementation Validation Strategy
- [ ] `npm install` completes without peer-dependency errors
- [ ] `npm run dev` starts on port 3000; `http://localhost:3000` returns 200 with "Service is running"
- [ ] No console errors in browser DevTools on first load
- [ ] Tailwind utility class applied to an element renders correctly in dev mode
- [ ] `npm run build` completes; `dist/` output verified < 500KB gzipped (run `du -sh dist/assets/*.js`)
- [ ] `VITE_API_BASE_URL` is accessible as `import.meta.env.VITE_API_BASE_URL` in a component
- [ ] All six barrel files exist and export from their directories
- [ ] `.env.*` files (except `.env.example`) are absent from `git status`

## Implementation Checklist
- [x] Run `npm create vite@latest app -- --template react-ts` to initialize project
- [x] Install Tailwind CSS: `npm install -D tailwindcss postcss autoprefixer && npx tailwindcss init -p`
- [x] Configure `tailwind.config.js` content array: `["./index.html", "./src/**/*.{ts,tsx}"]`
- [x] Add `@tailwind base/components/utilities` directives to `src/index.css`
- [x] Create `src/{components,pages,hooks,services,store,utils}/index.ts` barrel files
- [x] Add `@/` path alias to `vite.config.ts` and `tsconfig.json`
- [x] Create `HealthCheck.tsx` page; wire into `App.tsx`
- [x] Create `.env.example` and `.env.development`; add `.env.*` to `.gitignore`
- [x] Add ESLint + Prettier and verify `npm run lint` passes
- [x] Run `npm run build`; verify bundle < 500KB gzipped
