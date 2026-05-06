# Task - TASK_001

## Requirement Reference
- **User Story**: US_024 — Insurance Carrier Autocomplete Lookup
- **Story Location**: `.propel/context/tasks/EP-003/us_024/us_024.md`
- **Acceptance Criteria**:
  - AC-1: ≥2 chars → dropdown with up to 10 matching carriers in <500ms.
  - AC-2: Selecting a carrier populates canonical name; focus shifts to ID field.
  - AC-3: No results → "Carrier not found – flagged for staff review" message with proceed allowed.
  - AC-5: On mobile, dropdown renders above keyboard; supports touch-scroll.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-insurance-lookup.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| State/Query | TanStack Query | v5 |
| Styling | Tailwind CSS | 3.4+ |
| Forms | React Hook Form | v7 |
| Build | Vite | 5.0+ |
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
Build `InsuranceAutocomplete.tsx` — a controlled input that fires a debounced query after 2 characters, displays up to 10 carrier results in a dropdown, and handles the "not found" state with a staff-review notice. On mobile, apply `bottom-full` positioning so the list renders above the keyboard. Integrates with React Hook Form Controller on the booking/insurance form.

## Dependent Tasks
- `EP-003/us_024/task_002_be_insurance_lookup_api.md` — `GET /api/insurance/search?q=` endpoint.

## Impacted Components
- `client/src/components/insurance/InsuranceAutocomplete.tsx` — new
- `client/src/hooks/useInsuranceSearch.ts` — TanStack Query hook

## Implementation Plan
1. Create `useInsuranceSearch(query: string)` hook: `useQuery({ queryKey: ['insurance', query], queryFn: () => fetch('/api/insurance/search?q=' + query), enabled: query.length >= 2, staleTime: 60_000 })`.
2. Create `InsuranceAutocomplete.tsx`:
   - Controlled `<input>` with 300ms debounce (custom `useDebounce` hook).
   - Renders `<ul>` dropdown on results; `max-h-60 overflow-y-auto` with touch-scroll.
   - Mobile: `bottom-full mb-1` positioning classes via `window.visualViewport` listener.
   - "Not found" item: renders warning text; sets `notFoundFlag = true` on parent form.
   - On selection: sets RHF field value; calls `inputRef.current?.focus()` on ID field.
3. Export `notFoundFlag` via RHF hidden field for backend relay.
4. Paste-on-blur: trigger a debounced search on `onBlur` if value unchanged from options.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/insurance/InsuranceAutocomplete.tsx` | Autocomplete component |
| CREATE | `client/src/hooks/useInsuranceSearch.ts` | TanStack Query hook |
| CREATE | `client/src/hooks/useDebounce.ts` | Reusable debounce hook (if not present) |

## External References
- [TanStack Query v5 Docs](https://tanstack.com/query/v5)

## Build Commands
```bash
npm run dev     # client hot-reload
```

## Implementation Validation Strategy
- Typing 2+ chars fires exactly one debounced request per 300ms window
- Selecting a carrier sets canonical name; focus moves to next input
- "Not found" state sets `insuranceNotFound = true` in form state
- Mobile dropdown: verify `bottom-full` renders above OSK

## Implementation Checklist
- [ ] Create `useDebounce` hook (300ms default)
- [ ] Create `useInsuranceSearch` hook with `enabled: query.length >= 2`
- [ ] Build `InsuranceAutocomplete` with dropdown and "not found" fallback
- [ ] Add `bottom-full` positioning for mobile keyboard-above rendering
- [ ] Wire component into booking/insurance form via React Hook Form Controller
- [ ] Handle paste-on-blur validation with 0ms debounce on blur event
