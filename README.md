---
title: vc.App.Gamer
address: gamer/overview
status: draft
version: 0.1.3
tags: [gamer, framework]
---

# vc.App.Gamer

[![Repository validation](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/validate.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/validate.yml)
[![Framework adoption](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/framework.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.App.Gamer/actions/workflows/framework.yml)

Gamer demonstrates how [vc.Framework](https://github.com/visionarycoder/vc.Framework) carries rule-based game requirements through design, implementation and independent verification. The planned clients are .NET MAUI and Blazor, with Aspire coordinating local development.

## Current state

The repository contains the framework configuration and the [Tic-Tac-Toe proposal](docs/business/requirements/tic-tac-toe.md). It has no playable client yet. The agreed sequence is Tic-Tac-Toe, Checkers, Solitaire, Gin Rummy, Five-Card Stud and Chess.

Follow the ninth-move example in the proposal. Journey TTT-UC-003 requires a result. Rules TTT-BR-003 and TTT-BR-004 give a winning line precedence over a draw. Scenario AC-08 specifies the moves and expected outcome. The [design index](docs/design/README.md) will link the approved interactions and independent evidence when available.

## Prepare a local development host

The [development assessment](docs/plan/development-readiness.md) blocks dispatch. Keep the local application deployment and user acceptance separate. With Git, Python 3.10+, PowerShell 7.3+, .NET 8 runtime and the adopted Ifx SDK installed, open PowerShell in the Gamer checkout and run the following command.

~~~powershell
pwsh -NoProfile -File .\tools\Initialize-AgentHost.ps1
~~~

The script uses the checkout containing it as the suite root. It prepares separate pinned sources under the current account's local application data directory, builds the adapter and runs isolated checks. It prints the paths for the operator inventory. It leaves existing developer checkouts alone and creates no active grant.

Before provisioning, reconcile any existing host. Use a protected operator account and a private `VC_RUNTIME_HOME` outside all checkouts. Follow the [launch procedure](https://github.com/visionarycoder/vc.Agentic/blob/ad5ee078905b620d1c393a2c1c4917482a474cff/runtime/service.md#launch) for a verified launch inventory and distinct identities. Use the printed fields with the adopted revision as the harness revision for this setup. Run the same script with `-Provision` only under the authorized CEO credential. Provisioning initializes a stopped host. Keep grants, tokens, databases and traces out of Git. Resolve qualification blockers before dispatch.

## Verify this checkout

Check out [vc.Framework at the adopted revision](https://github.com/visionarycoder/vc.Framework/tree/d94a5502d02aca0c01cce7fea70b9feeed42e44d) next to Gamer. From the Gamer root, validate with Python 3.10 or later.

~~~powershell
git -C ../vc.Framework checkout --detach d94a5502d02aca0c01cce7fea70b9feeed42e44d
python ../vc.Framework/tools/framework.py validate --suite . --json
~~~

For host qualification, follow the [source build](https://github.com/visionarycoder/vc.Framework/blob/d94a5502d02aca0c01cce7fea70b9feeed42e44d/docs/distribution.md) and [exercise procedure](https://github.com/visionarycoder/vc.Framework/blob/d94a5502d02aca0c01cce7fea70b9feeed42e44d/docs/operations.md#qualify-an-installation). No Framework tool package or private Ifx feed is needed.

The [suite configuration](framework.json) identifies Gamer. The [lock](framework-lock.json) pins Governance, Agentic and Ifx. The [intake index](docs/business/intake.json) records source digests. CI checks adoption and Markdown hygiene. Read [work status](docs/plan/status.md) before requesting assignments. Live deployment and independent qualification remain pending.
