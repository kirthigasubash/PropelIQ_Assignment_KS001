# Task - TASK_001

## Requirement Reference
- **User Story**: US_019 — Launch AI Conversational Intake
- **Story Location**: `.propel/context/tasks/EP-002/us_019/us_019.md`
- **Acceptance Criteria**:
  - AC-1: Intake page shows "Chat with AI" and "Fill out form manually" options with descriptions.
  - AC-2: Selecting "Chat with AI" opens chat interface with opening message within 3 seconds.
  - AC-3: Selecting "Manual form" opens structured form within 1 second.
  - AC-4: "Switch to manual form" mid-conversation pre-populates collected data into form.
  - AC-5: Page refresh with incomplete session → "Continue where you left off" with state restored.
- **Edge Cases**:
  - Azure OpenAI unavailable: AI option disabled with "Chat temporarily unavailable" message; form remains accessible.
  - Slow connection: manual form renders within 2s via lazy loading.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-intake-choice.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| State Management | React Context / Zustand | Latest |
| AI/ML | N/A (status check only) | N/A |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | AIR-001 (surface via feature flag) |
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
Build the `IntakeLaunchPage` React component that presents two intake paths (AI chat vs. manual form). Uses a feature-flag API call to check if Azure OpenAI is available; disables the AI option with a "temporarily unavailable" badge if not. Persists the chosen session path and partial state to `sessionStorage` for "Continue" restoration on refresh. Implements lazy loading for the manual form component.

## Dependent Tasks
- `EP-TECH/us_001/task_001_fe_frontend_scaffold.md` — React project must exist.

## Impacted Components
- `app/src/pages/IntakeLaunchPage.tsx`
- `app/src/components/IntakeChoiceCard/IntakeChoiceCard.tsx`
- `app/src/hooks/useAiServiceStatus.ts`
- `app/src/services/intakeSessionService.ts`

## Implementation Plan
1. Create `useAiServiceStatus.ts` hook: calls `GET /api/intake/ai-status`; returns `{available: boolean}`; timeout = 3s; on error defaults to `available = false`.
2. Create `IntakeChoiceCard.tsx`: card component with icon, title, description, CTA button; accepts `disabled` prop that renders greyed-out card + badge "Chat temporarily unavailable".
3. Create `IntakeLaunchPage.tsx`: renders two `IntakeChoiceCard` (AI + Manual); AI card disabled if `!aiAvailable`; on "Chat with AI" click → navigate to `/intake/chat` + store `intake_mode=ai` in `sessionStorage`; on "Manual form" click → lazy-load and navigate to `/intake/form`.
4. Implement "Continue where you left off" banner: check `sessionStorage` for `intake_session` key; if found and `status !== confirmed`, render a dismissible banner with "Continue" button.
5. Register lazy-loaded `ManualIntakeForm` and `IntakeChatPage` with `React.lazy + Suspense`.

## Current Project State
```
app/src/pages/
├── HealthCheck.tsx
├── BookingPage.tsx
└── BookingConfirmationPage.tsx
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/pages/IntakeLaunchPage.tsx` | Intake mode selection page |
| CREATE | `app/src/components/IntakeChoiceCard/IntakeChoiceCard.tsx` | Choice card with disabled state |
| CREATE | `app/src/hooks/useAiServiceStatus.ts` | AI service availability check hook |
| CREATE | `app/src/services/intakeSessionService.ts` | Session state persist/restore to sessionStorage |
| MODIFY | `app/src/App.tsx` | Add `/intake` route with lazy-loaded children |

## External References
- [React.lazy and Suspense](https://react.dev/reference/react/lazy)
- [sessionStorage API](https://developer.mozilla.org/en-US/docs/Web/API/Window/sessionStorage)
- [TanStack Query useQuery for status check](https://tanstack.com/query/v5/docs/react/guides/queries)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- [ ] Page loads with both intake options visible
- [ ] AI option disabled (with correct badge) when status endpoint returns `available: false`
- [ ] Click "Chat with AI" → navigates to `/intake/chat` with lazy-loaded component
- [ ] Click "Manual form" → manual form renders within 1 second
- [ ] Partially filled session stored in `sessionStorage`; page refresh shows "Continue" banner
- [ ] "Continue" restores previous state correctly

## Implementation Checklist
- [ ] Create `useAiServiceStatus` hook with 3s timeout fallback
- [ ] Create `IntakeChoiceCard` with disabled state + badge
- [ ] Create `IntakeLaunchPage` orchestrating both cards
- [ ] Persist intake mode + session state to `sessionStorage`
- [ ] Implement "Continue" banner detecting incomplete session
- [ ] Register lazy-loaded routes for `/intake/chat` and `/intake/form`
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete (update when wireframe provided)
