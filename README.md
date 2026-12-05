---
title: vc.App.Gamer
address: gamer/overview
status: draft
version: 0.1.0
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

Install the [matching Framework tool](https://github.com/visionarycoder/vc.Framework/blob/49e9d3eff329c215517eb13c0a7f47686f6991b9/docs/distribution.md) or check out that exact Framework revision alongside this repository. From the Gamer root run one of the following commands.

~~~powershell
vc framework validate --json
python ../vc.Framework/tools/framework.py validate --suite . --json
~~~

The [suite configuration](framework.json) identifies Gamer. The [lock](framework-lock.json) pins Governance, Agentic and Ifx. The [intake index](docs/business/intake.json) records source digests. CI checks adoption and Markdown hygiene. Read [work status](docs/plan/status.md) before requesting assignments. Live deployment and independent qualification remain pending.
