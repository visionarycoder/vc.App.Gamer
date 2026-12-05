---
title: vc.App.Gamer
address: gamer/overview
status: draft
version: 0.1.2
tags: [gamer, framework]
---

# vc.App.Gamer

[![Repository validation](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/validate.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/validate.yml)
[![Framework adoption](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/framework.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/framework.yml)

Gamer demonstrates how [vc.Framework](https://github.com/visionarycoder/vc.Framework) carries rule-based game requirements through design, implementation and independent verification. The planned clients are .NET MAUI and Blazor, with Aspire coordinating local development.

## Current state

The repository contains the framework configuration and the [Tic-Tac-Toe proposal](docs/business/requirements/tic-tac-toe.md). It has no playable client yet. The agreed sequence is Tic-Tac-Toe, Checkers, Solitaire, Gin Rummy, Five-Card Stud and Chess.

Follow the ninth-move example in the proposal. Journey TTT-UC-003 requires a result. Rules TTT-BR-003 and TTT-BR-004 give a winning line precedence over a draw. Scenario AC-08 specifies the moves and expected outcome. The [design index](docs/design/README.md) will link the approved interactions and independent evidence when available.

## Verify this checkout

Check out [vc.Framework at the adopted revision](https://github.com/visionarycoder/vc.Framework/tree/157b78627d2448d41902ed5ff035145ccab24c6f) next to Gamer. From the Gamer root, validate with Python 3.10 or later.

~~~powershell
git -C ../vc.Framework checkout --detach 157b78627d2448d41902ed5ff035145ccab24c6f
python ../vc.Framework/tools/framework.py validate --suite . --json
~~~

For host qualification, follow the [source build](https://github.com/visionarycoder/vc.Framework/blob/157b78627d2448d41902ed5ff035145ccab24c6f/docs/distribution.md) and [exercise procedure](https://github.com/visionarycoder/vc.Framework/blob/157b78627d2448d41902ed5ff035145ccab24c6f/docs/operations.md#qualify-an-installation). No Framework tool package or private Ifx feed is needed.

The [suite configuration](framework.json) identifies Gamer. The [lock](framework-lock.json) pins Governance, Agentic and Ifx. The [intake index](docs/business/intake.json) records source digests. CI checks adoption and Markdown hygiene. Read [work status](docs/plan/status.md) before requesting assignments. Live deployment and independent qualification remain pending.
