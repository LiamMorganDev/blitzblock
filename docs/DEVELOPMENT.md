# Developer handoff

## What ships

BlitzBlock is a single-file Windows x64 installer and launcher. The user installs Blitz separately. This repo and its release assets do not include Blitz program files or private app data.

| Where | What to change |
| --- | --- |
| src/BlitzLauncher.cs | Installer and maintenance operations, per-user settings, shortcut and Installed Apps registration, starting the bundled runtime, removal of older runtime folders, stopping plain Blitz, relaunch after a Blitz self-update, removal of the Blitz sign-in entry |
| src/SetupWizard.cs | The two-step setup and change/uninstall screens |
| src/BlitzBlockTaskbar.cs | Windows taskbar and shortcut identity, window activation, hiding the Blitz splash, and icon, tooltip and removal of Blitz's tray entry |
| src/BlitzBlockUpdate.cs | GitHub release selection, SHA-256 and version checks, and update handoff (at launch, and from the popover's Check for updates / Update now card via the CDP bridge) |
| src/BlitzBlockCdp.cs | Native C# Chromium DevTools pipe client (anonymous pipe `fd 3`/`fd 4` spawn, `Network.setBlockedURLs`, `Runtime.addBinding` bridge including LCU QoL, region auto-theme, roster lookup, `loadAllInsights`, and validated `Pictures\BlitzBlock` Season Card PNG export, `custom.css` watcher, hot-reload, reload checks) |
| src/BlitzBlockFilters.cs & src/filters.json | Bundled filter rules (domains, blocked URL patterns, CSS), local cache, and SHA-256 verified background updates from the `filters` release |
| src/BlitzBlockSettings.cs | Persisted `settings.json` (theme, dynamic region auto-theme, filter pause, audio mute, ad-blocking only mode, default external site, LCU QoL toggles & per-role hover champions, Live HUD toggles) and `custom.css` loader |
| src/BlitzBlockHistory.cs | Persisted local `encounters.json` and `insights.json` stores (deduplicated per-profile and cross-profile match history across queues, non-destructive field backfill on rescan, atomic saves) |
| src/BlitzBlockLeague.cs | Background Riot LCU (`lockfile`) phase automation (auto-focus, minimize in-game, optional auto-accept, auto-mute in-game, one-shot auto-hover per role, one-shot auto-requeue with cancel), Live Client Data (`127.0.0.1:2999`) telemetry (1×2 objective timers, lane CS diff, post-game debrief payload), champion roster & Runeterra region theme resolution, and external site URL allowlist |
| src/BlitzBlockEncountersUi.cs | Profile **Encounters** tab UI (after LP History: Split Master-Detail, Top Duo Hero Banner, Proportional Role Bar, 2-Column All-in-One detail, With vs Against & Queue filters, progressive scanner), compact **In-Game / Match Encounter Badges** with stylized detail popover, and shared encounter helpers (`getTopDuo`, `getMatchUpdates`) for Season Card & Post-Game Debrief |
| src/BlitzBlockInsightsUi.cs | Profile **Insights** tab UI (after Encounters: 4 sub-tabs — **Win Conditions**, **Champions & Roles**, **Habits & Form** including **Patch Drift** Trend Curve + Shift Ribbon with `pv` capture/backfill, and **Playstyle** — with Queue/Side/Window/Role/Champion filters, progressive rescan/backfill, and 16:9 Canvas 2D **Shareable Season Card** PNG export) |
| src/BlitzBlockUi.cs | 16 built-in HSL themes (covering all 14 Runeterra regions) + Dynamic Region Auto-Theme, fluff icon hiding, clickable BB dashboard popover (with LCU QoL controls & Auto-Hover sheet), 2-column Theme Picker popover, 1-click external links, Team Health vs Enemy Team Health breakdown, Champ Select Matchup Scout Matrix, Live Mini-HUD (1×2 objective timers & CS diff), and Post-Game Auto-Debrief card |
| build.ps1 and tests/ | Build the installer and test updater eligibility, checksums, the single-instance lock, plain Blitz detection, process cleanup, sign-in entry removal and runtime folder cleanup |
| check.ps1, .githooks/ and .github/workflows/ | Local checks for main and its pre-push hook, and GitHub CI and publishing for the release branch |

See [architecture and findings](HOW_IT_WORKS.md) and the [Blitz compatibility checklist](MAINTENANCE.md).

## Branches

| Branch | Purpose | Checks |
| --- | --- | --- |
| main | Day-to-day code. Never released or packaged from. | Local only: check.ps1, run by the pre-push hook |
| release | What ships. Fast-forward it from a checked main. | GitHub Actions: CI on every push and pull request, then publish if the version is new |

Enable the hook once per clone:

~~~powershell
git config core.hooksPath .githooks
~~~

## Build and smoke test

From the repository root on Windows x64:

~~~powershell
powershell -NoProfile -File .\check.ps1
~~~

check.ps1 builds the installer, runs the tests in tests/ and git diff --check. If BlitzBlock is running it skips Check-SingleInstance, which needs the session lock. Release CI still runs it.

The build compiles the GUI EXE directly with the Windows .NET Framework compiler (`csc.exe`) with no external runtime bundle. Everything under build/ is generated.

Run setup in a separate test destination. Check default and custom Blitz paths, a bad path, Start launch, optional desktop shortcut, installed version, and uninstall via Windows Installed Apps. Confirm uninstall leaves a deliberately placed unrelated file behind. Run normal Blitz separately when checking that a filter or icon change is limited to BlitzBlock sessions.

With BlitzBlock running, minimize its window and launch a second installed copy from a different folder. Confirm the existing window returns and no second filtered session starts. Repeat during cold startup to check that the second copy exits while the first is still opening.

For filter smoke tests, set BLITZ_TEST_TRACE to a temporary file before launching the Start shortcut. The launcher can record checks for the header, hidden ad rail, and reload. It reloads the page during this test, so use the flag only in a deliberate QA session. Keep this file and raw screenshots local.

## Publish a release

1. On main, update AssemblyVersion in src/BlitzLauncher.cs and add a CHANGELOG.md entry headed ## [X.Y.Z]. A GitHub tag of v1.2 normalizes to assembly version 1.2.0.0. A tag of v1.2.1 maps to 1.2.1.0.
2. Build and test the installer locally against real Blitz. End the changelog entry with "Verified on Blitz X.Y.Z.W for Windows x64."
3. Commit and push main. The pre-push hook runs check.ps1.
4. Fast-forward release to main and push it: git push origin main:release. The **Release** workflow builds and tests on a clean runner. If the version has no release yet, it checks the changelog entry and publishes vX.Y.Z with that text and the installer SHA-256. The asset is named BlitzBlock.Setup.exe. Pushes without a version bump run CI only.

Only publish by hand if the workflow is unavailable. Build from the release branch and preserve the asset name:

~~~powershell
Copy-Item -LiteralPath '.\build\BlitzBlock Setup.exe' -Destination '.\build\BlitzBlock.Setup.exe'
$commit = (git rev-parse HEAD).Trim()
gh release create vX.Y '.\build\BlitzBlock.Setup.exe' --target $commit --latest --notes-file '<notes-file>'
gh api repos/LiamMorganDev/blitzblock/releases/latest --jq '{tag: .tag_name, name: .assets[0].name, digest: .assets[0].digest}'
~~~

5. Compare GitHub's published digest with Get-FileHash. Quit the prior installed build completely and reopen BlitzBlock. Check Installed Apps and both version labels, then reload Blitz and confirm the filter and icons still work.
6. Keep prior releases and publish a higher version if a fix is needed. The updater skips older tags, drafts, prereleases, missing hashes, and invalid downloads. Users of the original v1 need a manual update once. If setup reports a lock, quit Blitz from the tray before retrying.

The release installer is unsigned. HTTPS and the GitHub asset digest verify the downloaded bytes against the published release. SmartScreen can still warn about publisher reputation.

## Diagnose a regression

- **Promos return.** Confirm a filtered launch rather than an already-running standalone Blitz process. Check the local renderer origin, route, promo asset path, and container before changing CSS. On reload, check that the stylesheet attaches again.
- **Purple window icon but red taskbar button.** Read the actual window and shortcut AppUserModelID. Both should be LiamMorganDev.BlitzBlock. The window relaunch command should point to the installed launcher, and its icon resource should point to BlitzBlock.ico. An old Blitz pin keeps its separate identity. Pin BlitzBlock from Start to use the new identity.
- **Tray stays red or shows an old label.** Blitz uses the Electron_NotifyIconHostWindow class. The launcher finds the icon ID, 3 on Blitz 3.0.29 to 3.0.35, by probing IDs 0 to 15 with Shell_NotifyIconGetRect. Confirm the window belongs to the configured Blitz process. The launcher refreshes the icon and tooltip while Blitz runs because Blitz can rewrite them after startup. Use NIM_MODIFY to preserve the existing menu and callbacks.
- **Red Blitz window or second tray icon at launch.** BlitzBlock stops any main Blitz process it did not start, after removing its tray icon, then hides the 352x352 splash titled Blitz or Blitz Updater. If a red window returns after a Blitz update, check that the Blitz updater still touches %LOCALAPPDATA%\blitz-updater\update-details.json or runs its installer from that folder, and relaunches with --updated.
- **Versions look stale.** The displayed BlitzBlock value comes from the installed assembly via BLITZBLOCK_VERSION. Check the executable selected by the shortcut, not just the setup EXE in the build folder.
- **Auto-hover, auto-requeue or auto-accept does nothing.** Every failed LCU write (POST/PATCH) is appended to lcu.log next to the installed EXE with the path, status code and Riot's error body (capped at 256 KB). Hover retries up to 6 polls per pick action; requeue arms on PreEndOfGame or EndOfGame and retries Play Again and the queue search each poll for 20s.
- **Auto-update skips a release.** Check the latest stable GitHub tag, exact asset name and digest, and assembly version in the uploaded EXE. The installed launcher deliberately opens the current build if the update cannot be verified.

The v1.2 release was tested by auto-updating an installed v1.1 from GitHub, reading the taskbar identity from the live window, and checking the version labels and promo filter after reload.

The current baseline is Blitz desktop **3.0.35.452** (stable **3.0.35**) on Windows x64. The tray path depends on Electron implementation details. Recheck it after vendor updates. Never publish account names, live match records, local paths, tokens, or raw diagnostic logs.
