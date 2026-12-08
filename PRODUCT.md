# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

League of Legends players on Windows who already use the Blitz desktop app and want it ad-free, plus extra match tools. They mostly glance at the app between games: in queue, in champ select, and post-game.

## Product Purpose

BlitzBlock launches the user's existing Windows copy of Blitz with ads and Premium promos blocked, and the space they used reclaimed. On top of that it layers optional extras: themes (with Accent Studio and Runeterra region auto-theme), external profile links, Encounters and Insights (Win Conditions, Patch Drift, Playstyle, Season Card export) profile tabs, Team Health insights, Champ Select matchup scouting, a live mini-HUD (objective timers & CS diff), post-game auto-debriefs, and League Client (LCU) automation. Success: Blitz looks and works like Blitz, minus the ads, with extras that help without getting in the way.

## Positioning

Ad-free Blitz first, extras second. Ad blocking is the core and must never break. The extras are opt-out layers applied over an unmodified Blitz through a private DevTools pipe, so they can be switched off without touching Blitz itself.

## Operating Context

- Windows x64 desktop only. Blitz is an Electron app; BlitzBlock injects UI into its renderer.
- Main entry point for BlitzBlock UI is the **BB vX.Y.Z** pill in Blitz's top bar, which opens the BB settings popover.
- Users interact in short bursts around League games; the app sits beside the League client.

## Capabilities and Constraints

- Injected UI must fit Blitz's native look: it uses Blitz's `--shade*` / `--primary` CSS tokens so it follows the active theme.
- Never ships or modifies Blitz files; runs Blitz unmodified over a private CDP pipe.
- Data stays local (`settings.json`, `encounters.json`, `insights.json`). Never publish account names, match records, tokens or local paths.
- Single-file installer and launcher compiled with the Windows .NET Framework compiler; no Node runtime.

## Brand Commitments

- Name: BlitzBlock. Short form in UI: "BB".
- Independent and unaffiliated with Blitz; does not unlock Premium or change account entitlements.

## Product Principles

1. Ad blocking is the product; everything else is optional and must be easy to turn off.
2. Feel native to Blitz rather than bolted on.
3. Stay out of the way during games; surface info at a glance.
4. Local and private by default.
