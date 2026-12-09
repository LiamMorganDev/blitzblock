# Changelog

## [1.12.1] - 2026-12-09

### Changed

- **Auto-requeue off by default:** New installs start with auto-requeue off, and existing installs have it turned off once. Turning it back on sticks across updates.

Verified on Blitz 3.0.36.468 for Windows x64.

## [1.12.0] - 2026-12-09

### Changed

- **Recommended defaults:** New installs start with the ad filter, Blitz audio mute, Champ Select auto-focus, auto-accept, auto-requeue, auto-mute in game, Live mini-HUD and post-game debrief on. Existing installs get these defaults applied once; theme, external site and hover champions are kept.
- **Smoother theme switching:** Theme changes now use a 500ms View Transition crossfade instead of the 1s colour transition. Changes that land mid-fade are queued, and the theme popover keeps its scroll position.
- **Region theme holds through the game:** Dynamic Region Auto-Theme keeps your hovered or locked champion's theme through the loading screen and in game, then fades back to your own theme after the game, in lobby or on a dodge.

### Fixed

- **Auto-hover and auto-requeue:** LCU writes are retried, requeue arms on PreEndOfGame, and failures are logged to `lcu.log`.

Verified on Blitz 3.0.36.468 for Windows x64.

## [1.11.0] - 2026-12-08

### Added

- **Dedicated themes for every Runeterra region (16 built-in total):** Added 6 new lore-matched themes — **Zaun Chemtech** (undercity soot & chem-green), **Shurima Sun Disc** (sandstone dusk & Sun Disc gold), **Bilgewater Harbor** (harbor slate & hull copper), **Ixtal Arcology** (rainforest canopy & jade), **Bandle City** (fey twilight & Bandle chartreuse-gold), and **Runeterra** (ancient slate & World Rune indigo) — so every official Runeterra region has its own distinct theme.
- **Complete 173-champion roster mapping:** Updated Dynamic Region Auto-Theme to map every live League of Legends champion (including `Locke`, `Zaahen`, `Yunara`, `Nami`, `Mel`, `Ambessa`, `Aurora`, `Smolder`, and `Skarner` in Ixtal) 1-to-1 to its official Riot Universe region.

### Changed

- **Authentic Runeterra regional palettes & ambient lighting:** Redesigned all 8 existing region themes (**Ionia Blossom**, **Shadow Isles**, **The Void**, **Piltover Hextech**, **Freljord Frost**, **Noxus Crimson**, **Targon Sunset**, and **Demacia Twilight**) around Riot Universe / Legends of Runeterra art direction — including true abyssal Void violet-magenta on `#000000`, Piltover antique-brass trim & Minion Cream text, Noxus forged basalt-iron & true blood crimson, Lunari-indigo + Solari-amber Targon twilight, and Demacia royal sapphire & petricite trim — with subtle directional ambient lighting, matching selection highlights, and dual-tone mini-card previews.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.10.3] - 2026-12-08

### Added

- **Animated 1s theme fade transitions:** Switching themes (including Dynamic Region Auto-Theme changes) now smoothly crossfades colours, borders, icons, and shadows over `1s`, interruptible on rapid switches and skipped when `prefers-reduced-motion` is enabled.

### Changed

- **Champ Select hover region matching:** Dynamic Region Auto-Theme now tracks active champion hovers during your pick turn (as well as declared pick intent, locked picks, and swaps) with faster Champ Select polling (`500ms`), so themes fade live as you hover champions.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.10.2] - 2026-12-08

### Removed

- **Accent Studio:** Removed the custom accent hue and saturation sliders (and the Region wins / Keep accent priority switch) from the Theme Picker, leaving just the built-in themes and the **Auto-match champion region** toggle.

### Changed

- **Roomier Theme Picker grid:** Expanded the built-in themes list height now that Accent Studio is gone, so more themes are visible without scrolling.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.10.1] - 2026-12-08

### Changed

- **Streamlined BB settings popover:** Reorganized the settings popover (`320px`) into three segmented tabs (**Core**, **League**, and **System**) with a header `Full` / `Ads only` mode switch and header-folded request/promo counters to eliminate scrolling.
- **Smart update banner & pinned footer:** Tucked idle and up-to-date update checks into a quiet pinned footer bar, surfacing the full top update banner only when an update is available, installing, or failed.
- **Compact League quick tiles & inline Auto-Hover role chips:** Replaced verbose LCU rows with a 2-column quick-toggle grid (`Auto-accept`, `Auto-requeue`, `Auto-mute`), clickable inline `TOP`–`SUP` role chips under Auto-Hover that jump directly to that role in the champion sheet, and cleaner labels without `(2999)` port jargon.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.10.0] - 2026-12-08

### Added

- **Live Mini-HUD objective timers & lane CS diff:** Upgraded the bottom-left live HUD with a compact 1×2 timer band (**Dragon/Elder** + unified Pit slot tracking **Voidgrubs → Rift Herald → Baron**) with `<60s` amber and `Up` green states, plus inline lane opponent CS diff (or personal average CS/min fallback on ARAM/unassigned roles).
- **LCU QoL options & Auto-Hover sheet:** Added opt-in **Auto-mute Blitz in-game**, one-shot **Auto-hover preferred champ per role** (configured inside a new in-popover sheet dialog ordered top-played first, then searchable A–Z roster), and one-shot **Auto-requeue after game** (with a quick **Cancel requeue** action) to the scrollable BB settings popover.
- **Post-Game Auto-Debrief card:** Replaced the single-line post-game toast with a compact 3-row debrief comparing the finished match against your top two `insights.json` Win/Loss Levers and showing deduplicated recurring Encounter updates, with 18s auto-fade, pause-on-hover, pin, and optional Cancel Requeue strip.
- **Champ Select Matchup Scout Matrix:** Added a collapsible bottom-left 2-column scout overlay during Champ Select surfacing your personal record against enemy picks (`Nemesis` / `Free LP` / `Even` / `New` tags) and counter suggestions with a **Direct** vs **Role Pool** scope toggle.
- **Dynamic Region Auto-Theme & Accent Studio:** Added an **Auto-match champion region** toggle (with live `Auto · <Region>` badge and a **Region wins** vs **Keep accent** priority switch) plus an **Accent Studio** (Hue + Saturation sliders, live pill preview, and Reset) inside the Theme Picker.
- **Insights Patch Drift & Shareable Season Card:** Added automatic Riot patch (`pv`) capture and backfill, an interactive **Patch Drift** trend curve + top-champion Shift Ribbon in **Habits & Form**, and a 1-click **Season Card** modal exporting a 1200×675 (16:9) Esports Broadcast Banner PNG via pure Canvas 2D (Copy PNG or Download PNG to `Pictures\BlitzBlock`).

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.9.1] - 2026-12-08

### Added

- **Themed BB tab tag:** Profile tabs added by BlitzBlock (**Encounters** and **Insights**) now display a joined `⚡BB` split pill styled with the active theme's accent and surface tokens.
- **Pre-click profile tab counts:** Opening a profile now loads saved local history from `encounters.json` and `insights.json` in the background so known counts appear on both tabs immediately before clicking, then update live if a scan finds new matches.

### Changed

- **Aligned tab count styling:** Both profile tabs now share a single inline-flex layout, uniform 17px split-pill height, tabular digits, and matching short unit suffixes (`p` recurring players / `g` tracked matches), with change-guarded DOM updates and a fast direct pass for pre-click Encounters counts.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.9.0] - 2026-12-08

### Added

- **Blue vs Red side winrate:** Dedicated clickable **Side Split** card in the Insights header showing Blue and Red winrates, records, and edge side by side — click either side to filter the entire Insights view.
- **Champions & Roles sub-tab:** New **Role Breakdown** bar and clickable role tiles paired with a ranked **Top 10 Champions** table (sortable by Games, Winrate, or KDA, with 1-click champion filtering and click-to-expand per-champion lane matchups).
- **Best & Worst Lane Matchups:** Split **Free LP** vs **Nemesis** matchup lists on the Champions & Roles tab with automatic backfill on rescan for CS/min, Gold/min, First Dragon, and lane opponent history without losing older saved games.
- **Win vs Loss Levers & First Dragon:** Side-by-side diverging Win vs Loss stat comparison (Deaths, Kill Participation, Gold/min, Team Damage %, CS/min, Vision Score, and Game Duration) highlighting your top win driver, plus First Dragon in Objective Conversion.
- **Habits & Form sub-tab:** Session fatigue ladder (tracking winrate across Game 1, 2, 3, and 4+ within 60-minute sessions), post-win vs post-loss bounce-back and streaks, clickable Recent 20 match strip with rolling 5-game winrate trend, and Time of Day / Weekday vs Weekend performance splits.
- **Economy telemetry in Playstyle:** Added CS/min and Gold/min with Win vs Loss splits and personal bests to the Playstyle telemetry section.

### Changed

- **Consistent window filtering & role colours:** Side Split and Role tiles now share the exact same Last 20 / Last 50 game window as the main stats, and role colours match the Encounters tab.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.8.2] - 2026-12-08

### Added

- **Interactive Playstyle Radar popovers:** Hovering, focusing, or clicking any point or label on the Playstyle Radar now opens a compact breakdown popover with your tier badge, score bar, key match stats (such as Win vs Loss splits, personal bests, and KDA), and a short takeaway for that category.

### Fixed

- **Playstyle Radar label clipping:** Widened the radar layout so **Dmg Share**, **Mechanics**, and **Objectives** labels and scores never cut off on the edges.

### Changed

- **Clearer radar labels & scores:** Separated each axis title from its score with uppercase labels, larger bold numbers, `/100` indicators, and visible vertex markers.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.8.1] - 2026-12-08

### Fixed

- **Saved history safety:** Match history files (`encounters.json` and `insights.json`) are no longer overwritten if a read or parse error occurs while another program locks or edits them.
- **Post-game toast:** The "Match ended" notification now clears automatically after 12 seconds and keeps working on PCs with over 24 days of uptime.
- **Encounters auto-scan & badge:** Opening a profile's Encounters tab after visiting a match page now scans for new matches automatically, and switching profiles no longer carries over the previous profile's count badge.
- **Clean uninstall:** Uninstalling BlitzBlock now removes `update.log` so the install folder is cleaned up when empty.

### Changed

- **Lower memory & faster updates:** Raw match cache is capped in memory, setting changes replace the previous page script instead of stacking copies, and repeated UI updates are batched per frame.
- **CI coverage:** GitHub CI now runs the history storage checks alongside the rest of the test suite.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.8.0] - 2026-12-08

### Added

- **Insights profile tab:** New **Insights** tab on League of Legends profiles (next to Encounters) with two views: **Win Conditions** (winrate by game length, First Tower / Baron / Dragon Soul / First Blood / Voidgrubs / Blue vs Red conversion, and surrender/comeback splits) and **Playstyle & Telemetry** (6-axis playstyle radar, ping personality breakdown, and Combat/Vision/Spell averages with Win vs Loss splits and personal bests).
- **Full slice filters & local history:** Filter Insights by queue, side (Blue/Red), recency window (Last 20 / Last 50 / All), role, and champion. Match telemetry saves locally to `insights.json` in the BlitzBlock folder so history persists across sessions.

### Fixed

- **Local history cache race:** Encounters and Insights now wait for saved local files to finish loading before scanning Blitz, avoiding redundant match downloads on restart.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.7.0] - 2026-12-08

### Added

- **Ad-blocking only mode:** New switch at the bottom of the BB settings popover (off by default) that turns off all BlitzBlock extras — themes, custom CSS, audio mute, external profile links, Encounters, Team Health, live mini-HUD, and LCU automation — while keeping ad and promo blocking active.
- **Confirmation dialog & status indicator:** Turning Ad-blocking only on asks for confirmation first; turning it off is instant and restores all saved preferences. While active, the BB top-bar pill shows an **ADS ONLY** tag and extra-feature rows in the popover appear greyed out.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.6.1] - 2026-12-07

### Added

- **In-Game / Match Encounter Badges:** Each player card in Blitz's live match / post-game panels now shows a compact, responsive strip when you have prior history with them in `encounters.json` — displaying **With** and **Against** winrates & W-L records, **last time seen**, whether the last game was **With** or **Against**, and the **last result** (`W` / `L`). Strangers stay hidden so lobbies stay clean.
- **Stylized Encounter Detail Popover:** Clicking any player's encounter strip opens an anchored detail popover with With vs Against WR bars, a **Last Seen** spotlight card (both champions, queue, KDA, duration, result), their top champions, recent shared matches, and a quick link to their Blitz profile.
- Background encounter index loading (`loadAllEncounters`) and automatic once-per-session refresh of your own profile in live matches so `encounters.json` stays current without visiting your profile first.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.6.0] - 2026-12-07

### Added

- **Encounters** profile tab (injected after LP History on League of Legends profiles): tracks recurring teammates and enemies (`With` vs `Against` winrates and records) across queues (`Ranked Solo`, `Ranked Flex`, `ARAM`, `Normal Draft`, `Quickplay`, `Arena`, etc.).
- Split Master-Detail layout with a **Top Duo Hero Banner**, proportional role bar + queue tags, and a 2-column detail card showing their champions, duo combos & lane matchups, and recent shared matches (remakes excluded).
- Local `encounters.json` history store in the BlitzBlock install folder so encounter history persists across sessions and grows beyond Blitz's 100-match cap, with a 1-click **Open local file** link and live scan progress bar.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.7] - 2026-12-07

### Fixed

- Closing Blitz no longer shows a "Process was not started by this object" error dialog. The launcher now keeps a handle to the Blitz process so it can read its exit code.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.6] - 2026-12-07

### Fixed

- **U.GG** profile links now use the full Riot platform id (e.g. `euw1`, `na1`, `eun1`), so EUW and other numbered regions open the right profile instead of a broken `euw` link.
- The **Lolalytics** link is replaced by **XDX.GG** (Lolalytics' profile site): it opens `https://xdx.gg/<name>-<tag>/` instead of a champion build page. Saved default-site settings carry over.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.5] - 2026-12-07

### Added

- **Check for updates** in the BB version popover: a status card under the header checks GitHub on demand and shows Up to date, Update available, or an error with Retry.
- **Update now** downloads the new release, verifies its SHA-256 digest and version like the launch-time updater, closes Blitz, installs, and reopens BlitzBlock. Outcomes are written to `update.log` like launch-time checks.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.4] - 2026-12-07

### Added

- Update checks now write their outcome to `update.log` in the install folder (`%LOCALAPPDATA%\BlitzBlock`): no update available, rejected download (SHA-256 or version mismatch), install started or failed, and network errors. The log resets after 64 KB.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.3] - 2026-12-07

### Changed

- Replaced Lobby Health with dual **Team Health vs Enemy Team Health** (`Team XX vs Enemy YY [+Delta]` pill + head-to-head breakdown popover with key match insights and 2-column player cards).
- Hidden Team Health in Champ Select (anonymized lobbies) and added separate evaluations for **In-Game** (champion WR%, games played, mastery, role fit, KDA, streaks) and **Post-Game** (KDA, CS/min, MVP/ACE performance).

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.2] - 2026-12-07

### Changed

- Renamed built-in themes with Runeterra-inspired names (`Ionia Blossom`, `Shadow Isles`, `The Void`, `Piltover Hextech`, `Freljord Frost`, `Noxus Crimson`, `Targon Sunset`, `Demacia Twilight`) while preserving saved theme IDs.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.1] - 2026-12-07

### Added

- **5 new built-in themes (10 total):** `Hextech Gold`, `Nordic Frost`, `Noxus Crimson`, `Solar Sunset`, and `Catppuccin`.
- **Redesigned Theme Picker:** Scrollable 2-column visual mini-card grid with a custom theme-aware rounded scrollbar and click-to-apply behaviour.

### Changed

- Defaulted **Minimize during active game** (`lcuMinimizeInGame`) to off for fresh installs.

### Fixed

- Fixed horizontal stretching on the `[OP.GG][▾]` external-link split button and caret inside Blitz lobby cards.

### Removed

- Removed the per-champion matchup notes drawer and `notes.json` persistence.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.5.0] - 2026-12-07

### Added

- **Per-champion matchup notes:** Slide-over right-edge notes drawer (`notes.json`) with champion/opponent auto-detection, matchup vs. general tabs, quick-insert chips, and debounced local autosave.
- **1-click external links:** Split button (`[OP.GG][▾]`) next to League profile links with configurable default site (OP.GG, U.GG, Lolalytics, Deeplol), lobby Multi-Search, and a strict HTTPS host allowlist in C#.
- **LCU phase automation:** Local Riot `lockfile` polling with live phase status and toggles in the **BB** popover for auto-focus on Champ Select/Post-Game, minimize during active game, and optional Ready Check auto-accept.
- **Lobby Health score pill:** Compact `Lobby Health: XX/100` badge with expandable red-flag breakdown (loss streaks, autofill/off-role, first-time champs, low winrate) on League lobby/live pages.
- **Live Client Data mini-HUD:** Floating bottom-left compact HUD reading `127.0.0.1:2999` for live CS/min pacing, current gold, and KDA, plus post-game auto-focus toast when a match ends.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.6] - 2026-12-07

### Added

- Added 1-click **Install Blitz** (via `winget install Blitz.Blitz`, with `blitz.gg/download` fallback) and automatic folder detection to Setup when Blitz isn't installed yet.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.5] - 2026-12-07

### Fixed

- Collapsed the empty ad column in `.profile-layout .overview` and stretched `.summary-content` (Ranked Solo + LP History card) and ad-rail content containers to full width on portrait screens.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.4] - 2026-12-07

### Fixed

- Applied BlitzBlock themes across the entire Blitz app (overriding `body[class*="theme-"]` and all derived `--shade0`–`--shade10`, alpha, `--nav-bar`, `--nav-bg`, and `--primary` tokens) so backgrounds, cards, nav bars, borders, and controls all restyle together.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.3] - 2026-12-07

### Fixed

- Restored window dragging across all empty space in the top bar (`.app-drag-bar` and `.app-nav`) while keeping buttons, links, and search clickable.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.2] - 2026-12-07

### Changed

- Folded the native Blitz version (`v3.0.35`) into the BlitzBlock dashboard popover instead of showing both versions in the top bar.
- Switched the top bar to a responsive flex layout so the **BB** pill, Back/Forward buttons, search bar, and Theme Picker never overlap on portrait or narrow windows.
- Improved portrait-monitor responsiveness (scrollable compact game nav, single-column stacking under `960px`, no horizontal page overflow, viewport-clamped popovers).

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.1] - 2026-12-07

### Fixed

- Made the **BB** version pill and Theme Picker button clickable inside Blitz's draggable title bar (`-webkit-app-region: no-drag` and stacking above `.nav-controls`).
- Fixed the Theme Picker button's square layout so its swatch dot is centered and no longer squashed.

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.4.0] - 2026-12-07

### Added

- Native C# Chromium DevTools pipe client, dropping the ~80 MB bundled Node.js runtime (single ~465 KB installer).
- Hot-updatable `filters.json` with CDP network-level blocking (`Network.setBlockedURLs`) and live reload.
- Clickable **BB v1.4.0** dashboard popover with live blocked-request & hidden-promo counts, filter pause toggle, Blitz audio mute toggle, and `custom.css` reload.
- Theme Picker button in the What's New slot with 5 built-in themes (**Default Blitz**, **BlitzBlock** default, **Dracula**, **Cyber Emerald**, **OLED Pitch Black**), persisted in `settings.json` across restarts and updates, plus live-reloaded `custom.css`.

### Changed

- Hid non-essential utility and navigation buttons (Change Language, Report Bugs, What's New, Articles, New Dawn).

Verified on Blitz 3.0.35.452 for Windows x64.

## [1.3.3] - 2026-12-07

### Changed

- BlitzBlock removes the runtime folders that earlier versions left behind, about 80 MB each.
- Blitz opens slightly faster because BlitzBlock starts it without an extra PowerShell step.
- Full Blitz updates, not only small ones, reopen as BlitzBlock.
- The tray icon is found even if Blitz changes its internal icon number.

## [1.3.2] - 2026-12-07

### Fixed

- Opening BlitzBlock no longer shows the red Blitz splash window.
- After Blitz updates itself, BlitzBlock reopens filtered instead of leaving a plain Blitz window.
- Closing a plain Blitz copy at launch no longer leaves a second, stale tray icon.
- Blitz's own sign-in startup entry is removed while BlitzBlock runs, so plain Blitz no longer opens at sign-in.

## [1.3.1] - 2026-11-24

### Fixed

- The Windows tray label returns to **BlitzBlock** if Blitz resets it.

## [1.3.0] - 2026-11-24

### Changed

- Match stats and charts use the available width, and empty promo slots on profiles collapse.
- Opening BlitzBlock again brings back the running window, including when another version is running.
- Filtered sessions show **BlitzBlock** as the taskbar window title and system tray tooltip.

[1.2.0] — Purple Windows Icons & Installed Version Display

## v1.1 — 2026-11-24

- Check for stable BlitzBlock releases on launch, verify the download, then update automatically.
- Show BlitzBlock in the top-left corner when opened with the filtered launcher.

[1.0.0] — Initial Windows Installer & Local Promo Filtering
