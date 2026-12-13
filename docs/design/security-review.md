---
title: Gamer security and privacy review (U-3, U-4, regulatory)
address: suite/design/security-review
owner: agent/security-architect
status: draft
version: 0.1.1
last_updated: 2026-12-13
tags: [gamer, design, security, privacy]
---

# Gamer security and privacy review

Closes plan section 9 item 7 and validation V-5 once the CEO (acting as Security Architect and Product Owner under the waiver) approves it. It covers inventory U-3 (shared-device trust and data collection), U-4 (private hands on a shared device) and the regulatory not-applicable confirmation. The review uses the adopted design (system design 0.6.2, ADR-038 to ADR-040) and the code as built in cycle 1; it does not change either.

## Findings

| Id | Subject | Finding | Rating | Required action |
| --- | --- | --- | --- | --- |
| SEC-01 | Data collected | No accounts, no personal data, no network calls to third parties, no payments or stakes. Operational telemetry only (Aspire ServiceDefaults); the design (Q-09) says it carries no game content, which is not yet tested. | Accepted | Keep the Q-09 rule; add a VT-SEC check that no telemetry attribute holds a hand, board or preference value |
| SEC-02 | Session keys | `Access.GameState` creates 128-bit keys from `RandomNumberGenerator.GetBytes` (base64url). Opaque and unguessable. | Accepted | None; VT-SEC-01 already tests format and uniqueness |
| SEC-03 | Randomness | The shuffle uses `RandomNumberGenerator.GetInt32` in `Util.Randomness` (ADR-032). | Accepted | None |
| SEC-04 | Private hands on a shared device (U-4) | Gin Rummy shows a hand-over screen between turns and hides both hands until the next player confirms (OQ-08). The view model carries only hand sizes while hidden. Five-Card Stud deals all cards face up (OQ-19) and Solitaire is single-player, so neither has a private hand. | Accepted with condition | Keep VT-GIN-09 (Blazor never sends a hidden hand to the browser). The hand-over screen is a courtesy against casual viewing, not a security control; the help text must not describe it as one |
| SEC-05 | Hidden hands in the stored board JSON | `Access.GameState` holds the full board, including both Gin hands, in memory only, keyed by the opaque session key. The Manager builds the client view and does not pass the board through. | Accepted with condition | No client may receive the stored board; VT-F architecture tests keep clients on `Manager.GameSession.Contract` (ADR-027, ADR-040). If persistence to disk is ever added, this finding is reopened |
| SEC-06 | Blazor circuit privacy | Interactive server keeps state on the server per circuit. A session key is the only handle. That keys stay out of URLs and logs is not yet verified. | Accepted with condition | Confirm during C2-1 that session keys are not written to telemetry or logs (add to SEC-01 check); one circuit cannot read another's session without its key |
| SEC-07 | New in cycle 2: preferences | Theme, deck choice and the first-play flag are client-owned, local to the device (MAUI preferences, browser storage). They carry no personal data and no secret. | Accepted | Store only those three values; no identifier, no timestamp, no session key. Add a VT-SEC check on the stored keys |
| SEC-08 | New in cycle 2: art and help assets | Decks, boards and pieces are static images shipped with the clients (ChatGPT generated, 2026-12-13). Help text is catalog data. No executable content, no remote fetch. | Accepted | Vendor assets as static files, no runtime download; provenance records stay with the assets |
| SEC-09 | Dependencies | New packages arrive in cycle 2 (Fluent UI Blazor, Fluent icons). | Accepted with condition | Pin through central package management and record the version at C2-1 (EA decision 2026-12-13); review the package source and licence at that time |
| SEC-10 | Backgammon (later phase) | Two people on one device, no hidden information, no computer opponent. | Accepted | None now; reviewed again in its own phase |

## Regulatory

Not applicable. No accounts, personal data, payments, wagering or online play; Five-Card Stud has no betting (ADR-018). Revisit triggers: any online play, server persistence of sessions, user identity, stakes, or collection of device or usage data beyond operational telemetry.

## Conditions carried into the plan

1. VT-SEC additions: no hand, board, preference value or session key in telemetry or logs; the preference store holds exactly theme, deck and first-play flag.
2. Help text describes the hand-over screen as a courtesy, not a security control.
3. Re-open this review on any revisit trigger above.

## Approval

Security Architect review and PO regulatory confirmation: approved by the CEO (visionarycoder), 2026-12-13, with the conditions above.
