# Task - TASK_001

## Requirement Reference
- **User Story**: US_020 — Multi-turn AI Intake Conversation Flow
- **Story Location**: `.propel/context/tasks/EP-002/us_020/us_020.md`
- **Acceptance Criteria**:
  - AC-1: AI processes patient response and asks relevant follow-up question.
  - AC-2: Conversation concludes after max 7 turns once all required fields collected.
  - AC-3: Ambiguous responses trigger clarifying question.
  - AC-4: Each AI response latency <10 seconds (p95).
  - AC-5: PII stripped before model invocation; no raw conversation logged.
- **Edge Cases**:
  - Duplicate info: AI acknowledges and moves to next missing field.
  - Non-English response: AI prompts English rephrasing + switch-to-form offer.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-intake-chat.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| HTTP Client | fetch / Axios | Latest |
| AI/ML | N/A (FE consumes) | N/A |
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
Build the `IntakeChatPage` React component implementing the multi-turn conversational UI. Renders a chat thread (bubbles for patient / AI), a text input with send button, typing indicator, turn counter (e.g., "3 of 7 questions"), and a "Switch to manual form" button. Each user message is POSTed to `POST /api/intake/sessions/{id}/messages`; the AI response is streamed or polled. Stores conversation state in `sessionStorage`.

## Dependent Tasks
- `EP-002/us_019/task_001_fe_intake_launch_ui.md` — Intake launch page must provide `sessionId`.

## Impacted Components
- `app/src/pages/IntakeChatPage.tsx`
- `app/src/components/ChatBubble/ChatBubble.tsx`
- `app/src/components/ChatInput/ChatInput.tsx`
- `app/src/hooks/useIntakeSession.ts`
- `app/src/services/intakeService.ts`

## Implementation Plan
1. Extend `intakeService.ts`: `sendMessage(sessionId, text): Promise<ConversationTurnResponse>` → `POST /api/intake/sessions/{id}/messages`.
2. Create `ChatBubble.tsx`: renders patient (right-aligned, primary color) or AI (left-aligned, neutral) message bubble; supports typing indicator (3-dot animation).
3. Create `ChatInput.tsx`: controlled textarea with send button; disabled while AI is responding; `Enter` key without Shift submits; character limit 500.
4. Create `useIntakeSession.ts` hook: manages `messages[]`, `turnCount`, `isLoading`, `extractedData`; persists state to `sessionStorage`; calls `sendMessage`; stops accepting new messages when `turnCount >= 7` or `isComplete = true`.
5. Create `IntakeChatPage.tsx`: renders scrollable message list + `ChatInput`; auto-scrolls to latest message; shows turn counter badge; "Switch to manual form" button passes `extractedData` via navigation state; renders confidence fallback modal when `confidenceScore < 0.7`.

## Current Project State
```
app/src/pages/
├── IntakeLaunchPage.tsx
└── (IntakeChatPage route registered, lazy-loaded)
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/pages/IntakeChatPage.tsx` | Multi-turn chat interface page |
| CREATE | `app/src/components/ChatBubble/ChatBubble.tsx` | Patient/AI message bubble component |
| CREATE | `app/src/components/ChatInput/ChatInput.tsx` | Controlled textarea + send button |
| CREATE | `app/src/hooks/useIntakeSession.ts` | Conversation state management hook |
| MODIFY | `app/src/services/intakeService.ts` | Add sendMessage() function |
| CREATE | `app/src/types/intake.ts` | ConversationTurnResponse type definition |

## External References
- [React Auto-scroll to Bottom (useRef)](https://react.dev/reference/react/useRef)
- [WCAG Live Regions for Chat Updates](https://www.w3.org/WAI/ARIA/apg/patterns/alert/)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- [ ] First patient message sent → AI typing indicator shown → AI response received within 10 seconds
- [ ] Turn counter increments with each exchange; stops at 7
- [ ] "Switch to manual form" passes `extractedData` to manual form with pre-filled fields
- [ ] Conversation state restored on page refresh via `sessionStorage`
- [ ] Chat input disabled while AI response in-flight

## Implementation Checklist
- [ ] Create `intakeService.ts` with `sendMessage()`
- [ ] Create `ChatBubble.tsx` for patient + AI messages
- [ ] Create `ChatInput.tsx` with submit on Enter (no Shift) + 500-char limit
- [ ] Create `useIntakeSession.ts` managing messages + turn count + extracted data
- [ ] Create `IntakeChatPage.tsx` with auto-scroll + turn counter
- [ ] Add "Switch to manual form" passing extracted data
- [ ] Persist conversation state to `sessionStorage`
- [ ] Implement confidence fallback modal trigger when `confidenceScore < 0.7`
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete (update when wireframe provided)
