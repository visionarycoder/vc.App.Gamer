---
title: Gamer ontology
address: suite/business/ontology
owner: agent/po
status: draft
version: 0.7.0
last_updated: 2026-12-13
tags: [gamer, ontology, business]
---

# Gamer ontology

Draft PO extraction of nouns, verbs and rules from the seven requirement documents indexed in [intake.json](intake.json). Nothing here is approved until the CEO approves it (see Approval): the PO records approval per entry and the CEO confirms product direction. Entry addresses follow `ontology/<domain>/<term>`. Domains: `backgammon` (new, 2026-12-13), `shell`, `game` (business vocabulary common to all games), `cards` (business vocabulary common to the card games), `tic-tac-toe`, `checkers`, `chess`, `solitaire`, `gin-rummy`, `five-card-stud`. A source `@1` is the draft revision whose digest is recorded in intake.json. Every entry is revision 1; entries changed by the 0.3.0 resolutions remain revision 1 until approval, when the approved digest is recorded. Each requirement ID cited is in the named document. This revision supersedes 0.1.0, whose shell and shared terms are retained and re-addressed below.

Revision 0.7.0 (2026-12-13) adds the `backgammon` domain (Backgammon requirements), and the shell terms for presentation and for rules and how-to-play help (UI requirements UI-IN-001 to 005, UI-FR-006). Business meaning only: no component, package or art-format wording. No CEO ruling changed; the new entries are PO proposed from the CEO inputs of 2026-12-13. Revision 0.6.0 (2026-12-08) follows the Governance a829ee5 rule that the ontology records business meaning only: the entry `ontology/shell/component-ownership` no longer states Ifx layering or placement (moved to the system design), and `game/rules-engine` loses its interface wording. No CEO ruling changed. Revision 0.5.0 (2026-12-07) applies the CEO rulings on Ifx: global interfaces are allowed but business objects are not; there are two Ifx layers (universal `vc.Ifx` consumed, plus a restricted suite-local Ifx with null provider defaults only); every data store is a Resource Access component; the term `ontology/shell/component-ownership` is redefined and `ontology/game/rules-engine` is reworded (one generic session component). Revision 0.4.0 (2026-12-07) applies the CEO ruling on component ownership: shared business vocabulary is not shared code. Each component owns its own contracts and objects, so the shell entry `ontology/shell/suite-local-ifx` is removed and replaced by `ontology/shell/component-ownership`, and the entries `shell/game`, `shell/result`, `shell/client`, `game/rules-engine` and the OQ-04, OQ-06 and OQ-15 resolutions are reworded accordingly. Revision 0.3.1 (2026-12-07) replaces the Solitaire unlimited recycling (OQ-16) with the CEO's three-pass limit. Revision 0.3.0 (2026-12-07) records the CEO's decisions and PO proposals for every open question. The CEO acts as Scribe for this repository (waiver in [[status|status]]).

**Approval:** CEO approval of this ontology (draft to approved) is a separate step and is pending. CEO: ______ Date: ______

# Resolutions

Status values: **CEO decided** (decision of 2026-12-07 recorded by the PO) and **PO proposed** (the simplest defensible resolution, awaiting CEO confirmation with the approval below). Entries in this document apply these resolutions. Wording in the original requirement documents is preserved unchanged and read together with this table.

## CEO decisions (2026-12-07)

| ID | Status | Decision |
| --- | --- | --- |
| OQ-01 | CEO decided | An abandoned session is discarded when the player leaves to the catalog. |
| OQ-02 | CEO decided | No state persists across restarts or interruption. Offline operation is not a requirement. |
| OQ-08 | CEO decided | Gin Rummy shows a hand-over screen between turns: the incoming player confirms before their hand is revealed and the outgoing hand is hidden. |
| OQ-10 | CEO decided | Checkers is American draughts: men move forward only. A draw follows 40 consecutive king-only moves by each side (no capture, no man move). |
| OQ-14 | CEO decided | Chess promotion is automatic to a queen. There is no underpromotion. |
| OQ-16 | CEO decided | Solitaire: draw-one, Kings only on an empty tableau pile, waste-to-tableau and foundation-to-tableau moves allowed. **Later CEO decision (2026-12-07) replaces unlimited recycling:** the stock may be run through 3 times (3 passes or loops); the initial stock run is pass 1; the waste is turned over to recreate the stock after pass 1 and after pass 2; after the 3rd pass is exhausted no further recycle is allowed, and the game ends as stuck (lost) when no legal move remains. PO interpretation, CEO to confirm: turning over keeps the waste in reverse order without shuffling and happens when a stock draw is attempted on an empty stock, a pass ends when the stock is exhausted, and a draw from a non-empty stock is a legal move. |
| OQ-17 | CEO decided | Gin Rummy: the non-dealer plays first; an empty stock ends the hand as a draw (no score); a player may not draw the card they just discarded. |
| OQ-18 | CEO decided | Gin Rummy scoring: gin bonus 25, undercut bonus 25, a knock wins the deadwood difference; the game is played to 100; no layoff. |
| OQ-19 | CEO decided | Keep the name Five-Card Stud. Five face-up cards each, no betting, no pot. Equal best hands tie. |

## PO proposed resolutions

| ID | Status | Proposed resolution | Owner |
| --- | --- | --- | --- |
| OQ-03 | PO proposed | Category is a label carried by the game contract and used only for catalog grouping; it has no behavior. Board: Tic-Tac-Toe, Checkers. Card: the three card games. Strategy: Chess. | PO |
| OQ-04 | PO proposed | The result vocabulary is an outcome kind (win, draw, stuck) with the winning player role when the kind is win, plus a game-specific reason and detail. Each game engine and each session component expresses this vocabulary in its own object and translates at its boundary; no result type is shared across components. Solitaire win and stuck have no side. A Gin Rummy hand ends as a win or a draw and the game ends as a win. A Five-Card Stud tie is a draw. | PO |
| OQ-05 | PO proposed | The shell document governs GAM-TR-001 to GAM-TR-003 (every shipped game, both clients). Tic-Tac-Toe acceptance IDs AC-01 to AC-15 are aliased TTT-AC-01 to TTT-AC-15; the TTT document's narrower wording is its first increment. | PO |
| OQ-06 | PO proposed | "Identical presentation" means identical session view content (cells, piles, hands, deck counts, turn, result, rejection reasons) as published by each game's session component, rendered by each client, not identical pixels. | PO |
| OQ-07 | PO proposed | Shuffling uses an injectable shuffle source. Production is random. Tests inject a seed or a fixture deck. The same injected deck yields identical results on both clients. | PO and TA |
| OQ-09 | PO proposed | Piece is the shared Checkers noun for a man or a king. | PO |
| OQ-11 | PO proposed | A man that reaches the far row during a capture is crowned and the turn ends (American draughts); it does not continue the chain as a king. | SA |
| OQ-12 | PO proposed | Fifty-move rule: 50 consecutive moves by each side (100 half-moves) with no capture and no pawn move. A move is one player's turn. | PO |
| OQ-13 | PO proposed | Position identity for repetition is piece placement, side to move, castling rights and en passant availability. Insufficient material is exactly king versus king and king plus one minor piece versus king. Draws are automatic; no claim is needed. | TA and PO |
| OQ-15 | PO proposed | One square-coordinate notion in the business vocabulary (column letter, row number); each game engine owns its own square object and orientation: Tic-Tac-Toe keeps columns A to C with row 1 at the top; Chess keeps files A to H and ranks 1 to 8 with White at rank 1; Checkers names squares on the same A to H and 1 to 8 grid with Red on rows 1 to 3. | AA and PO |
| OQ-20 | PO proposed | Every game meets the WCAG 2.2 AA intent for keyboard operation, screen-reader names for every cell, piece and card, and a non-color cue: letters for marks, piece-type and side text, rank and suit names or symbols. | PO |

# Original open questions

Conflicts, ambiguities and unknowns found while extracting terms, retained as raised. Each is answered in Resolutions above. No answer was assumed when they were raised; entries below now apply the resolutions. Owners are those the source documents name, or the PO where a source names none.

| ID | Question | Owner | Affected IDs |
| --- | --- | --- | --- |
| OQ-01 | Does an abandoned session survive leaving to the catalog, or is it discarded? | CEO and PO | SHELL-FR-004, SHELL-AC-04, TTT-BR-005 |
| OQ-02 | Do results, settings or any state persist across restarts or interruption? Is offline operation required? | CEO and PO | SHELL-FR-004, TTT decisions (resilience and data), Outside the current proposal |
| OQ-03 | Category membership: Chess is the only Strategy game while Checkers is Board. What distinguishes Board from Strategy? | PO | GAM-SH-001, SHELL-FR-001, CHS, CHK |
| OQ-04 | Result vocabulary: the shell Result is a side win, draw or game-specific terminal state. Solitaire has win or stuck (no side), Gin Rummy has hand and game results, Five-Card Stud has win, tie or split. Which terminal states are in the shell contract? | PO | SHELL-FR-003, SOL-BR-007, GIN-BR-005, GIN-BR-006, FCS-BR-003 |
| OQ-05 | Requirement identity: Tic-Tac-Toe acceptance IDs are unprefixed (AC-01 to AC-15) and TTT redefines GAM-TR-001 to GAM-TR-003 with acceptance AC-01 to AC-15 while the shell document maps them to SHELL-AC-06 to SHELL-AC-08. TTT limits both clients to its own game; the shell requires every shipped game. Which definition governs? | PO | GAM-TR-001, GAM-TR-002, GAM-TR-003, AC-01 to AC-15 |
| OQ-06 | SHELL-AC-07 compares cell and board contents; how does identical presentation apply to piles, hands and decks? | PO | SHELL-AC-07, SOL-AC-07, GIN-AC-07, FCS-AC-05 |
| OQ-07 | Shuffle determinism: card acceptance requires identical results on both clients, but no source says whether decks are seeded, fixture-injected or random. | PO and TA | FCS-AC-05, GIN-AC-07, SOL-AC-07, FCS-BR-001, SOL-BR-001 |
| OQ-08 | Hidden information: Gin Rummy hands are private in play but both players share one device. How are hands shown? Stud avoids this by showing all cards (FCS-BR-001). | CEO and PO | GIN-BR-001, GIN-AC-07, FCS-BR-001 |
| OQ-09 | Checkers piece naming: the rules say man and king; shell and brief use piece. Is Piece the shared noun for both? | PO | CHK-BR-001 to CHK-BR-006 |
| OQ-10 | Checkers draw counter: "40 consecutive moves by each side" (CHK-BR-006) versus "40 move pairs" (CHK-AC-07). Any man move counts as advancement, so the counter can run only with king moves. Confirm the semantics. | PO | CHK-BR-006, CHK-AC-07 |
| OQ-11 | Checkers crowning chain: does a man that is crowned mid-capture continue as a king? The source defers to the design record. | SA | CHK-BR-005 |
| OQ-12 | Chess fifty-move rule: "50 moves by each side" versus the conventional unit; what counts as a move? | PO | CHS-BR-007, CHS-AC-06 |
| OQ-13 | Chess position identity for threefold repetition (castling and en passant rights) and the full insufficient-material set; the source lists only king versus king and king plus minor versus king. Are draws automatic or claimed? | TA and PO | CHS-BR-007, CHS-AC-06 |
| OQ-14 | Chess promotion: automatic queen for the MVP; are underpromotion choices excluded? | CEO | CHS-BR-006, CHS-AC-06 |
| OQ-15 | Coordinates: Tic-Tac-Toe uses columns A to C with row 1 at the top; Chess names A to H and 1 to 8; Checkers names none. Is one coordinate system shared or per game? | AA and PO | TTT-BR-001, CHS decisions, CHK-BR-001 |
| OQ-16 | Solitaire recycling: SOL-BR-002 text is garbled ("no redealcycle limit") and the engine documents its choice; is recycling limited? Stuck detection depends on the answer. Draw count and empty-pile contents await confirmation. Moves from the waste or a foundation to the tableau are not stated. | CEO and PO | SOL-BR-001, SOL-BR-002, SOL-BR-004, SOL-BR-007, SOL-AC-02, SOL-AC-06 |
| OQ-17 | Gin Rummy deal: the discard pile is seeded from the stock (GIN-BR-001) yet GIN-AC-01 expects a stock of 32. Who plays first, what happens when the stock is empty, and may a player draw their own discard (GIN-AC-02, GIN-AC-03)? | PO | GIN-BR-001, GIN-AC-01, GIN-AC-02, GIN-AC-03 |
| OQ-18 | Gin Rummy scoring: win, gin bonus and undercut values, and the target score (100 or 250), are undecided. GIN-BR-005 ends with an unresolved value. Layoff of cards onto the knocker's melds is unaddressed while exposed melds are out of scope. Does a hand result differ from a game result? | CEO | GIN-BR-005, GIN-BR-006, GIN-BR-007, GIN-AC-06 |
| OQ-19 | Five-Card Stud naming and scope: stud uses hole and up cards, betting rounds, antes and a pot. The MVP deals five face-up cards, has no betting (FCS-BR-004) and yet refers to splitting a pot (FCS-BR-003). Is the MVP still called Stud? What is the tie behavior without a pot? | CEO and PO | FCS-BR-001, FCS-BR-003, FCS-BR-004, FCS-AC-04 |
| OQ-20 | Accessibility targets and non-color distinction for suits, Red and Black pieces and X and O across games. | PO | SHELL-FR-005, TTT-BR-008, SHELL-AC-05 |

# Entries

## ontology/shell/shell
Revision: 1
Kind: noun
Definition: The application that hosts the game catalog and runs game sessions. It never decides move legality or outcomes.
Source: gamer/business/shell/requirements@1 GAM-SH-001, SHELL-FR-002
## ontology/shell/catalog
Revision: 1
Kind: noun
Definition: The shell's listing of games with their categories. Unavailable games are shown as unavailable, never silently missing.
Source: gamer/business/shell/requirements@1 SHELL-FR-001
## ontology/shell/category
Revision: 1
Kind: noun
Definition: Classification of a game as board, card or strategy. The game contract carries it; a game belongs to exactly one category. Catalog placement is Board: Tic-Tac-Toe, Checkers, Backgammon (PO proposed, 2026-12-13); Card: Solitaire, Gin Rummy, Five-Card Stud; Strategy: Chess. See OQ-03.
Source: gamer/business/shell/requirements@1 GAM-SH-001, Game catalog
## ontology/shell/game
Revision: 1
Kind: noun
Definition: A playable rule set with a stable key, owned by its own rules engine, session component and client screens. Adding a game needs its own rules engine, session component, catalog entry and client presentation, and changes no other game's rules or contracts.
Source: gamer/business/shell/requirements@1 SHELL-FR-001, SHELL-FR-002, Game catalog
## ontology/shell/session
Revision: 1
Kind: noun
Definition: One running instance of a game governed by its rules engine from start to result. A new session has no inherited state. A session never survives leaving to the catalog and never persists across restarts (OQ-01, OQ-02, CEO decided).
Source: gamer/business/shell/requirements@1 SHELL-FR-002, SHELL-AC-03, SHELL-FR-004
## ontology/shell/start-session
Revision: 1
Kind: verb
Definition: A player selects a game from the catalog and the shell opens a fresh session under that game's rules.
Source: gamer/business/shell/requirements@1 SHELL-FR-001, SHELL-AC-01
## ontology/shell/leave-session
Revision: 1
Kind: verb
Definition: A player leaves a game and returns to the catalog. The abandoned session is discarded with no result recorded (OQ-01, CEO decided).
Source: gamer/business/shell/requirements@1 SHELL-FR-004
## ontology/shell/result
Revision: 1
Kind: noun
Definition: The outcome a rules engine reports for a finished session. The shell displays it unchanged and cannot alter, invent or hide it. The vocabulary is an outcome kind (win, draw, stuck), the winning player role when a win, and a game-specific reason (OQ-04, PO proposed). Each component owns its own result object.
Source: gamer/business/shell/requirements@1 SHELL-FR-003
## ontology/shell/client
Revision: 1
Kind: noun
Definition: A presentation surface, either the .NET MAUI client or the Blazor web client. Both clients use the same game rules engines through the game session components and neither decides rules independently.
Source: gamer/business/shell/requirements@1 GAM-TR-001, GAM-TR-002
## ontology/shell/aspire-apphost
Revision: 1
Kind: noun
Definition: The orchestration host that coordinates the local development environment, including the web app and backing services.
Source: gamer/business/shell/requirements@1 GAM-TR-003
## ontology/shell/component-ownership
Revision: 1
Kind: rule
Definition: Every component of this suite owns its own domain objects and the contract that carries them, published with that component; a consumer depends only on the owner's published contract. Business duplication across components is accepted over coupling. Every data store of the suite is held by a data-access component, in memory by default. Business information (suits, colors, ranks, values, rules, outcomes, results) is never held in shared infrastructure. Where the placement of contracts, infrastructure layers and projects is decided, it is recorded in the [[system-design|system design]] (5.0 and 5.7), not in this ontology; the earlier detailed Ifx wording of 0.5.0 was moved there as Governance `product-owner` and `ontology` method require business meaning only.
Source: gamer/business/shell/requirements@1 GAM-SH-003; CEO rulings of 2026-12-07
## ontology/game/rules-engine
Revision: 1
Kind: noun
Definition: The component that owns one game's invariants: legality, turn order and terminal states, with its own contract and its own objects. Pure: no UI, clock or storage. Each game has exactly one, and engines do not share business contracts or objects. One session component may drive every engine; how it does so is decided in the system design.
Source: gamer/business/shell/requirements@1 SHELL-FR-002, GAM-TR-002
## ontology/game/player
Revision: 1
Kind: noun
Definition: A participant role identified by role and never by person. Roles are X and O, Red and Black, White and Black, or the two unnamed players of Gin Rummy and Five-Card Stud; Solitaire has one player. Local shared-device play needs no account.
Source: gamer/business/tic-tac-toe/requirements@1 Proposed scope, gamer/business/gin-rummy/requirements@1, gamer/business/solitaire/requirements@1
## ontology/game/turn
Revision: 1
Kind: noun
Definition: The opportunity to play. A rejected attempt consumes neither a turn nor board state. Passes exactly once after a legal non-terminal move.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-002, TTT-BR-006
## ontology/game/move
Revision: 1
Kind: noun
Definition: An accepted placement or action that changes game state exactly as the rules engine defines.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-006, gamer/business/checkers/requirements@1 CHK-BR-006
## ontology/game/reject-move
Revision: 1
Kind: verb
Definition: Refuse an attempt with an explained reason. A rejection preserves board, turn and result. Reasons are game-specific: for example no active game, wrong side, illegal destination.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-006, gamer/business/checkers/requirements@1 CHK-BR-007, gamer/business/chess/requirements@1 CHS-BR-008, gamer/business/solitaire/requirements@1 SOL-BR-006
## ontology/game/draw
Revision: 1
Kind: noun
Definition: A terminal result in which no side wins. Triggers are game-specific: Tic-Tac-Toe full board, Checkers king-only counter, Chess stalemate and the other listed draws, Gin Rummy empty stock, Five-Card Stud identical hands.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-004, gamer/business/checkers/requirements@1 CHK-BR-006, gamer/business/chess/requirements@1 CHS-BR-007
## ontology/game/new-game
Revision: 1
Kind: verb
Definition: Start a fresh game or deal. Allowed only before play or after a result. Tic-Tac-Toe forbids it during an active game; Solitaire and Five-Card Stud offer it after a result or when stuck.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-005, gamer/business/solitaire/requirements@1 SOL-BR-007, gamer/business/five-card-stud/requirements@1 FCS-BR-005
## ontology/cards/card
Revision: 1
Kind: noun
Definition: One of 52 cards of a standard deck, identified by rank and suit. No card is dealt twice.
Source: gamer/business/solitaire/requirements@1 SOL-BR-001, gamer/business/five-card-stud/requirements@1 FCS-AC-01
## ontology/cards/rank
Revision: 1
Kind: noun
Definition: Ace through King. Ace is low only in Solitaire foundations and Gin Rummy runs; in Five-Card Stud it plays high or low only in A-2-3-4-5.
Source: gamer/business/solitaire/requirements@1 SOL-BR-005, gamer/business/gin-rummy/requirements@1 GIN-BR-003, gamer/business/five-card-stud/requirements@1 FCS-BR-002
## ontology/cards/suit
Revision: 1
Kind: noun
Definition: One of four suits. Each suit has a color, red or black. Suits do not rank against each other in any source.
Source: gamer/business/solitaire/requirements@1 SOL-BR-003, SOL-BR-005
## ontology/cards/deck
Revision: 1
Kind: noun
Definition: The shuffled 52-card set from which a deal is made. Shuffling uses an injectable shuffle source: random in production, seeded or fixture in tests (OQ-07, PO proposed).
Source: gamer/business/five-card-stud/requirements@1 FCS-BR-001, gamer/business/gin-rummy/requirements@1 GIN-BR-001
## ontology/cards/hand
Revision: 1
Kind: noun
Definition: The cards a player holds: exactly 10 in Gin Rummy, exactly 5 in Five-Card Stud.
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-001, gamer/business/five-card-stud/requirements@1 FCS-BR-001
## ontology/cards/stock
Revision: 1
Kind: noun
Definition: The face-down pile from which cards are drawn. Solitaire: 24 cards after the deal. Gin Rummy: the remaining 31 cards after the deal and the first discard (OQ-17); an empty stock ends the hand as a draw.
Source: gamer/business/solitaire/requirements@1 SOL-BR-001, gamer/business/gin-rummy/requirements@1 GIN-BR-001
## ontology/cards/draw-card
Revision: 1
Kind: verb
Definition: Take a card from the stock. Solitaire turns one card to the waste (draw-one). Gin Rummy draws exactly one card from the stock top or discard top per turn, never the card the same player just discarded.
Source: gamer/business/solitaire/requirements@1 SOL-BR-001, gamer/business/gin-rummy/requirements@1 GIN-BR-002
## ontology/checkers/board
Revision: 1
Kind: noun
Definition: An 8 by 8 board of which play uses the 32 dark squares.
Source: gamer/business/checkers/requirements@1 CHK-BR-001
## ontology/checkers/man
Revision: 1
Kind: noun
Definition: An uncrowned piece. Each side starts with 12 on the dark squares of its first three rows. Moves one square diagonally forward to an empty dark square; never backward.
Source: gamer/business/checkers/requirements@1 CHK-BR-001, CHK-BR-002
## ontology/checkers/king
Revision: 1
Kind: noun
Definition: A crowned man. Moves and captures one square diagonally in any direction. Flying kings are out of scope.
Source: gamer/business/checkers/requirements@1 CHK-BR-005
## ontology/checkers/piece
Revision: 1
Kind: noun
Definition: A man or a king belonging to Red or Black. Red moves first. The sources use "man" for the starting pieces; Piece is the shared noun for both (OQ-09, PO proposed).
Source: gamer/business/checkers/requirements@1 CHK-BR-001, CHK-BR-007
## ontology/checkers/capture
Revision: 1
Kind: verb
Definition: Jump an adjacent opposing piece diagonally to the empty square immediately beyond it, removing the jumped piece. Mandatory: when any capture exists only capture moves are legal.
Source: gamer/business/checkers/requirements@1 CHK-BR-003
## ontology/checkers/capture-chain
Revision: 1
Kind: rule
Definition: After a capture, if the same piece can capture again the chain must continue in the same turn. It ends when no capture exists, and the turn passes once. A man crowned mid-chain ends the turn (OQ-11, PO proposed).
Source: gamer/business/checkers/requirements@1 CHK-BR-004, CHK-BR-005, CHK-AC-04
## ontology/checkers/crown
Revision: 1
Kind: verb
Definition: A man reaching the far row becomes a king.
Source: gamer/business/checkers/requirements@1 CHK-BR-005, CHK-AC-05
## ontology/checkers/result
Revision: 1
Kind: rule
Definition: A side wins when the opponent has no pieces or no legal move. A draw follows 40 consecutive king-only moves by each side (no capture, no man move); the counter resets on a capture or any man move (OQ-10, CEO decided). Further moves are rejected after a result.
Source: gamer/business/checkers/requirements@1 CHK-BR-006, CHK-AC-06, CHK-AC-07
## ontology/chess/board
Revision: 1
Kind: noun
Definition: An 8 by 8 board with files A to H and ranks 1 to 8 as named in the decisions table. White starts on ranks 1 and 2, Black on ranks 7 and 8, 16 pieces each. White moves first.
Source: gamer/business/chess/requirements@1 CHS-BR-001
## ontology/chess/piece
Revision: 1
Kind: noun
Definition: Pawn, knight, bishop, rook, queen or king, moving as standard chess rules define. The knight jumps; the pawn moves forward, two from the start, and captures diagonally.
Source: gamer/business/chess/requirements@1 CHS-BR-002
## ontology/chess/check
Revision: 1
Kind: noun
Definition: A king under attack. A move is legal only if it neither leaves nor places the mover's king in check.
Source: gamer/business/chess/requirements@1 CHS-BR-003
## ontology/chess/checkmate
Revision: 1
Kind: noun
Definition: Check with no legal move. The game ends with a loss for the checkmated side and further moves are rejected.
Source: gamer/business/chess/requirements@1 CHS-BR-003, CHS-AC-03
## ontology/chess/stalemate
Revision: 1
Kind: noun
Definition: No legal move while not in check. A draw.
Source: gamer/business/chess/requirements@1 CHS-BR-003, CHS-BR-007
## ontology/chess/castling
Revision: 1
Kind: verb
Definition: The king moves two squares toward a rook, which also moves. Requires neither piece has moved, no pieces between them, the king not in check, and the king neither passing through nor landing on an attacked square.
Source: gamer/business/chess/requirements@1 CHS-BR-004, CHS-AC-04
## ontology/chess/en-passant
Revision: 1
Kind: verb
Definition: A pawn that has just moved two squares may be captured by an adjacent enemy pawn as if it had moved one, only on the immediately following move.
Source: gamer/business/chess/requirements@1 CHS-BR-005, CHS-AC-05
## ontology/chess/promotion
Revision: 1
Kind: verb
Definition: A pawn reaching the last rank promotes; promotion is automatic to a queen with no underpromotion (OQ-14, CEO decided).
Source: gamer/business/chess/requirements@1 CHS-BR-006
## ontology/chess/draw-conditions
Revision: 1
Kind: rule
Definition: Draws are stalemate, the fifty-move rule (50 moves by each side, 100 half-moves, with no capture or pawn move), threefold repetition (placement, side to move, castling rights, en passant availability) and insufficient material (king versus king, king plus one minor versus king). Draws are automatic (OQ-12, OQ-13, PO proposed).
Source: gamer/business/chess/requirements@1 CHS-BR-007, CHS-AC-06
## ontology/chess/perft
Revision: 1
Kind: noun
Definition: Move-generation node counts from the start position, expected 20, 400, 8902, 197281 at depths 1 to 4 and 4865609 at depth 5 if the test budget allows. A verification measure, not player-facing.
Source: gamer/business/chess/requirements@1 CHS-AC-02
## ontology/tic-tac-toe/mark
Revision: 1
Kind: noun
Definition: X or O. Each player has exactly one distinct mark per game and a mark records ownership of a cell. X moves first.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-002, Proposed terminology
## ontology/tic-tac-toe/board
Revision: 1
Kind: noun
Definition: Three rows and three columns. Columns A, B, C run left to right and rows 1, 2, 3 top to bottom; A1 is the upper left cell. Coordinates are independent of the client.
Source: gamer/business/tic-tac-toe/requirements@1 Business rules, Proposed terminology
## ontology/tic-tac-toe/cell
Revision: 1
Kind: noun
Definition: One intersection of the board, empty or holding one mark. A mark is never replaced or moved.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-001
## ontology/tic-tac-toe/place-mark
Revision: 1
Kind: verb
Definition: Put the active mark in an empty cell. Rejection reasons are checked in order: no active game, wrong mark, invalid coordinate, occupied cell. Changes exactly the chosen cell.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-001, TTT-BR-006, State transitions
## ontology/tic-tac-toe/winning-line
Revision: 1
Kind: noun
Definition: Three cells in one row, column or main diagonal bearing the same mark; there are eight. A move completing several lines yields one win and all lines are shown.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-003, TTT-BR-007
## ontology/tic-tac-toe/result
Revision: 1
Kind: rule
Definition: Win for X, win for O or draw. Victory is evaluated before draw; a draw needs nine occupied cells and no win. A win ends play even with empty cells; a finished game has no active player. Reachable positions have equal mark counts or one extra X.
Source: gamer/business/tic-tac-toe/requirements@1 TTT-BR-003, TTT-BR-004, State transitions
## ontology/solitaire/tableau
Revision: 1
Kind: noun
Definition: Seven piles holding 1 to 7 cards at the deal, only the top card face up. A pile builds down by one in alternating colors; face-up descending alternating runs move as a unit. An empty pile accepts only a King or King run. A top card may also come from the waste or a foundation (OQ-16, CEO decided).
Source: gamer/business/solitaire/requirements@1 SOL-BR-001, SOL-BR-003, SOL-BR-004
## ontology/solitaire/foundation
Revision: 1
Kind: noun
Definition: One of four piles building up by one in the same suit from an Ace. A face-up Ace may go to an empty foundation.
Source: gamer/business/solitaire/requirements@1 SOL-BR-005, SOL-AC-04
## ontology/solitaire/waste
Revision: 1
Kind: noun
Definition: The pile receiving cards drawn one at a time from the stock. When the stock is exhausted the waste is turned over to recreate the stock after pass 1 and after pass 2; the initial stock run is pass 1 and a third pass is the last. After the 3rd pass is exhausted no further recycle is allowed (OQ-16, CEO decided; pass counting PO interpretation, CEO to confirm).
Source: gamer/business/solitaire/requirements@1 SOL-BR-001, SOL-BR-002
## ontology/solitaire/result
Revision: 1
Kind: rule
Definition: Won when all 52 cards rest on the four foundations. Stuck (lost) when no legal move remains: a legal move is a tableau or foundation move, a draw from a non-empty stock, or a recycle while fewer than 3 passes are used. Once the 3rd pass is exhausted only tableau and foundation moves count, so stuck can occur (OQ-16, CEO decided, PO interpretation, CEO to confirm); the player may start a new deal. Undo is out of scope.
Source: gamer/business/solitaire/requirements@1 SOL-BR-007, SOL-AC-06
## ontology/gin-rummy/meld
Revision: 1
Kind: noun
Definition: A set (three or four cards of one rank) or a run (three or more consecutive cards of one suit). Ace is low only; A-2-3 does not wrap.
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-003
## ontology/gin-rummy/deadwood
Revision: 1
Kind: noun
Definition: The point total of cards in a player's hand not in any meld, using each player's best meld arrangement. Ace is 1, cards 2 to 10 their pip value, Jack, Queen and King 10. The source word "count" is read as this total because knocking at 10 or fewer and the deadwood difference need points (PO proposed).
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-004, GIN-AC-04
## ontology/gin-rummy/discard-pile
Revision: 1
Kind: noun
Definition: The pile of discards; its top card may be drawn, except by the player who just discarded it. It starts with one card turned from the stock after the deal, so the stock holds 31; GIN-AC-01's 32 counts the cards undealt before that turn-up (OQ-17, PO proposed reading).
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-001, GIN-BR-002
## ontology/gin-rummy/turn-sequence
Revision: 1
Kind: rule
Definition: A turn is exactly one draw (stock top or discard top, never the card that player just discarded) followed by exactly one discard. The non-dealer takes the first turn of each hand. Between turns a hand-over screen hides both hands until the incoming player confirms (OQ-08, OQ-17, CEO decided). The hand ends as a draw, with no score, when the stock is empty.
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-002
## ontology/gin-rummy/knock
Revision: 1
Kind: verb
Definition: End the hand when deadwood is 10 or fewer; rejected otherwise. The knocker scores the deadwood difference when the opponent's deadwood is higher. The opponent does not lay off cards onto the knocker's melds (OQ-18, CEO decided).
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-004, GIN-BR-005, GIN-AC-05
## ontology/gin-rummy/gin
Revision: 1
Kind: verb
Definition: Declare a hand whose whole content forms melds, deadwood 0. The gin bonus is 25, added to the opponent's deadwood as the score (PO proposed reading of OQ-18, CEO decided bonus value).
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-004, GIN-AC-06
## ontology/gin-rummy/undercut
Revision: 1
Kind: noun
Definition: The opponent's deadwood is strictly less than the knocker's after a knock. The opponent then scores the undercut bonus 25 plus the deadwood difference; the knocker scores nothing (OQ-18, CEO decided bonus; difference added is a PO proposed reading). Equal deadwood scores zero for both.
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-005, GIN-AC-06
## ontology/gin-rummy/target-score
Revision: 1
Kind: noun
Definition: The score at which the game ends: 100 (OQ-18, CEO decided). The first player whose cumulative score reaches 100 wins the game; a drawn hand scores nothing.
Source: gamer/business/gin-rummy/requirements@1 GIN-BR-006
## ontology/five-card-stud/deal
Revision: 1
Kind: noun
Definition: Each of two players receives exactly five cards from one shuffled deck, all face up. The game stays named Five-Card Stud. Hole cards, antes, betting rounds, folding and a pot do not exist; deal-and-showdown is the game (OQ-19, CEO decided).
Source: gamer/business/five-card-stud/requirements@1 FCS-BR-001, FCS-BR-004
## ontology/five-card-stud/hand-rank
Revision: 1
Kind: rule
Definition: Strongest first: straight flush, four of a kind, full house, flush, straight, three of a kind, two pair, one pair, high card. A straight is A-2-3-4-5 or 5-high through A-high.
Source: gamer/business/five-card-stud/requirements@1 FCS-BR-002, FCS-AC-02
## ontology/five-card-stud/showdown
Revision: 1
Kind: verb
Definition: Compare the two hands. The stronger hand wins; equal ranks compare kickers by the standard ranking. Identical best hands tie: the result is a draw with no pot to split (OQ-19, CEO decided). A new deal is then available.
Source: gamer/business/five-card-stud/requirements@1 FCS-BR-003, FCS-BR-005, FCS-AC-03, FCS-AC-04
## ontology/shell/theme
Revision: 1
Kind: noun
Definition: A named visual style of the whole application. The two offered are Heritage and Midnight. A theme changes how the application looks and never any rule, view content, result or accessible name. The player's choice is kept across restarts as a preference, not as game state.
Source: gamer/business/ui-look-and-feel/requirements@1 UI-IN-002, UI-FR-002, UI-AC-02
## ontology/shell/deck-style
Revision: 1
Kind: noun
Definition: The artwork used to draw playing cards and their backs. The two offered are Heritage and Midnight. Choosing a deck style never changes a card's rank, suit or accessible name. Distinct from the cards' own business deck (`ontology/cards/deck`).
Source: gamer/business/ui-look-and-feel/requirements@1 UI-FR-001, UI-AC-01
## ontology/shell/game-help
Revision: 1
Kind: noun
Definition: The explanation every game offers its players: a goal, how the game works (its business rules in plain language), how it is played (the actions a player takes with the screen, keyboard or touch) and tips. The rules part says what the game's rules engine enforces and never differs between clients. A game's help is available from its catalog entry and from inside the game.
Source: gamer/business/ui-look-and-feel/requirements@1 UI-IN-005, UI-FR-006, UI-AC-10
## ontology/shell/coach-marks
Revision: 1
Kind: noun
Definition: Short step-by-step tips shown over a live game board that explain how to play. A player can skip them and replay them from the game's help.
Source: gamer/business/ui-look-and-feel/requirements@1 UI-FR-006, UI-AC-11
## ontology/shell/first-play-prompt
Revision: 1
Kind: rule
Definition: The first time a player opens a game, the player is offered its help page or its coach marks once. It does not return unless the player replays it.
Source: gamer/business/ui-look-and-feel/requirements@1 UI-FR-006, UI-AC-11
## ontology/backgammon/board
Revision: 1
Kind: noun
Definition: Twenty-four points in two rows, a bar between the halves and a tray for each side where borne-off checkers are kept. Each side has 15 checkers and moves them toward its home board, the last six points on its side.
Source: gamer/business/backgammon/requirements@1 BG-BR-001
## ontology/backgammon/dice-roll
Revision: 1
Kind: verb
Definition: The side to move rolls two dice. Each die is a separate move of one checker by that many pips. Doubles are played four times. The starting side is decided by one die each, repeated on a tie. Rolls are chance outcomes, repeatable in tests.
Source: gamer/business/backgammon/requirements@1 BG-BR-002, BG-BR-008
## ontology/backgammon/blot
Revision: 1
Kind: noun
Definition: A point holding exactly one checker. A checker may land on an empty point, a point of its own colour or an opposing blot, but not on a point holding two or more opposing checkers (a blocked point).
Source: gamer/business/backgammon/requirements@1 BG-BR-003
## ontology/backgammon/hit
Revision: 1
Kind: verb
Definition: Landing on an opposing blot. The hit checker goes to the bar.
Source: gamer/business/backgammon/requirements@1 BG-BR-003, BG-AC-04
## ontology/backgammon/bar-entry
Revision: 1
Kind: rule
Definition: A side with a checker on the bar must enter it onto the opponent's home board by the die value before any other move. If it cannot enter, the turn passes.
Source: gamer/business/backgammon/requirements@1 BG-BR-004
## ontology/backgammon/forced-play
Revision: 1
Kind: rule
Definition: A side must use as many dice as it legally can. If only one die can be played, it must play the larger one when either can be played. With no legal move the turn passes and the reason is stated.
Source: gamer/business/backgammon/requirements@1 BG-BR-005, BG-AC-06
## ontology/backgammon/bear-off
Revision: 1
Kind: verb
Definition: Removing a checker from the board to the tray. Allowed only when all of the side's checkers are in its home board. An exact die removes a checker from that point; a higher die removes one from the highest occupied point only when no point is higher.
Source: gamer/business/backgammon/requirements@1 BG-BR-006, BG-AC-07
## ontology/backgammon/doubling-cube
Revision: 1
Kind: noun
Definition: A cube that starts centred at 1. The side to move may offer a double before rolling (either side while centred). The opponent takes, and then owns the cube at the doubled value (2 to 64), or drops and loses the game at the current value. Only the owner may redouble; no double after 64.
Source: gamer/business/backgammon/requirements@1 BG-BR-010, BG-AC-10, BG-AC-11
## ontology/backgammon/game-score
Revision: 1
Kind: rule
Definition: The first side to bear off all 15 checkers wins. The game is worth the cube value times 1 for a single win, 2 for a gammon (loser has borne off none) and 3 for a backgammon (loser has borne off none and has a checker on the bar or in the winner's home board). A single game, not a match.
Source: gamer/business/backgammon/requirements@1 BG-BR-007
