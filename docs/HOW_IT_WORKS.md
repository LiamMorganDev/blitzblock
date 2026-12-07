# How BlitzBlock works

BlitzBlock runs against a user-installed Windows copy of Blitz. The setup checks for Blitz.exe, its Blitz product metadata, and resources/app.asar. It stores only the selected folder and per-user installation settings.

## Launch and filtering

1. The launcher reads the configured Blitz folder. Blitz allows only one running copy, so the launcher first stops any main Blitz process it did not start, removing its tray icon so no stale icon remains. It then starts Blitz with Chromium host-resolution rules for known external ad domains.
2. A private Chromium DevTools pipe connects Blitz to the local Node process. It uses inherited process handles instead of a remotely accessible debugging port.
3. The launcher registers CSS for Blitz desktop origins. It attaches on new execution contexts and keeps the stylesheet present if the page replaces its head content.
4. The CSS hides known ad components and promo media. It removes the corresponding grid column only when the known ad marker is present. The match layout uses the full content width, and promo-only wrappers on profiles collapse so they leave no grid gaps. In filtered sessions, the top-left Home link displays BlitzBlock using the same link target. The version row also displays the installed version of BlitzBlock.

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

Each version unpacks its runtime into its own folder. On launch, BlitzBlock removes runtime folders from earlier versions that are not in use.

Uninstall targets known BlitzBlock files, its shortcuts and registry entries. Unrelated files in the chosen folder remain. The Blitz executable, game files, and Blitz user data are outside the uninstall scope.
