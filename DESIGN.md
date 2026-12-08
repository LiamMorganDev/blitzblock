---
name: BlitzBlock
description: Ad-free Blitz with optional extras, injected as quiet native-looking overlays.
colors:
  royal-lilac: "hsl(266deg 100% 79%)"
  royal-lilac-hover: "hsl(266deg 100% 85%)"
  moonlit-ink: "hsl(264deg 40% 96%)"
  dusk-lavender: "hsl(260deg 20% 74%)"
  muted-heather: "hsl(260deg 16% 62%)"
  smoked-violet: "hsl(258deg 22% 32%)"
  plum-hairline: "hsl(258deg 28% 22%)"
  night-plum: "hsl(256deg 35% 15%)"
  deep-plum: "hsl(256deg 36% 12%)"
  abyss-plum: "hsl(256deg 40% 7%)"
  status-live: "#4ade80"
  status-paused: "#f59e0b"
  status-error: "#fb7185"
  ally-sky: "#38bdf8"
  enemy-rose: "#fb7185"
typography:
  title:
    fontFamily: "Segoe UI, system-ui, sans-serif"
    fontSize: "13px"
    fontWeight: 700
    lineHeight: 1.4
  body:
    fontFamily: "Segoe UI, system-ui, sans-serif"
    fontSize: "12px"
    fontWeight: 400
    lineHeight: 1.4
  stat:
    fontFamily: "Segoe UI, system-ui, sans-serif"
    fontSize: "16px"
    fontWeight: 700
    fontFeature: "tnum"
  helper:
    fontFamily: "Segoe UI, system-ui, sans-serif"
    fontSize: "11px"
    fontWeight: 400
  section-label:
    fontFamily: "Segoe UI, system-ui, sans-serif"
    fontSize: "10px"
    fontWeight: 700
    letterSpacing: "0.05em"
  pill:
    fontFamily: "Segoe UI, sans-serif"
    fontSize: "11px"
    fontWeight: 700
    lineHeight: 1.2
rounded:
  xs: "5px"
  sm: "6px"
  md: "8px"
  lg: "10px"
  xl: "12px"
  full: "999px"
spacing:
  xs: "4px"
  sm: "6px"
  md: "8px"
  lg: "10px"
  xl: "14px"
components:
  popover:
    backgroundColor: "{colors.night-plum}"
    textColor: "{colors.moonlit-ink}"
    rounded: "{rounded.xl}"
    padding: "12px 14px"
    width: "320px"
  version-pill:
    backgroundColor: "hsl(266deg 100% 79% / 0.14)"
    textColor: "{colors.royal-lilac}"
    typography: "{typography.pill}"
    rounded: "{rounded.sm}"
    padding: "2px 7px"
  inset-card:
    backgroundColor: "{colors.deep-plum}"
    rounded: "{rounded.md}"
    padding: "8px 10px"
  switch-off:
    backgroundColor: "{colors.deep-plum}"
    rounded: "{rounded.full}"
    width: "34px"
    height: "19px"
  switch-on:
    backgroundColor: "hsl(266deg 100% 79% / 0.2)"
    rounded: "{rounded.full}"
  button-secondary:
    backgroundColor: "{colors.deep-plum}"
    textColor: "{colors.moonlit-ink}"
    rounded: "7px"
    padding: "5px 10px"
  button-primary:
    backgroundColor: "{colors.royal-lilac}"
    textColor: "{colors.deep-plum}"
    rounded: "7px"
    padding: "5px 10px"
  chip:
    backgroundColor: "{colors.deep-plum}"
    textColor: "{colors.dusk-lavender}"
    rounded: "{rounded.full}"
    padding: "4px 10px"
  chip-active:
    backgroundColor: "hsl(266deg 100% 79% / 0.16)"
    textColor: "{colors.moonlit-ink}"
  popover-dialog:
    backgroundColor: "{colors.night-plum}"
    textColor: "{colors.moonlit-ink}"
    rounded: "{rounded.lg}"
    padding: "12px"
  pill-tag:
    backgroundColor: "hsl(266deg 100% 79% / 0.2)"
    textColor: "{colors.royal-lilac}"
    rounded: "4px"
    padding: "1px 4px"
  info-note:
    backgroundColor: "{colors.deep-plum}"
    textColor: "{colors.dusk-lavender}"
    rounded: "{rounded.md}"
    padding: "8px 10px"
---

# Design System: BlitzBlock

## Overview

**Creative North Star: "The Quiet Overlay"**

BlitzBlock never owns the screen. Every surface it adds is a small, dense overlay that borrows Blitz's own shade ramp (`--shade0..10`, `--primary`) so it re-skins with whatever theme is active, including the default Blitz red. It is glanced at between League games, so it is compact, dark, numeric and calm: small type, tight 8-10px rhythm, hairline borders, one lilac accent.

Depth comes from tonal steps (popover on `shade6`, inset cards on `shade7`) plus one heavy ambient shadow under floating layers. The accent marks state (switch on, badges, primary action, stat numbers), never decoration. Status colours (green live, amber paused, rose error, sky/rose ally/enemy) are fixed hex values that do not follow the theme.

The token values below are the BlitzBlock purple theme (the default). Every component must reference the tokens through `hsla(var(--shadeN-hsl, <fallback>) / a)` so all other fifteen themes apply.

**Key Characteristics:**
- Theme-driven: all neutrals and the accent come from Blitz's CSS vars with the purple values as fallbacks.
- Dense Operate-mode UI: 11-13px Segoe UI, 8px row padding, 320px popover.
- Tonal layering + hairline `shade5` borders; one strong drop shadow per floating layer.
- Single accent; fixed semantic status colours.

## Colors

One saturated lilac over a ramp of near-black violet neutrals; status colours sit outside the theme.

### Primary
- **Royal Lilac** (royal-lilac): switch-on knob and border, badges, stat numbers, link buttons, primary button fill, focus outline. Tints at 0.08-0.28 alpha for pill/badge/hot-card fills.

### Neutral
- **Moonlit Ink** (moonlit-ink, `shade0`): primary text on every surface.
- **Dusk Lavender** (dusk-lavender, `shade1`): secondary control text (chips, split buttons).
- **Muted Heather** (muted-heather, `shade2`): helper text, section labels, off-state switch knob (5.5:1 on night-plum).
- **Smoked Violet** (smoked-violet, `shade4`): scrollbar thumbs.
- **Plum Hairline** (plum-hairline, `shade5`): every border and divider.
- **Night Plum** (night-plum, `shade6`): popover and floating-panel surface (at 0.95-0.98 alpha).
- **Deep Plum** (deep-plum, `shade7`): inset cards, stat boxes, switch track, secondary buttons.
- **Abyss Plum** (abyss-plum, `shade9`): app body background under themes.

### Status (fixed, theme-independent)
- **Live green** (status-live): connected / running dot, good chips, success disc.
- **Paused amber** (status-paused): pill dot when the filter is paused.
- **Error rose** (status-error): failed update disc, negative chips.
- **Ally sky / Enemy rose**: team-health sides.

### Named Rules
**The Borrowed Palette Rule.** Never hard-code a neutral or the accent; read `--shadeN-hsl` / `--primary-hsl` with the purple value as fallback, so the UI follows the active theme.

**The One Accent Rule.** Lilac means "on / active / act here". A row, card or label is never lilac just to look nice.

## Typography

**Body Font:** Segoe UI (with system-ui, sans-serif)

**Character:** The Windows system face, so injected UI reads as part of the desktop app. Hierarchy comes from weight (400/600/700/800) and the shade2 colour step, not from size jumps.

### Hierarchy
- **Title** (700, 13px): popover titles ("BlitzBlock", "Themes").
- **Stat** (700, 16px, tabular): stat-box numbers; 17-21px/800 for KPI and versus numbers.
- **Body** (400, 12px, 1.4): row labels and card text.
- **Helper** (400, 11px, shade2): sub-lines under row labels, meta text, footers.
- **Section label** (700, 10px, 0.05em, uppercase, shade2): in-popover section heads ("League Client (LCU)").
- **Pill** (700, 11px): BB version pill, buttons (600-700, 11px).

### Named Rules
**The Weight-Not-Size Rule.** Inside a popover, separate levels with weight and the shade2 step; stay within 10-13px except for numbers.

## Layout

Floating overlays positioned with `position: fixed` next to their anchor (8px below, flipped above when it would overflow, clamped 10px from the edges). Popover widths are fixed (dashboard 320px, themes 356px, health 470px) with `max-width: calc(100vw - 20px)`. The settings popover stacks: head row (title + version badge left, `Full` / `Ads only` mode switch right), header-folded counters line (`blocked · promos · filters`), conditional update card when an update is available/installing/errored, a 3-way segmented tab bar (`Core` / `League` / `System`), tab content (toggle rows, 2-column quick tiles, inline `TOP–SUP` role chips, or inset cards), and a pinned quiet footer for version meta + manual update check when idle/current. Spacing steps are 4/6/8/10/14px.

## Elevation & Depth

Hybrid: tonal layering for structure, one heavy ambient shadow for anything that floats over Blitz.

### Shadow Vocabulary
- **Popover** (`box-shadow: 0 18px 44px rgba(0,0,0,0.65)`): settings and theme popovers.
- **Large panel** (`box-shadow: 0 20px 50px rgba(0,0,0,0.75)`): team-health detail.
- **Small float** (`box-shadow: 0 8px 22px rgba(0,0,0,0.55)` to `0 12px 30px rgba(0,0,0,0.65)`): pills, HUD, menus, toasts.
- **Hot ring** (`box-shadow: 0 0 0 3px hsla(primary / 0.08)`): update card when an update is available.

## Shapes

Soft, small radii scaled to element size: 5-6px for split buttons and the version pill, 7px for buttons, 8px for stat boxes and the theme trigger, 9-10px for cards, 12px for popovers, full round for switches, chips, badges and the health pill. Every container has a 1px `shade5` hairline border.

## Components

### Version pill (signature)
- Compact lilac-tinted chip in the Blitz top bar: status dot (6px; green live, amber paused) + "BB vX.Y.Z". Opens the settings popover. Hover brightens (filter 1.15).
- **Pill tag:** a mode flag inside the pill after the version: 9px/800 uppercase, 0.04em tracking, lilac 0.2 fill, lilac text, 4px radius, 1px 4px padding. Used for "Ads only". Decorative to screen readers; the pill's accessible name carries the state.

### Popover
- `shade6` at 0.98, 12px radius, 12px 14px scroll-body padding, hairline border, popover shadow. Opens on click, closes on outside click or Escape. Settings popover (`320px`) uses a head row (title + lilac version badge left, `Full` / `Ads only` segmented mode switch right), header-folded tabular counters, a 3-way segmented tab bar (`Core` / `League` / `System`), and a pinned `shade7` footer for idle/up-to-date update checks (promoting to the top update card only when actionable).

### Quick tiles & inline role chips
- **Quick tiles (League tab):** 2-column `shade7` buttons (`8px` radius, `7px 8px` padding, hairline border, 7px indicator dot right) for simple binary LCU toggles (`Auto-accept`, `Auto-requeue`, `Auto-mute`). Active = lilac 0.12 fill + lilac 0.65 border + lilac dot.
- **Role chips (Auto-Hover):** 5 compact buttons (`TOP`, `JGL`, `MID`, `ADC`, `SUP`; `5px` radius, `2px 6px` padding, 10px/700) directly under Auto-Hover. Configured roles highlight in lilac 0.14 fill with the champion name; clicking any chip opens the in-popover Auto-Hover sheet directly on that role.

### Popover dialog
- A confirm step that lives inside the popover, never a page-level modal. A `shade9` 0.72 scrim covers the popover (12px radius) and the dialog is pinned to its bottom edge (10px inset), next to the footer control that opened it. Dialog: `shade6`, 10px radius, 12px padding, 1px lilac 0.6 border, small-float shadow. Title 13px/700, a lead line in shade2, a dotted list (5px shade2 dots, 11.5px items, shade2 detail after a middot), a "Still on:" line with the label in live green, then Cancel (secondary) and a named primary action, right-aligned. Fades in over 140ms (none under reduced motion).
- Behaviour: popover body is `inert` while open, Tab cycles the two buttons, Esc and any outside click cancel the dialog only; focus returns to the control that opened it.

### Info note
- An inset `shade7` box (8px radius, 8px 10px padding, hairline) with a 14px lilac info icon and 11px shade1 text. Explains why the rows below it are disabled.

### Disabled group
- When a whole group is off, its row text drops to 0.5 opacity, switches keep their saved state but are `disabled` at 0.45 opacity, link buttons are `disabled` in shade2, and the section status reads "○ Off" in shade2.

### Toggle row + switch
- Full-width row, label (12px) over helper (11px shade2), switch on the right; rows separated by a top hairline.
- **Switch:** 34x19 track, 13px knob. Off: `shade7` track, `shade5` border, `shade2` knob. On: lilac 0.2 track, lilac border, lilac knob translated 15px (140ms ease).

### Inset cards
- **Stat box:** `shade7`, 8px radius, 8px 10px padding, lilac number over shade2 label.
- **Update card:** `shade7`, 10px radius, 30px icon disc + text + button. States: hot (lilac gradient + ring), good (green disc), bad (rose disc).

### Buttons
- **Secondary:** `shade7` fill, hairline border, 7px radius, 600 11px; hover turns the border lilac; focus-visible 2px lilac outline, 2px offset.
- **Primary:** lilac fill, `shade7` text, 700. Hover brightness 1.1.
- **Link:** bare lilac 600 11px text, underline on hover.

### Chips
- Pill filters (Encounters): `shade7`, hairline, shade1 text; active = lilac 0.16 fill + lilac border.

### Theme card
- Mini preview bar (bg, two dots, accent pill) + name + sub; 9px radius; hover lifts 1px; selected = inset lilac ring + check. Theme Picker (`356px`) also houses the Dynamic Region Auto-Theme card and Accent Studio (Hue + Saturation sliders, live pill, Reset).

### Floating HUD / overlays / health pill
- Bottom-left floating overlays (`248px` Live Mini-HUD with 1×2 objective timers, `286px` Post-Game Auto-Debrief card, `340px` Champ Select Matchup Scout Matrix) and top-right health pill on `shade6`, hairline `shade5` borders, tabular numbers, ally sky vs enemy rose.

## Do's and Don'ts

### Do:
- **Do** read every colour through `hsla(var(--shadeN-hsl, fallback) / alpha)` so all themes apply.
- **Do** keep popover content at 11-13px Segoe UI with weight and shade2 for hierarchy.
- **Do** separate rows with a 1px `shade5` top hairline and 8px vertical padding.
- **Do** give every new interactive control a `:focus-visible` 2px lilac outline with 2px offset, like the update button.
- **Do** respect `prefers-reduced-motion` for any animation (spinners and bars already stop).

### Don't:
- **Don't** introduce a second accent hue; status colours are only for status.
- **Don't** use lilac fills on whole rows or cards except the "hot" update state.
- **Don't** add new fonts or sizes above 13px outside numbers.
- **Don't** hard-code theme hex values in components.
