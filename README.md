<p align="center"><img src="docs/images/banner.png" alt="BlitzBlock — Ad-free Blitz with Runeterra themes, encounter history, live match insights, and League LCU automation"></p>

# BlitzBlock

BlitzBlock launches your existing Windows copy of Blitz with fewer ads and Premium promos. It hides known promo cards and reclaims the space they used in the desktop app.

## Install

1. Download **BlitzBlock Setup.exe** from [Releases](https://github.com/LiamMorganDev/blitzblock/releases/latest).
2. Run setup, confirm your Blitz folder (if [Blitz for Windows](https://blitz.gg/) isn't installed yet, click **Install Blitz** in setup to install it automatically via `winget` or download it manually), and choose where to install BlitzBlock. The desktop shortcut is optional.
3. Open **BlitzBlock** from Start. The launcher runs without a terminal.

BlitzBlock checks for newer releases on a fresh launch and applies verified updates automatically. If the check fails, the installed version still opens.
Open BlitzBlock again to return to the running window, even from a different BlitzBlock install.

The installer is unsigned. Windows may show a SmartScreen warning. You can inspect and build the source yourself.

Run setup again to change the Blitz folder or toggle the desktop shortcut. To remove BlitzBlock, use **Settings → Apps → Installed apps → BlitzBlock → Uninstall**, or rerun setup. Your Blitz install and account settings are kept.

## Screenshots

| Blitz before | Blitz through BlitzBlock |
| --- | --- |
| ![Match-page ad rail before filtering](docs/images/blitz-before.png) | ![Match-page ad rail removed](docs/images/blitz-after.png) |

<img src="docs/images/setup.png" width="560" alt="Purple BlitzBlock setup Wizard on Locate Blitz">

Screenshots are cropped to omit account details. The installer path is shown as an environment variable.

## Build and maintain

- [How the launcher works and what we found](docs/HOW_IT_WORKS.md)
- [Build, verify, and update filters](docs/MAINTENANCE.md)
- [Developer handoff and release checklist](docs/DEVELOPMENT.md)

## Scope and license

BlitzBlock is an independent proof of concept for local desktop ad filtering. You install Blitz separately. This project ships its own single-file Windows launcher with no bundled Node.js runtime. It does not ship Blitz executables, app bundles, or extracted assets. The installer derives the Windows shortcut icon locally from your installed copy. Screenshots depict the Blitz interface for documentation.

BlitzBlock leaves account entitlements alone. Blitz and its marks belong to their respective owners. The project is unaffiliated with Blitz. Proof-of-concept status and the project license do not grant rights to third-party software or override applicable terms.

BlitzBlock source is licensed under the [MIT License](LICENSE).
