# How BlitzBlock works

BlitzBlock runs against a user-installed Windows copy of Blitz. The setup checks for Blitz.exe, its Blitz product metadata, and resources/app.asar. It stores only the selected folder and per-user installation settings.

## Launch and filtering

1. The launcher reads the configured Blitz folder. Blitz allows only one running copy, so the launcher first stops any main Blitz process it did not start, removing its tray icon so no stale icon remains. It then starts Blitz with Chromium host-resolution rules for known external ad domains.
2. A private Chromium DevTools pipe connects Blitz directly to the native C# launcher (`BlitzBlockCdp.cs`) via inherited anonymous pipe handles (`fd 3` / `fd 4`) instead of a remotely accessible debugging port or a bundled Node.js runtime.
3. The launcher loads filter rules from its bundled `filters.json` (or a newer locally cached `filters.json` fetched and SHA-256 verified from the `filters` GitHub release in the background). It applies `Network.setBlockedURLs` over CDP to block ad domains and promo URLs before download, registers CSS for Blitz desktop origins on new execution contexts, and hot-applies updated rules to running pages without restarting.
4. The CSS hides known ad components, promo media, and non-essential utility/nav items (Change Language, Report Bugs, What's New, Articles, New Dawn). It removes the corresponding grid column only when the known ad marker is present. The top-left Home link displays BlitzBlock, the version row adds a clickable **BB vX.Y.Z** pill (opening the BlitzBlock dashboard with a Check for updates / Update now status card, live blocked-request stats, filter pause, audio mute, `custom.css` reload, and League Client LCU/Live toggles), and the What's New slot hosts a dual-tone Theme Picker button with 10 built-in themes (`Default Blitz`, `BlitzBlock` default, `Ionia Blossom`, `Shadow Isles`, `The Void`, `Piltover Hextech`, `Freljord Frost`, `Noxus Crimson`, `Targon Sunset`, `Demacia Twilight`) in a scrollable 2-column visual mini-card grid. Theme and toggle preferences persist in `settings.json` across restarts and BlitzBlock updates, and `custom.css` in the install folder hot-reloads on save.
5. **League of Legends integrations:** `BlitzBlockLeague.cs` polls Riot's local LCU (`lockfile`) and Live Client Data API (`https://127.0.0.1:2999/liveclientdata/allgamedata`, with TLS bypass strictly scoped to loopback requests). In the UI (`BlitzBlockUi.cs` and `BlitzBlockEncountersUi.cs`), this powers 1-click default external site split buttons with caret menu (OP.GG / U.GG / XDX.GG / Deeplol + lobby multi-search, allowlisted in C#), LCU phase auto-focus / minimize-in-game / optional auto-accept inside the BB popover, a dual **Team Health vs Enemy Team Health** pill (hidden in Champ Select; distinct champion-proficiency live scouting in-game and match-performance evaluation post-game with head-to-head insights popover), a floating bottom-left live mini-HUD with post-game auto-focus, and a profile **Encounters** tab (injected after LP History) showing recurring teammates and enemies (`With` vs `Against` winrates, queue breakdown, proportional role bars, champions, duo combos/matchups, and shared matches) persisted locally in `encounters.json` (`BlitzBlockHistory.cs`) so history grows beyond Blitz's 100-match cap, plus compact responsive **In-Game / Match Encounter Badges** and a stylized detail popover on player cards showing With/Against stats, last seen time, relation, and last result.

## Findings from Blitz 3.0.29

- Host rules reduced third-party ads. Blitz's own promo cards came from the same infrastructure as ordinary content, so network filtering alone left cards and empty layout space.
- The match page uses a right rail and a separate grid marker. The profile can reuse the promo card inside ordinary content.
- A normally launched instance can absorb the new launch. Opening BlitzBlock restarts a matching regular Blitz process if needed, so close or finish any active game first.
- When Blitz updates itself, it quits, writes %LOCALAPPDATA%\blitz-updater\update-details.json and relaunches with --updated and no filters. The launcher notices the new update record or the running installer from that folder, stops that copy and starts a filtered one. Blitz 3.0.35 also shows a small red splash window before its main window. The launcher hides it.
- Blitz's sign-in startup entry opens an unfiltered copy. While BlitzBlock runs, it removes Run entries in HKCU that start the configured Blitz.exe. Blitz can add the entry again, so the check repeats.
- The container and account UI are dynamic. Installing CSS on the initial load alone missed later render contexts and reloads.
- The app runs outside the Blitz install folder. Updates can replace Blitz safely from the launcher's perspective. A new app version can still change markup and require new selectors.

## Windows integration

Setup writes a per-user Installed Apps entry and Start shortcut. An optional desktop shortcut points to the installed launcher. The installed icon is produced locally from the Blitz executable icon by flipping and recoloring it. BlitzBlock gives the filtered window the title **BlitzBlock** and sets its icon and Windows taskbar identity. If you want a pinned shortcut, pin BlitzBlock from Start. On Blitz 3.0.29 to 3.0.35, BlitzBlock updates the existing Electron tray icon and sets its tooltip to **BlitzBlock**, preserving its menu and callbacks. Future Blitz or Electron versions may change the icon identity.

The launcher uses a single Windows session lock across install paths and versions that include the lock. A repeat launch activates the existing BlitzBlock window when it is available. It also recognizes the branded window from v1.2.

On launch, BlitzBlock removes any legacy Node.js runtime folders left behind by versions 1.3.3 and earlier that are not in use.

Uninstall targets known BlitzBlock files, its shortcuts and registry entries. Unrelated files in the chosen folder remain. The Blitz executable, game files, and Blitz user data are outside the uninstall scope.
