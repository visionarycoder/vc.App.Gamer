---
title: Third-party UI components and provenance
address: suite/design/third-party-components
owner: agent/sa
status: draft
version: 0.2.0
last_updated: 2026-12-13
tags: [gamer, design, provenance, security]
---

# Third-party UI components and provenance

Recorded at C2-1 (security review SEC conditions: pin and review the Fluent package). Versions are pinned in `Directory.Packages.props`.

| Component | Version | Source | Licence | Used by | Notes |
| --- | --- | --- | --- | --- | --- |
| `Microsoft.FluentUI.AspNetCore.Components` | 5.1.0 (latest stable at C2-1, 2026-12-13) | nuget.org, owner Microsoft | MIT | Blazor client | Theme service (light, dark, system), layout, buttons, text. Loads no remote assets. The theme choice is the only value it stores in the browser |
| `Microsoft.FluentUI.AspNetCore.Components.Icons` | 5.1.0 | nuget.org, owner Microsoft | MIT | Blazor client | Compiled icon classes; no network use |
| Fluent System Icons font `FluentSystemIcons-Regular.ttf` | `main` as downloaded 2026-12-13 | github.com/microsoft/fluentui-system-icons `fonts/` | MIT (`Resources/Fonts/FluentSystemIcons.LICENSE.txt`) | MAUI client | sha256 `8A8A6A93C3A41540FF88DFEA6E070791F4513A0E26A72753CF55B5275FD7E1DA`; registered under the alias `FluentIcons`; glyphs in `FluentIcons.cs` |

## Art assets (AI-generated, CEO-supplied)

| Asset | Where | Provenance |
| --- | --- | --- |
| Playing card decks Heritage and Midnight (52 faces and a back each, 480 x 672 PNG) and `manifest.json` (sha256 `D7711AE0E64017C07AA684E309838344E1E8119C39B50879F51D21323E46D6BC`) | Blazor `wwwroot/decks/<deck>/`; MAUI `Resources/Images/deck_<deck>_<suit>_<rank>.png` | **AI-generated** by ChatGPT (model version and prompts not supplied), supplied by the CEO in `gamer-playing-card-decks.zip` on 2026-12-13. Original artwork; no Microsoft Solitaire Collection material. Non-commercial proof of concept; ownership of the output is not a gating concern (ADR-039). Not fetched at runtime |

## Conditions carried from the security review

- Telemetry and logs carry no hands, boards, preference values or session keys (checked when the preference store is added in C2-2).
- Icons are decorative or sit on controls that have their own accessible name (UI-FR-003).
