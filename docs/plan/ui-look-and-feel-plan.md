---
title: UI look and feel implementation plan
address: suite/plan/ui-look-and-feel-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-13
tags: [gamer, plan, ui, fluent-2, client]
---

# UI look and feel implementation plan

Draft plan for the [UI requirements](../business/requirements/ui-look-and-feel.md) under [[decisions|ADR-039]]. Nothing here is approved; the gate in [[status|work status]] stays `ready` and implementation waits for the `planned` gate.

## Scope

Presentation in `src/client/web/vc.Gamer.Client.Blazor` and `src/client/desktop/vc.Gamer.Client.Maui`, plus their view-model and parity tests. No change to Manager, Engine or Access components.

## Increments

| Increment | Outcome | Traces to |
| --- | --- | --- |
| UI-1 Theme and icons | Fluent 2 tokens with light and dark themes and the icon set in both clients; catalog and game chrome restyled | UI-FR-002, UI-FR-003 |
| UI-2 Card deck | Vector deck (faces and backs), selectable by deck key, rendered identically in both clients; Solitaire first | UI-FR-001 |
| UI-3 Card interaction | Select or drag, legal-target highlighting from the engine view, animated deal, draw and move, reduced-motion support; Solitaire first | UI-FR-004 |
| UI-4 Other card games | Gin Rummy and Five-Card Stud adopt the deck and interaction | UI-FR-001, UI-FR-004 |
| UI-5 Board games | Tic-Tac-Toe, Checkers and Chess adopt theme and icons (scope per PO decision) | UI-FR-002, UI-FR-003 |
| UI-6 Parity and accessibility | Parity tests cover new names and states; keyboard and screen-reader pass | UI-FR-005 |

## Dependencies and gates

1. CEO decides the deck art source and Fluent package; PO decides board-game scope and writes acceptance scenarios.
2. Approvals recorded, then the `planned` gate passes before UI-1 starts.
3. Each increment ends with `dotnet build Gamer.slnx -c Release` clean, all tests passing and a smoke launch of both clients.

## Risks

| Risk | Mitigation |
| --- | --- |
| No official Fluent 2 MAUI controls | Token `ResourceDictionary` and Fluent System Icons font; revisit if an official set ships |
| Deck art licensing | Original or openly licensed art only; record licences; no Microsoft Solitaire Collection assets |
| Visual parity between clients is hard to test | Parity stays at view-model and accessible-name level; manual visual review per increment |
| Animation harms accessibility | Honor the OS reduced-motion setting |
