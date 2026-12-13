---
title: Gamer verification design
address: suite/design/verification-design
owner: agent/ta
status: draft
version: 0.4.0
last_updated: 2026-12-13
tags: [gamer, design, verification, ta]
---

# Gamer verification design

Written by the TA role under the verification workflow pinned at Governance a829ee5 (`docs/software-delivery-governance/workflows/verification.md` and `docs/implementation-standards/verification-and-delivery/*`). The CEO waived the independent TA, Scribe and SA conformance steps for this repository and acts as approver. Approval of a revision is recorded in section 11. No test code exists yet; this document is the design the Test Developer implements after the `planned` gate.

**Revision 0.4.0 (2026-12-08)** rechecks the design against Governance a829ee5: the Ifx content scan follows the IFX scope (no business-operation or Manager-to-Engine interface in Ifx), and section 10 lists the tests that change if the CEO decides the conflicts C-1 to C-3 (system design 5.0.3). The boundary type inventory (system design 5.7) gives VT-S-04 its expected owner list. Contract tests stay per owning component.

**Revision 0.3.0** follows the CEO rulings on two Ifx layers (ADR-030): the universal `vc.Ifx` consumed as a package and a restricted suite-local Ifx (`Ifx.Engines`, `Ifx.Piles`) with null provider defaults only; one generic `Manager.Session` replacing the six per-game Managers (ADR-033, CEO decision pending); the `vc.Ifx` response envelope (ADR-034); engine parameters from catalog JSON (ADR-036). Tests stay in the owning component's project. A test of a generic Ifx type uses a non-business item type, and per-Engine interface-conformance tests live in each Engine's own project (no shared conformance kit). If the CEO rejects ADR-033, the per-game Manager rows of revision 0.2.0 return.

**Revision 0.2.0** follows the CEO ruling that each component owns its contracts and objects (ADR-022) and the two Resource Access components (ADR-029). The shared `GameRulesContract` suite and the shared test-support library are removed: every component is verified through its own published contract by tests that live in that component's own test project, with no shared base class or kit that hides which component owns a behavior.

## 1. Inputs

| Input | Revision | State |
| --- | --- | --- |
| [[ontology|Ontology]] | 0.6.0, entries at revision 1 | Draft, not approved, no digest |
| [[requirements-inventory|Requirements inventory]] and seven requirement documents | 0.2.3 and drafts 0.1.x | Draft |
| [[system-design|System design]], [[interactions|interactions]], [[decisions|decisions]], [[validation|validation]] | 0.4.0 | Draft, SA owned |
| Unit-testing, integration-support and definition-of-done standards | Governance a829ee5 | Pinned, read-only |

Expected outcomes below follow the ontology resolutions, not the unresolved wording in the original acceptance rows. Where an original row says "documented choice" (GIN-AC-02, GIN-AC-03, SOL-AC-02, CHK-AC-07, CHS-AC-06) the test design states the resolved outcome and cites the OQ and ADR. A change of any resolved rule invalidates the marked tests (section 10).

## 2. Verification principles

1. **Independence.** Test Developers must not have contributed to the production behavior under test. Production Developers may run tests but not write or change them. The TA approves each Test Developer implementation plan before writes.
2. **Black-box through each owner's contract.** An Engine test uses only that Engine's own contract (`Start`, its verbs, `ViewOf`, `Snapshot`, `Restore`). A Manager test uses only that Manager's contract and test doubles of the contracts it calls (the Ifx engine interface implemented by a double, `Access.GameState`, `Util.Randomness`, `IEngineParametersProvider`), written inside that Manager's own test project. No test reads an Engine's internals (ADR-024) and no test project references another component's `.Service`.
3. **Determinism.** No test uses wall clock, network, ambient randomness or the filesystem except through a controlled boundary. Shuffles come from an injected seed or fixture arrangement (ADR-026, ADR-032, OQ-07).
4. **Expected values come from the requirements and published rules,** not from running the implementation. Perft counts, famous checkmates and fixture hands are independently sourced.
5. **A rejected action never changes state.** Every Engine suite asserts that a rejected operation returns the same state, view and outcome, and every Manager suite asserts that a rejection writes nothing to `Access.GameState`.
6. **Test through a real entry point.** The earliest complete use case (Tic-Tac-Toe) is exercised through each client's real UI (section 7).
7. **Owned objects only.** A test asserts against the owning component's objects. Translation at the Access and Client boundaries has its own mapping test (VT-MAP); the Manager passes Engine objects through unchanged, which a pass-through test asserts (ADR-033), so drift is caught at the boundary, not hidden in a shared type.

## 3. Test levels and strategy per component

| Level | ID | Scope | Technology |
| --- | --- | --- | --- |
| Unit | U | One component through its own contract | MSTest, one test project per component under `tests/unit` (standard `unit-testing-standards`) |
| Contract | C | One component's published contract behavior, written in that component's own test project (section 4.1) | MSTest; no cross-component base class |
| Mapping | M | A Manager's translation of Access objects, and a Client's mapping of Manager and Engine view types to view models, lossless; plus the Session Manager's pass-through of Engine objects | MSTest in the owning component's test project, with the real callee contract objects |
| Parity | P | The same call script through MAUI and Blazor, compared to the Session Manager's view transcript and to each other | Integration harness plus UI automation (section 7) |
| Integration | I | Composition root with real Managers, Engines, Access and Util; then each client through its real UI | MSTest in `tests/integration`; Playwright for Blazor; Windows UI Automation for MAUI (EA to confirm tooling) |
| Static and build | S | Layout, purity, naming, analyzers, reference graph | `Test-CSharpLayout`, analyzers, a reference-graph test (section 9) |

| Component | Levels | Strategy |
| --- | --- | --- |
| Util.Randomness | U, C | The seeded arrangement gives the same result for the same seed on every run and platform; the fixture variant returns the supplied order; the production variant yields a valid arrangement (distinct integers 0 to count minus 1). TA requirement on the Util design: the seeded algorithm is specified in the Detailed Design (not `System.Random`) so the golden arrangements never drift. |
| Ifx.Engines, Ifx.Piles (suite-local) | U, S | `Pile<TItem>` is tested with a non-business item type (integers): count, top, draw, add, build from a canonical list plus an arrangement, immutability, empty-pile draw rejected, invalid arrangement rejected. `NullEngineParametersProvider` returns empty text. VT-S-05 scans Ifx projects for business types, rule logic and non-null provider implementations. Interfaces have no behavior to test. |
| Engine x6 | U, C, P source | Section 5 per game. No collaborator exists, so no fakes. Each Engine suite includes its own `Snapshot` and `Restore` round trip and invalid-snapshot rejection, and conformance to the Ifx engine interface (arrangement size, start with and without parameter text, defaults on empty text, invalid parameter text rejected) in its own project. |
| Access.Catalog | U, C | Parses the embedded JSON catalog into its own objects: every planned game once with category, sequence, shipped flag, rules text sections and opaque parameter text; an unknown game key is rejected; malformed JSON is a fault, not an empty list; rules and parameter text are returned unchanged; its `IEngineParametersProvider` service returns the parameter text for a game and empty text for a game without any. |
| Access.GameState | U, C | Create, read, replace, remove; the board JSON is stored and returned byte for byte without interpretation; players preserved; an unknown or removed session key reports a rejection; a stale revision on replace is rejected; nothing is written to disk; keys are opaque and distinct. |
| Manager.Catalog | U, M | Test double of `Access.Catalog` (its own double). Lists every planned game once with category and availability, unavailable games visible; returns rules text. |
| Manager.Session (one generic Manager) | U, C, M | Test doubles in its own project of an Ifx engine interface (a non-business double with integer state), `Access.GameState`, `Util.Randomness` and the parameters provider; plus one run per game closed over the real Engine and a real in-memory Access. Verifies orchestration: start creates a record with a fresh state, passing parameter text and an arrangement of the Engine's size (none for board games); each move restores state, calls the Engine, and saves only on acceptance; a rejection writes nothing and returns the unchanged view with the reason; a stale write is reported; start again after a result is allowed and during play rejected as the Engine says; leave removes the record; Engine views and outcomes are passed through unchanged (SHELL-FR-003, ADR-033). |
| Client.Maui, Client.Blazor | U, P, I | Each client's own view-model logic (view-to-label mapping, announcements, focus order and selection from its Manager view fixtures) is unit tested in that client's own test project, with no toolkit types where avoidable; plus parity and integration. bUnit for Blazor components where cheaper (TA decision per component). |
| Hosting.Composition | I, S | Every component resolves from the container; catalog consistency check INT-S1: available catalog entries, registered game Managers and client screens agree. |
| Hosting.AppHost, ServiceDefaults | I | Section 7 scenario INT-S9. |

## 4. Test infrastructure

Owned by the TA, implemented by Test Developers, delivered in increment 1 (see [[project-plan|project plan]]). There is **no shared test kit**: no common abstract suite, no shared fakes library, no shared game fixtures project. Shared infrastructure is limited to the test framework, the coverage tool and CI configuration. Fixtures are data files owned by the TA and each test project reads only its own component's fixture folder.

### 4.1 Contract test checklist per owning component

Each component's test project writes these tests itself against its own contract. The IDs are checklist labels, not shared code; a component that does not have the behavior marks the item not applicable in its test plan.

| ID | Applies to | Expectation |
| --- | --- | --- |
| C-01 Start is fresh | Engine, Manager | Two starts with the same inputs give equal views; no state is shared between them. |
| C-02 Purity | Engine | The same inputs applied twice give equal states, views and outcomes; the input state is unchanged. |
| C-03 Rejection preserves state | Engine, Manager | For each illegal case: `Success = false`, one error with a stable reason code and display text, the resulting view equals the prior view, and a Manager writes nothing. |
| C-04 Terminal state is final | Engine | After an outcome, every operation except the allowed start again is rejected and the view is unchanged. |
| C-05 View integrity | Engine, Manager | The view names every region and cell the game has with an accessible name, and never relies on color alone (a token or text exists for every distinct state). |
| C-06 No hidden leak | Gin Rummy Engine and Manager | For a viewer, no card outside that viewer's visibility appears in the view or in anything the Manager returns (vacuously true for the other games). |
| C-07 Wrong actor | Engine | An action attributed to the non-active player is rejected with the wrong-turn reason. |
| C-08 Snapshot round trip | Engine | `Restore(Snapshot(state))` gives a state with an equal view; `Restore` of a corrupted or impossible snapshot is rejected. |
| C-09 Pass-through and mapping | Session Manager; Client | Session Manager: the Engine's view and outcome objects are returned unchanged (same values, field by field). Client: every field of the Manager and Engine view types maps to the view model, one assertion per field (VT-MAP). |

### 4.2 Fixtures and datasets

Fixtures live in `tests/fixtures/<component>` as data files, owned by the TA (content constraints) and materialized by the Test Developer, then reviewed by the TA. Seeds are integers recorded next to each golden transcript. Golden values are computed from independent sources, never by running the implementation. A deck fixture is an integer arrangement of the owning Engine's own canonical order (the Engine owns the mapping from integers to its cards); no cross-game deck fixture exists.

| ID | Content | Used by |
| --- | --- | --- |
| FX-TTT-LINES | The eight lines and the move scripts of TTT-AC-07 to AC-12 | TTT |
| FX-CHK-POS | Board positions (piece placement plus side to move) for single capture, chain capture, forced capture, crowning, blocked side, king-only run | CHK |
| FX-CHS-PERFT | Start position perft 1 to 5: 20, 400, 8,902, 197,281, 4,865,609 | CHS-AC-02 |
| FX-CHS-POS | FEN-style positions: fool's mate, castling cases, en passant, promotion, stalemate, fifty-move, threefold, insufficient material | CHS |
| FX-DECK-SOL | Seeds and fixture orders: a standard deal; a deck in which the stock is exhausted three times without a move; a nearly won position | SOL |
| FX-DECK-GIN | Fixture decks: a deal with known 10-card hands; hands that form set plus run; deadwood 0, 10 and 11; an undercut; a stock that empties | GIN |
| FX-DECK-FCS | Fixture decks and 5-card hands for each rank including wheel (A-2-3-4-5) and ace-high straights, kicker ties, equal hands | FCS |
| FX-CATALOG | A catalog JSON document with all seven games, one unshipped, plus a malformed document and a duplicate-key document | Access.Catalog, Manager.Catalog |
| FX-STATE | A board JSON text with Unicode and large content, a stale-revision scenario | Access.GameState |
| FX-PARITY | Per game, one call script plus its golden Manager session view transcript | P |

Hand ranking and deadwood tests also use a table-driven dataset (one row per hand or per hand/stock-card combination) so a defect points to a row.

## 5. Per-game strategy

| Game | Strategy notes |
| --- | --- |
| Shell, Catalog | Catalog Manager unit tests with a catalog Access double; Access.Catalog tests against the real JSON; integration scenarios with a real game (TTT first). |
| Tic-Tac-Toe | Fully scripted from the requirement. Exhaustive check: enumerate every legal game (about 255,168 move sequences) and assert terminal-state invariants (the result is a win for exactly the completing mark, or a draw only when full and no line). |
| Checkers | Position-table tests. Randomized legal-play property test (seeded): from the start, play random legal actions for N games and assert invariants (piece count never rises; man never moves backward; a capture is always taken when available). |
| Chess | Perft is the primary proof of movement and check filtering. Position tables for castling, en passant, promotion (auto queen), draws. Seeded random-playout property test: the engine never produces a position where the mover is in check after its own move. |
| Solitaire | Seeded deals for generic tests; fixture orders for pass counting and stuck (ADR-021). Invariant: all 52 cards exist exactly once across stock, waste, tableau and foundations after every action. |
| Gin Rummy | Fixture decks. Table-driven deadwood and best-meld tests. View redaction tests per viewer (hand-over state). Scoring tests per ADR-016. |
| Five-Card Stud | Table-driven hand ranking (every category, wheel and ace-high), pairwise comparison table, tie. No betting or pot exists to test (FCS-BR-004). |

## 6. Traceability: acceptance criteria to test designs

Test design IDs are `VT-<area>-nn`. Every row names the level, dataset and expected observation. Parity scenarios are IP (see section 7). Where an acceptance row has no stated expectation the test design records the expectation derived from the ontology resolution.

### 6.1 Shell (SHELL-AC)

| AC | Test design | Level | Dataset | Expectation |
| --- | --- | --- | --- | --- |
| SHELL-AC-01 | VT-SH-01 catalog lists each game once with category and unavailability; VT-SH-02 select opens the game screen and starts a fresh session through that game's Manager | U (Manager.Catalog, Access.Catalog), I | FX-CATALOG; real catalog | Each planned game once; unavailable ones listed as unavailable; selection starts that game's Manager session |
| SHELL-AC-02 | VT-SH-03 each game Manager defers legality to its Engine (Manager test with an Engine double that accepts or rejects); VT-TTT-IP-01 scripted full TTT game through each client | U, I | Engine double; FX-TTT-LINES | Shell shows the Engine's turn, result and reason unchanged (lossless mapping C-09) |
| SHELL-AC-03 | VT-SH-04 finished result persists until restart or leave; VT-SH-05 a new session has no inherited state | U, I | TTT win script | Result in view; after restart empty board |
| SHELL-AC-04 | VT-SH-06 leave removes the record from `Access.GameState` and no state survives (OQ-01, OQ-02) | U, I | Active session; temp-folder write watcher | Session key unknown afterward; no files written |
| SHELL-AC-05 | VT-A11Y-01 to -03 keyboard only and screen-reader checks per game (section 8) | I | Per-game accessibility script | Every step possible without a pointer; names announced |
| SHELL-AC-06 | VT-IP-MAUI per game completes end to end | P, I | FX-PARITY | Completes with the same transcript as Blazor |
| SHELL-AC-07 | VT-IP parity compare | P | FX-PARITY | Identical cell, pile, hand, turn, result and reason transcripts |
| SHELL-AC-08 | VT-OPS-01 clean-start AppHost scenario | I | Clean workspace, documented prerequisites | Dashboard shows web app ready; both clients play TTT without endpoint edits |

Indirect: GAM-SH-003 (each component owns its contracts and objects; Ifx holds none) has no AC. VT-S-01 asserts the reference graph and layout, VT-S-04 asserts that no two components share a business type and VT-S-05 that Ifx holds no business content (section 9). GAM-IN-001 to GAM-IN-003 and TTT-IN-001 are direction items verified by document review (validation traceability) and VT-S-01.

### 6.2 Tic-Tac-Toe (AC-01 to AC-15, aliased TTT-AC-nn)

| AC | Test design | Level | Dataset | Key assertions |
| --- | --- | --- | --- | --- |
| 01 | VT-TTT-01 | U | none | Before start, `PlaceMark` at A1 is rejected; after `Start`: nine empty cells, X active, no result |
| 02 | VT-TTT-02 | U | A1 B2 | Only A1=X, B2=O; turn O then X |
| 03 | VT-TTT-03 | U | A1, A1, B2 | Occupied reason; O still active; B2 accepted |
| 04 | VT-TTT-04 | U | D1, A0 | Out-of-board reason for each; X can still play |
| 05 | VT-TTT-05 | U | A1, then an X-attributed move at B1 | Wrong-turn reason; B1 empty; O active |
| 06 | VT-TTT-06 | U | A1 B1 A2 B2 | No win; X active |
| 07 | VT-TTT-07 table | U | Eight lines; plus A1 A2 B1 B2 C3 C2 | X wins on move five for each line; the O-win game wins on its sixth move |
| 08 | VT-TTT-08 | U | Nine moves A1 B1 C1 A2 B2 C2 B3 A3 C3 | X wins on move nine, line A1 B2 C3, no draw |
| 09 | VT-TTT-09 | U | A1 B1 C1 A2 A3 C2 C3 B3 B2 | Two lines reported, one X win |
| 10 | VT-TTT-10 | U | Draw script | X active after move eight; full board no line announces a draw after move nine |
| 11 | VT-TTT-11 | U | Win then C3; draw then A1 | Both rejected with ended-game reason; views unchanged |
| 12 | VT-TTT-12 | U | New game after A1; restart after X win, O win, draw | Rejected while active; fresh board with X active otherwise |
| 13 | VT-A11Y-TTT | I | Keyboard and screen-reader script | Section 8 |
| 14 | VT-TTT-IP | P | FX-PARITY: AC-11 win, AC-10 draw, AC-03 retry | Identical transcripts; MAUI by touch, Blazor by pointer |
| 15 | VT-OPS-01 | I | AppHost | Dashboard ready; AC-11 played in Blazor and MAUI |

Plus VT-TTT-X exhaustive enumeration (section 5) as a regression guard.

### 6.3 Checkers (OQ-10, OQ-11, ADR-013)

| AC | Test design | Dataset | Expectation |
| --- | --- | --- | --- |
| CHK-AC-01 | VT-CHK-01 | none | 12 plus 12 pieces on dark squares of rows 1-3 and 6-8 (rows mirrored as in ADR-017); Red to move; no result |
| CHK-AC-02 | VT-CHK-02 | FX-CHK-POS | Forward diagonal accepted and the turn passes; a man backward rejected, state unchanged |
| CHK-AC-03 | VT-CHK-03 | Capture opportunity | Non-capture rejected as mandatory-capture; capture removes the jumped piece |
| CHK-AC-04 | VT-CHK-04 | Chain position | Whole chain in one action sequence; all jumped removed; turn passes once at the end |
| CHK-AC-05 | VT-CHK-05 | Man one step from far row, and a man crowning mid-capture | Becomes king; the turn ends on a mid-capture crowning (ADR-013) |
| CHK-AC-06 | VT-CHK-06 | No-pieces position; blocked-only-piece position | Win for the other side in both; further moves rejected |
| CHK-AC-07 | VT-CHK-07 | 40 consecutive king-only moves by each side (80 plies) | Draw announced after the 80th ply; board and turn preserved; a capture or man move resets the count; a count of 79 plies is not a draw |
| CHK-AC-08 | VT-CHK-IP | FX-PARITY | Identical opening transcripts on both clients |

### 6.4 Chess (OQ-12 to OQ-14, ADR-015)

| AC | Test design | Dataset | Expectation |
| --- | --- | --- | --- |
| CHS-AC-01 | VT-CHS-01 | none | Standard start; White to move; no result |
| CHS-AC-02 | VT-CHS-02 | FX-CHS-PERFT | Counts 20, 400, 8,902, 197,281 (required); 4,865,609 when the run budget allows. Q-04 timing measured separately (section 9) |
| CHS-AC-03 | VT-CHS-03 | 1. f3 e5 2. g4 Qh4# | Black checkmates; White loses; further moves rejected |
| CHS-AC-04 | VT-CHS-04 table | Castling positions | Rejected: through check, after king or rook moved, with pieces between, out of check; accepted: legal castling moves the rook too |
| CHS-AC-05 | VT-CHS-05 | En passant position | Immediate capture legal and removes the pawn; delayed capture rejected |
| CHS-AC-06 | VT-CHS-06 table | Promotion; stalemate; fifty-move (100 half-moves, OQ-12); threefold (OQ-13 identity); insufficient material (K v K, K+minor v K) | Promotion always yields a queen and no choice is offered (OQ-14); each draw announced automatically with its reason; a capture or pawn move resets the fifty-move count |
| CHS-AC-07 | VT-CHS-IP | FX-PARITY | Identical boards, turn, check state, reasons |

### 6.5 Solitaire (OQ-16, ADR-021)

| AC | Test design | Dataset | Expectation |
| --- | --- | --- | --- |
| SOL-AC-01 | VT-SOL-01 | Seeded deal | 28 tableau cards in piles of 1 to 7, top face up; 24 stock; empty waste and foundations; 52 unique cards |
| SOL-AC-02 | VT-SOL-02 | FX-DECK-SOL | Draw-one moves one card stock to waste. After the stock empties, the waste turns over (reverse order, no shuffle) to a new stock after pass 1 and after pass 2; after pass 3 no further turnover is accepted (rejection with reason) |
| SOL-AC-03 | VT-SOL-03 | Position with legal and illegal tableau runs | Legal run relocates; illegal rejected with reason and no change; waste-to-tableau and foundation-to-tableau accepted when legal |
| SOL-AC-04 | VT-SOL-04 | Ace to foundation, then same suit ascending | Founds; next ascending same-suit card accepted; wrong suit or rank rejected |
| SOL-AC-05 | VT-SOL-05 | Empty tableau pile | Only a King (or King-led run) accepted |
| SOL-AC-06 | VT-SOL-06 (win), VT-SOL-07 (stuck) | Near-won fixture; exhausted three-pass fixture with no tableau or foundation move | Win with 52 on foundations; `Stuck` with reason `NoLegalMoveAfterThirdPass` only after the third pass is exhausted and no move remains; never `Stuck` while a draw or a recycle is available |
| SOL-AC-07 | VT-SOL-IP | Seeded fixture | Identical piles, waste, foundations, pass counter display and reasons |

### 6.6 Gin Rummy (OQ-08, OQ-17, OQ-18, ADR-012, ADR-016)

Scoring tests marked **CEO review** depend on ADR-016 readings.

| AC | Test design | Dataset | Expectation |
| --- | --- | --- | --- |
| GIN-AC-01 | VT-GIN-01 | FX-DECK-GIN | 10 cards each, one turn-up on the discard pile, stock 31 (21 dealt of 52); non-dealer to play first. The original "32" row is superseded by ADR-016 |
| GIN-AC-02 | VT-GIN-02 | Fixture | Draw from stock and from discard accepted; the empty-stock case ends the hand as a draw with no score (OQ-17) |
| GIN-AC-03 | VT-GIN-03 | Fixture | Discard accepted; drawing the just-discarded card is rejected (OQ-17); other discard-pile cards per ADR-016 |
| GIN-AC-04 | VT-GIN-04 table | Hands with known melds | Deadwood equals the minimum point total over all legal meld sets; overlapping set or run ambiguity resolved by the best meld |
| GIN-AC-05 | VT-GIN-05 | Deadwood 10 and 11 | Knock accepted at 10 and rejected at 11 with the reason |
| GIN-AC-06 | VT-GIN-06 table | Gin, undercut, knock, equal deadwood | Gin scores 25 plus the opponent's deadwood; undercut scores 25 plus the difference; knock scores the difference; equal deadwood scores nothing (**CEO review**); no layoff accepted; a game ends at 100 or more |
| GIN-AC-07 | VT-GIN-IP | FX-DECK-GIN | Identical transcripts for the same viewer on both clients |
| (no AC) GIN-BR-007 | VT-GIN-07 | Knock sequence | No layoff action exists; opponent cannot add to melds |
| (derived) OQ-08 | VT-GIN-08 | Hand-over fixture | Between turns the view holds neither hand until the incoming player confirms; after `ConfirmHandOver` only that player's hand is visible; the outgoing hand and the stock order never appear in either view or in the Manager's session view. The stored board JSON is never returned to a client. Blazor payload inspection (VT-GIN-09) confirms no hidden card is sent to the client |

### 6.7 Five-Card Stud (OQ-19, ADR-018)

| AC | Test design | Dataset | Expectation |
| --- | --- | --- | --- |
| FCS-AC-01 | VT-FCS-01 | Seeded and fixture deals | Both hold exactly five cards, all face up, 10 distinct cards from one deck |
| FCS-AC-02 | VT-FCS-02 table | One row per rank category plus wheel and ace-high | Every category ranked correctly; wheel is the lowest straight; ace-high straight is the highest |
| FCS-AC-03 | VT-FCS-03 table | Pair comparisons | Stronger hand wins; kicker ties follow rank order of kickers |
| FCS-AC-04 | VT-FCS-04 | Identical-rank hands in different suits | Tie, announced as a draw; no pot or split chips (ADR-018) |
| FCS-AC-05 | VT-FCS-IP | FX-DECK-FCS | Identical hands and result on both clients |
| (no AC) FCS-BR-004 | VT-FCS-05 | Contract surface | The Engine and Manager contracts offer no bet, pot or fold operation (reflection over the published contract) |

## 7. Client parity and integration scenarios

**Parity harness (VT-IP).** For each game one call script and one golden transcript of that game's Manager session view (FX-PARITY). The harness is an integration test, not shared client code. It drives each client through its real UI, reads the visible state through the platform accessibility tree, normalizes it through that client's own labels to a canonical text projection of the Manager view, and compares each client's transcript to the golden Manager transcript and to the other client. A mismatch names the first diverging call. Identical rendering pixels are not compared (OQ-06). MAUI uses Windows UI Automation on the Windows target; Blazor uses Playwright (EA to confirm tooling).

**Integration scenarios** (each uses a real entry point, real components, the actual builds, and records provider and consumer revisions):

| ID | Use case | Entry point | Success | Failure and recovery |
| --- | --- | --- | --- | --- |
| INT-S1 | Catalog (INT-01) and catalog consistency | Composition root `ICatalogManager`, then each client | Every game once with category; every available entry has a registered game Manager and a screen in each client; no unavailable entry has either | Unavailable game visible; a mismatch fails the check |
| INT-S2 | Play TTT to a result (INT-02 to INT-04) | **Blazor in a browser and MAUI on Windows** (earliest complete use case) | AC-11 win and AC-10 draw reached; result shown unchanged | Occupied cell rejection leaves the same player able to retry |
| INT-S3 | Start again (INT-05) | Both clients | Fresh board after each result | New game during an active game rejected |
| INT-S4 | Leave to the catalog (INT-06) | Both clients | Session removed; no files written; Blazor circuit close discards | Returning shows a fresh game |
| INT-S5 | Accessible play (INT-07) | Both clients | Section 8 | n/a |
| INT-S6 | Parity (INT-08) | Both clients | Section 7 harness | First divergence reported |
| INT-S7 | Card games with deck order (INT-02) | Composition root with seeded and fixture arrangements | Same seed gives the same deal on both clients | An arrangement that is not valid for the Engine is rejected by the Engine |
| INT-S8 | Gin Rummy hand-over | Both clients | Hidden hand not rendered nor sent | Cancelled confirmation keeps both hidden |
| INT-S9 | Local environment (INT-09) | AppHost | Dashboard ready; both clients complete a game | Missing prerequisite is reported by the documented check |

Every substitute (Engine double, Access double, fixture deck order) is allowed in unit tests only and is removed from the acceptance path of INT-S1 to INT-S9, which use production components and the seeded or fixture arrangement from Util.Randomness.

## 8. Accessibility verification (SHELL-AC-05, TTT-AC-13, Q-05)

For each shipped game and each client:

- VT-A11Y-01 **Keyboard only.** Start, play, recover from a rejection, read the result, play again, leave. Pass rule: every step completes with no pointer; focus is visible after each action.
- VT-A11Y-02 **Names and state.** Through the accessibility tree: every cell, piece and card exposes position or identity, owner and state (empty, X, O, red king, face-down card). Pass rule: no focusable element lacks a name.
- VT-A11Y-03 **Announcements.** Turn changes, rejections and results are exposed as a status or live region. Pass rule: each of the scripted actions produces the expected announcement text from the Manager's session view messages.
- VT-A11Y-04 **Non-color cues.** Under a forced-grayscale or high-contrast render, state remains distinguishable (marks, piece-type and side text, rank and suit). Pass rule: an automated check that distinct states have distinct text or shape names (C-05), plus a TA-reviewed screenshot sample.

A human screen-reader pass (NVDA on Windows for both clients) is recorded once per game by the Test Developer as exploratory evidence. Automated checks decide pass or fail; the human pass is supporting evidence.

## 9. Quality criteria (the eleven categories)

Each row is **applicable**, **notApplicable** or **unresolved** per the project-delivery review. Criteria are measurable as workload, environment, metric, threshold, window and pass rule. The SA proposed thresholds Q-03 and Q-04 await EA and PO confirmation (inventory U-1).

| Category | Status | Criterion and measure | Test design |
| --- | --- | --- | --- |
| behavior | Applicable | Every AC in section 6 passes. Pass rule: 100% of listed AC test designs pass on the candidate build | Section 6 |
| terminology | Applicable | Every test name, fixture and message uses ontology terms for the approved entry revisions; no test references a term absent from the ontology. Pass rule: a terminology review at each increment closure by the PO against the ontology entry addresses | VT-DOC-01 review |
| performance | Applicable (thresholds to confirm) | Workload: 1,000 Manager operations (restore, Engine call, save, view) per game on the reference Windows desktop (4 cores, release build, warm). Metric: 95th percentile latency. Threshold: 50 ms non-Chess, 200 ms Chess (Q-03). Client reflects a move within 250 ms measured by the parity harness timestamps. Chess perft depth 4 under 5 s (Q-04) | VT-PERF-01 benchmark, VT-PERF-02 client timing |
| resilience | Applicable | Closing a Blazor circuit or leaving discards the session (Q-07). Pass rule: after leave or circuit close, the session key is unknown and no disk write occurs in a watched folder. No recovery of in-progress games is required (OQ-02) | VT-SH-06, INT-S4 |
| security | Applicable, partly unresolved | Session keys are opaque and not guessable (at least 128 bits of entropy, tested by format and uniqueness over 10,000 keys from `Access.GameState`); Blazor never sends a hidden Gin hand (VT-GIN-09); dependencies are pinned. Shared-device and circuit privacy review (U-3, U-4) is open with the Security Architect | VT-SEC-01, VT-GIN-09 |
| data | Applicable | Card conservation: 52 unique cards after every action (Solitaire, Gin, Stud); no duplicated deal; Checkers piece count never rises; reconciliation is by invariant checks inside the property tests. No persistence or migration exists (OQ-02) | Property tests per game, VT-SEC-01 |
| regulatory | NotApplicable (PO to confirm) | Rationale: no accounts, payments, personal data or wagering; Stud has no betting (ADR-018). Revisit trigger: any online play, persistence or stakes | none |
| accessibility | Applicable | Section 8 and Q-05 | VT-A11Y-01 to -04 |
| operations | Applicable | Clean start through AppHost on a documented machine shows web app ready within 120 s; health endpoint is ready; logs hold no game state beyond key and outcome (Q-10) | VT-OPS-01, VT-OPS-02 |
| verification | Applicable | Engine line coverage at least 95% and branch coverage at least 90% (a report, not proof, per the standard); all tests deterministic (three consecutive identical runs); no test depends on the clock, network or ambient randomness; independence recorded per work item | CI coverage report, VT-DET-01 |
| technology | Applicable | Build with warnings as errors, nullable on, C# 14, SDK per `global.json`; layout check clean (`Test-CSharpLayout`); reference graph follows the closed hierarchy (Clients to the two Managers and type-only to Engine contracts; Managers to Access, Util and the Ifx engine interface; Engines to Ifx and `vc.Ifx` only; Access to `vc.Ifx` only; no Engine to Engine; no Manager to Manager; no reference to another component's `.Service`); no two components share a business type; Ifx holds no business content; no private field starts with an underscore; async methods end in `Async` with `CancellationToken` last | VT-S-01 reference-graph and naming tests, VT-S-04 no-shared-type test, VT-S-05 Ifx content scan, build gate |

Static tests: VT-S-01 loads project references and asserts the hierarchy; VT-S-02 checks naming rules with the analyzer set; VT-S-03 checks that engines reference no I/O, clock, `System.Random` or Access types (Q-02); VT-S-04 asserts that no public type name or definition is declared in two components' `.Contract` projects except through the Governance reuse path and that each `.Contract` project builds in isolation (Q-13); VT-S-05 scans the suite-local Ifx projects and fails on any suit, rank, color, value, rule, outcome or result type, any engine behavior, any interface that carries a business operation or a Manager-to-Engine interaction (`ifx-scope`), and any provider implementation other than a technical null provider; VT-S-04's expected owner list is the boundary type inventory (system design 5.7).

## 10. Test impact of pending decisions

| Pending item | Tests affected | Rule |
| --- | --- | --- |
| C-1 ADR-033 conflicts with Governance (CEO decision) | VT-S-05, Manager.Session tests, per-Engine conformance tests, parity scripts | Fallback F-1 moves the engine interface into each Engine's `.Contract`, replaces the generic Manager tests with per-game Manager tests, and removes the Client-to-Engine type reference check |
| C-2 ADR-036 provider interface (CEO decision) | VT-S-05, parameter tests in Manager.Session | Fallback F-3 drops provider and null-provider tests; Manager.Session reads parameter text from Access.Catalog |
| C-3 ADR-035 neutral sequence (CEO decision) | Ifx.Piles tests | Rename changes test names only; the per-Engine fallback adds pile tests to each card Engine |
| ADR-016 Gin scoring totals and the 25 plus difference reading | GIN-AC-06, VT-GIN-06, GIN-AC-02 | CEO review; a change revises these rows only |
| ADR-021 pass counting (PO interpretation, CEO to confirm) | SOL-AC-02, SOL-AC-06, VT-SOL-02, VT-SOL-07 | A change of interpretation revises the fixtures only |
| ADR-009 hosting (EA to confirm) | VT-GIN-09, INT-S4, INT-S9 | A change of hosting revises the Blazor harness |
| Q-03, Q-04 thresholds | VT-PERF-01, VT-PERF-02 | Thresholds change with EA and PO confirmation |
| Ontology not yet approved | All | Expected outcomes cite entry revision 1; stale evidence after ontology approval is rerun |
| ADR-033 one generic Session Manager (CEO decision) | Manager.Session tests, C-09, parity harness scripts | Rejection restores six per-game Manager test projects and per-Manager mapping tests |
| ADR-034 `vc.Ifx` response envelope (CEO decision) | Every contract test that asserts `Success` and error codes | Assertions go through the envelope; a per-component response alternative revises assertions only |
| ADR-035 `Pile<TItem>` in Ifx (CEO decision) | Ifx.Piles tests, card Engine deck tests | Rejection removes Ifx.Piles tests and adds per-Engine pile tests |
| ADR-036 catalog parameters (CEO decision) | Parameter-text tests in Access.Catalog, Manager.Session and each Engine; fixtures pin parameter text | Rejection removes those tests and the parameter fixtures |
| ADR-029 JSON state in one Access (CEO review) | Access.GameState tests, Manager.Session save and restore tests | A per-game state Access moves these tests to six Access test projects |

A changed expected outcome requires a traceable baseline and a revised verification design; a production change alone never changes a regression test.

## 11. Process, ownership and approval

- **Ownership.** The TA owns this design, the fixtures and the acceptance of evidence. Test Developers (independent of the Production Developer of each component) write tests under a TA-approved plan. The Production Developer runs tests only.
- **Definition of done for a component** (standard `definition-of-done`): affected unit and contract tests pass, TA coverage criteria met, independent Test Developer verification recorded, parity and integration scenarios for the increment pass, no blocking message.
- **Evidence.** Results are pinned to revisions of the requirement, ontology entry, design and build. Evidence for a different revision is stale.
- **Approval.** The CEO acts as approver under the waiver; the SA conformance step against System Design 0.6.1 and the TA plan approval are waived by the CEO. Approval pending: CEO: ______ Date: ______

## 12. Revision 0.4.0 additions (2026-12-13): engine-family contracts, UI cycle, Backgammon

Draft. Verifies [[system-design|system design]] 0.6.1 section 10, the [[../business/requirements/ui-look-and-feel|UI requirements]] and the [[../business/requirements/backgammon|Backgammon requirements]]. Written by the TA role under the same waiver; no test code exists for these items.

### 12.1 Engine-family contract change (ADR-040)

| ID | Test design | Evidence |
| --- | --- | --- |
| VT-F-01 | Reference-graph test: no `Engine.*` project references any `Manager.*` project; Engines reference only their own family contract and `vc.Ifx` | Test fails on any upward reference |
| VT-F-02 | Contract test per family: each Engine family contract compiles in isolation and every Engine in the family implements it | Build and test result |
| VT-F-03 | Adapter test: `GameSession.Service` returns the Engine's view and outcome unchanged for every game (SHELL-FR-003), through both family contracts | Existing session fixtures pass with identical output before and after the move (golden comparison) |
| VT-F-04 | Clients reference only `Manager.GameSession.Contract` and `Manager.Catalog.Contract` | Reference-graph test (extends VT-S-01) |
| VT-F-05 | No project writes to or modifies the universal `vc.Ifx` package or its source; the package is consumed from the pinned feed only | Package-lock and source-tree check (CEO constraint, 2026-12-13) |

### 12.2 UI cycle (UI-AC-01 to UI-AC-12)

| Acceptance | Test design | Level |
| --- | --- | --- |
| UI-AC-01, UI-AC-02, UI-AC-09 | Deck, theme and art selection: every card, board and piece resolves an asset in each theme; manifest and file set agree (52 faces and a back per deck; boards and pieces per game); rank, suit and accessible names are unchanged by a deck or theme change; light, dark and high-contrast render without clipping (screenshot checks on both clients) | Component and visual |
| UI-AC-03 | Every catalog tile and command has an icon and an accessible name equal to the label | Component |
| UI-AC-04, UI-AC-05 | Solitaire select, drag and select-target moves give the same result; legal targets equal the engine view; an illegal drop shows the engine reason; reduced motion skips animation with an identical final state | Component and scripted UI |
| UI-AC-06 | Gin Rummy hand and Five-Card Stud deal use the selected deck and selection pattern; outcomes match the engine | Scripted UI |
| UI-AC-07, UI-AC-08 | Keyboard-only and screen-reader scripts for every game; MAUI and Blazor parity harness extended to deck, theme, help text and coach-mark state | Parity harness |
| UI-AC-10 | Help opens from the tile and from inside each game; the rules text equals the Catalog text and states the rules in the game's requirements (reviewer checklist per game) | Component and review |
| UI-AC-11 | First-play prompt appears once, coach marks skip and replay, preference persists, state is not game state | Component |
| UI-AC-12 | Help and coach marks reachable by keyboard and announced in reading order; no animation under reduced motion; identical rules text on both clients | Accessibility and parity |

Asset provenance: a check that each vendored art set has a provenance record naming it AI-generated (ChatGPT, 2026-12-13).

### 12.3 Backgammon (later phase; BG-AC-01 to BG-AC-11)

Designed when the phase starts, with these fixed commitments: engine tests with fixed dice through the randomness capability for BG-AC-02 to 08; Engine property tests for forced-play, bar entry, bear-off and gammon and backgammon detection; doubling-cube transition tests for BG-AC-10 and 11; parity scenario BG-AC-09 and help and art checks as in 12.2. Test IDs are assigned then.