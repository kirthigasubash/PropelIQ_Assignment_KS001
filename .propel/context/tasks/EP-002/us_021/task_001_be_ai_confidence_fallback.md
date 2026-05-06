# Task - TASK_001

## Requirement Reference
- **User Story**: US_021 — Intake Confidence Scoring & Automatic Manual Fallback
- **Story Location**: `.propel/context/tasks/EP-002/us_021/us_021.md`
- **Acceptance Criteria**:
  - AC-1: If session confidence drops below 70% → system offers "switch to manual form" with 1-click transition.
  - AC-2: Switching mid-conversation pre-fills all correctly extracted AI fields into the form.
  - AC-3: Confidence ≥70% throughout → no fallback prompt shown.
  - AC-4: Each API response includes `confidence_score (0.0–1.0)` field.
  - AC-5: Fallback threshold readable from config; changeable without redeployment.
- **Edge Cases**:
  - Repeated fallback triggers (>20% rate in 1 hour): monitoring alert fires.
  - Patient ignores fallback offer: re-offered every 2 turns while confidence < threshold.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-intake-fallback.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Cache | Redis (Upstash) | 7.0+ |
| Monitoring | Application Insights | Latest |
| AI/ML | Azure OpenAI | GPT-4 Turbo |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-003 |
| **AI Pattern** | Conversational Interface |
| **Prompt Template Path** | `server/PropelIQ.Api/Prompts/intake/` |
| **Guardrails Config** | `server/PropelIQ.Api/Config/AiGuardrails.cs` |
| **Model Provider** | Azure OpenAI |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Extend `ConversationService` with confidence threshold logic: after each turn, if the aggregated `confidenceScore < threshold (config-driven, default 0.70)`, set `session.requiresFallback = true` in Redis. Add a fallback rate metric to Application Insights. The FE `IntakeChatPage` reads `requiresFallback` from response and renders the fallback modal. The fallback modal on confirm navigates to `/intake/form` with `extractedData` in navigation state.

## Dependent Tasks
- `EP-002/us_020/task_002_be_intake_conversation_api.md` — Conversation API with confidence scoring.
- `EP-002/us_020/task_001_fe_intake_chat_ui.md` — Chat UI must exist to show fallback modal.

## Impacted Components
- `server/PropelIQ.Api/Services/ConversationService.cs` — add confidence threshold check
- `server/PropelIQ.Api/Config/AiGuardrails.cs` — add `FallbackThreshold` config key
- `app/src/components/FallbackModal/FallbackModal.tsx` — confirmation modal
- `app/src/pages/IntakeChatPage.tsx` — render FallbackModal when required

## Implementation Plan
1. Add `IntakeFallbackThreshold` config key (default `0.70`) to `appsettings.json`; `AiGuardrails` reads it at startup.
2. In `ConversationService.ProcessTurnAsync`: after computing `confidenceScore`, compare against `FallbackThreshold`; if below, set `session.fallbackOfferShown = true` in Redis; re-offer every 2 turns.
3. Include `requiresFallback: bool` and `turnsSinceFallbackOffer: int` in `ConversationTurnResponseDto`.
4. Track Application Insights custom metric `intake.fallback_triggered` per session; emit alert if rate > 20% per hour.
5. Create `FallbackModal.tsx` (FE): dialog with message "I'm having trouble — switch to the form?"; "Yes, switch" button → navigate to `/intake/form` with `state: {extractedData}`; "No, continue" dismisses modal.
6. Modify `IntakeChatPage.tsx`: check `response.requiresFallback`; render `FallbackModal` if true.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Services/ConversationService.cs` | Add confidence threshold check + session flag |
| MODIFY | `server/PropelIQ.Api/Config/AiGuardrails.cs` | Add FallbackThreshold config |
| MODIFY | `server/PropelIQ.Api/appsettings.json` | Add IntakeFallbackThreshold key |
| CREATE | `app/src/components/FallbackModal/FallbackModal.tsx` | Switch-to-form confirmation modal |
| MODIFY | `app/src/pages/IntakeChatPage.tsx` | Render FallbackModal on requiresFallback |

## External References
- [ASP.NET Core Configuration Reload](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-8.0#reloading-config-data)
- [Application Insights Custom Events/Metrics](https://learn.microsoft.com/en-us/azure/azure-monitor/app/api-custom-events-metrics)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
npm run dev
```

## Implementation Validation Strategy
- [ ] Set threshold to 0.99 in config; send a message → fallback modal appears
- [ ] "Yes, switch" in modal → form opens with pre-filled fields from AI extraction
- [ ] Threshold change in `appsettings.json` takes effect without restart (hot-reload)
- [ ] `intake.fallback_triggered` metric visible in Application Insights
- [ ] Alert fires when fallback rate exceeds 20% in 1-hour window

## Implementation Checklist
- [ ] Add `IntakeFallbackThreshold` to `appsettings.json` and `AiGuardrails.cs`
- [ ] Add confidence check + `requiresFallback` flag in `ConversationService`
- [ ] Re-offer every 2 turns while confidence below threshold
- [ ] Add `requiresFallback` field to `ConversationTurnResponseDto`
- [ ] Track `intake.fallback_triggered` metric in Application Insights
- [ ] Create `FallbackModal.tsx` with confirmed switch + dismiss
- [ ] Update `IntakeChatPage.tsx` to show modal when `requiresFallback = true`
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete
- [ ] **[AI Tasks - MANDATORY]** Verify fallback logic tested with low-confidence scenarios
