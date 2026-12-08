using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

internal static class BlitzBlockUi
{
    internal static string ThemeCss(string themeId)
    {
        switch (BlitzBlockSettings.NormalizeTheme(themeId))
        {
            case "blitz":
                return "";
            case "dracula":
                return BuildRootTheme(
                    "231deg 15% 96%", "231deg 15% 78%", "232deg 14% 64%", "232deg 14% 50%",
                    "232deg 15% 34%", "232deg 15% 24%", "231deg 15% 18%", "231deg 15% 15%",
                    "231deg 15% 13%", "233deg 15% 11%", "233deg 18% 8%", "233deg 15% 10%",
                    "326deg 100% 74%", "326deg 100% 80%");
            case "emerald":
                return BuildRootTheme(
                    "166deg 40% 96%", "166deg 18% 74%", "166deg 14% 60%", "166deg 14% 46%",
                    "166deg 20% 30%", "166deg 26% 19%", "166deg 32% 13%", "166deg 34% 10%",
                    "166deg 36% 8%", "166deg 38% 6%", "166deg 44% 4%", "166deg 38% 7%",
                    "158deg 64% 52%", "158deg 70% 60%");
            case "oled":
                return BuildRootTheme(
                    "0deg 0% 98%", "240deg 6% 74%", "240deg 6% 58%", "240deg 6% 44%",
                    "240deg 10% 24%", "240deg 12% 14%", "240deg 14% 7%", "240deg 14% 5%",
                    "0deg 0% 0%", "0deg 0% 0%", "0deg 0% 0%", "240deg 20% 2%",
                    "199deg 93% 60%", "199deg 95% 68%");
            case "hextech":
                return BuildRootTheme(
                    "40deg 48% 88%", "216deg 32% 72%", "216deg 26% 62%", "216deg 24% 48%",
                    "215deg 40% 32%", "215deg 50% 24%", "216deg 56% 15%", "216deg 60% 12%",
                    "217deg 62% 9%", "218deg 64% 7%", "219deg 68% 5%", "217deg 62% 10%",
                    "41deg 56% 51%", "41deg 64% 60%");
            case "nord":
                return BuildRootTheme(
                    "218deg 27% 94%", "219deg 22% 78%", "219deg 20% 66%", "220deg 18% 52%",
                    "220deg 18% 36%", "220deg 20% 29%", "220deg 22% 21%", "221deg 22% 17%",
                    "221deg 23% 14%", "221deg 24% 12%", "222deg 26% 9%", "221deg 23% 15%",
                    "193deg 43% 67%", "193deg 50% 75%");
            case "crimson":
                return BuildRootTheme(
                    "348deg 65% 97%", "346deg 24% 74%", "345deg 22% 62%", "344deg 20% 48%",
                    "342deg 30% 30%", "340deg 35% 20%", "339deg 35% 12%", "338deg 36% 9%",
                    "338deg 38% 7%", "338deg 40% 5%", "338deg 45% 3%", "338deg 36% 7%",
                    "351deg 95% 71%", "351deg 98% 78%");
            case "amber":
                return BuildRootTheme(
                    "30deg 80% 96%", "27deg 28% 74%", "26deg 24% 61%", "25deg 22% 46%",
                    "24deg 30% 30%", "24deg 34% 20%", "23deg 35% 12%", "22deg 36% 9%",
                    "22deg 36% 7%", "22deg 38% 6%", "22deg 42% 4%", "22deg 36% 8%",
                    "27deg 96% 61%", "27deg 98% 69%");
            case "mocha":
                return BuildRootTheme(
                    "226deg 64% 88%", "227deg 30% 74%", "228deg 20% 64%", "229deg 16% 50%",
                    "234deg 18% 34%", "238deg 19% 27%", "240deg 20% 18%", "240deg 21% 15%",
                    "240deg 22% 12%", "240deg 23% 9%", "240deg 26% 7%", "240deg 21% 12%",
                    "217deg 92% 76%", "217deg 95% 82%");
            default: // "blitzblock"
                return BuildRootTheme(
                    "264deg 40% 96%", "260deg 20% 74%", "260deg 16% 62%", "260deg 14% 48%",
                    "258deg 22% 32%", "258deg 28% 22%", "256deg 35% 15%", "256deg 36% 12%",
                    "256deg 38% 9%", "256deg 40% 7%", "256deg 45% 5%", "256deg 38% 8%",
                    "266deg 100% 79%", "266deg 100% 85%");
        }
    }

    private static string BuildRootTheme(
        string s0, string s1, string s2, string s3, string s4, string s5,
        string s6, string s7, string s8, string s9, string s10, string nav,
        string primary, string primaryHover)
    {
        string[] shades = { s0, s1, s2, s3, s4, s5, s6, s7, s8, s9, s10 };
        var sb = new System.Text.StringBuilder();
        sb.Append(":root, body, body[class*=\"theme-\"] {\n");
        for (int i = 0; i < shades.Length; i++)
        {
            string h = shades[i];
            sb.Append("  --shade").Append(i).Append("-hsl: ").Append(h).Append(" !important;\n");
            sb.Append("  --shade").Append(i).Append(": hsla(").Append(h).Append(" / 1) !important;\n");
            sb.Append("  --shade").Append(i).Append("-15: hsla(").Append(h).Append(" / 0.15) !important;\n");
            sb.Append("  --shade").Append(i).Append("-25: hsla(").Append(h).Append(" / 0.25) !important;\n");
            sb.Append("  --shade").Append(i).Append("-50: hsla(").Append(h).Append(" / 0.50) !important;\n");
            sb.Append("  --shade").Append(i).Append("-75: hsla(").Append(h).Append(" / 0.75) !important;\n");
        }
        sb.Append("  --nav-bar-hsl: ").Append(nav).Append(" !important;\n");
        sb.Append("  --nav-bar: hsla(").Append(nav).Append(" / 1) !important;\n");
        sb.Append("  --nav-bg: hsla(").Append(nav).Append(" / 1) !important;\n");
        sb.Append("  --primary-hsl: ").Append(primary).Append(" !important;\n");
        sb.Append("  --primary-hsl-hover: ").Append(primaryHover).Append(" !important;\n");
        sb.Append("  --primary: hsla(").Append(primary).Append(" / 1) !important;\n");
        sb.Append("  --primary-hover: hsla(").Append(primaryHover).Append(" / 1) !important;\n");
        sb.Append("  --primary-15: hsla(").Append(primary).Append(" / 0.15) !important;\n");
        sb.Append("  --primary-25: hsla(").Append(primary).Append(" / 0.25) !important;\n");
        sb.Append("  --primary-50: hsla(").Append(primary).Append(" / 0.50) !important;\n");
        sb.Append("}\n");
        sb.Append("body, body[class*=\"theme-\"] { background-color: hsla(").Append(s9).Append(" / 1) !important; color: hsla(").Append(s0).Append(" / 1) !important; }\n");
        return sb.ToString();
    }

    internal static string BrandingAndUiCss()
    {
        return
            ".blitz-logo > a.blitz-home-link:has(> svg) { width: auto; }\n" +
            ".blitz-logo > a.blitz-home-link > svg { display: none; }\n" +
            ".blitz-logo > a.blitz-home-link:has(> svg)::before {\n" +
            "  content: \"BlitzBlock\";\n" +
            "  font: 700 14px \"Segoe UI\", sans-serif;\n" +
            "  white-space: nowrap;\n" +
            "}\n" +
            /* Fold native Blitz version into the BB popover and hide it from the top bar */
            ".app-version > button.app-version-label { display: none !important; }\n" +
            /* Hide fluff buttons: Change Language, Report Bugs, What's New, Articles, New Dawn (restored in ad-only mode) */
            "body:not(.bb-ad-only) .app-actions > .tooltip-trigger:has(> button.app-btn.square:not(.changelog-button)),\n" +
            "body:not(.bb-ad-only) .app-actions > .tooltip-trigger:has(> button.changelog-button) > button.changelog-button,\n" +
            "body:not(.bb-ad-only) .link-container:has(> a[href*=\"/articles\"]),\n" +
            "body:not(.bb-ad-only) .link-container:has(> a[href*=\"/new-dawn\"]) { display: none !important; }\n" +
            /* Top bar flex layout: prevents BB pill and Back/Forward overlap on portrait & narrow widths */
            ".app-drag-bar {\n" +
            "  display: flex !important; align-items: center !important; justify-content: flex-start !important;\n" +
            "  gap: 10px !important; padding-left: 14px !important; padding-right: 118px !important;\n" +
            "  box-sizing: border-box !important; -webkit-app-region: drag !important;\n" +
            "}\n" +
            ".blitz-logo {\n" +
            "  position: static !important; left: auto !important; top: auto !important;\n" +
            "  transform: none !important; translate: none !important;\n" +
            "  z-index: 50 !important; flex: 0 0 auto !important; display: inline-flex !important;\n" +
            "  align-items: center !important; gap: 6px !important; -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            ".app-nav {\n" +
            "  position: static !important; left: auto !important; transform: none !important; translate: none !important;\n" +
            "  flex: 1 1 auto !important; min-width: 0 !important; width: auto !important; max-width: none !important;\n" +
            "  margin: 0 !important; padding: 0 !important; display: flex !important; align-items: center !important;\n" +
            "  justify-content: flex-start !important; gap: 8px !important; -webkit-app-region: drag !important;\n" +
            "}\n" +
            ".app-nav button, .app-nav a, .app-nav input, .app-nav [role=\"button\"], .app-nav .search-bar, .app-nav .account {\n" +
            "  -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            ".nav-controls { position: static !important; width: auto !important; flex: 0 0 auto !important; margin: 0 !important; padding: 0 !important; }\n" +
            ".app-actions { position: static !important; width: auto !important; flex: 0 0 auto !important; margin-left: auto !important; }\n" +
            ".app-nav > :has(input), .app-nav .search-bar { flex: 1 1 140px !important; min-width: 110px !important; max-width: 480px !important; }\n" +
            /* Portrait & narrow-window responsiveness */
            "html, body, .blitz-app { max-width: 100vw !important; overflow-x: clip !important; }\n" +
            ".content-container, .content-column { min-width: 0 !important; max-width: 100% !important; box-sizing: border-box !important; }\n" +
            "@media (max-width: 1120px) {\n" +
            "  .game-nav-container { overflow-x: auto !important; scrollbar-width: none !important; max-width: 100% !important; }\n" +
            "  .game-nav-container::-webkit-scrollbar { display: none !important; }\n" +
            "  .game-nav-link { padding-inline: 8px !important; white-space: nowrap !important; }\n" +
            "  .content-container { padding-inline: 12px !important; }\n" +
            "  .profile-layout > * { min-width: 0 !important; }\n" +
            "}\n" +
            "@media (max-width: 960px) {\n" +
            "  .profile-layout { grid-template-columns: minmax(0, 1fr) !important; }\n" +
            "  .app-drag-bar { gap: 6px !important; padding-left: 10px !important; }\n" +
            "}\n" +
            /* Clickable BB version pill */
            ".app-version { position: relative !important; z-index: 50 !important; -webkit-app-region: no-drag !important; }\n" +
            ".bb-ver-pill {\n" +
            "  display: inline-flex !important; align-items: center !important; gap: 5px !important;\n" +
            "  margin-left: 2px !important; padding: 2px 7px !important; border-radius: 6px !important;\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.35) !important;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14) !important;\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1) !important;\n" +
            "  font: 700 11px/1.2 \"Segoe UI\", sans-serif !important; white-space: nowrap !important;\n" +
            "  cursor: pointer !important; position: relative !important; z-index: 51 !important;\n" +
            "  -webkit-app-region: no-drag !important; pointer-events: auto !important;\n" +
            "  flex: 0 0 auto !important; height: auto !important; width: auto !important;\n" +
            "}\n" +
            ".bb-ver-pill:hover { filter: brightness(1.15); }\n" +
            ".bb-ver-dot { display: inline-block !important; width: 6px !important; height: 6px !important; border-radius: 50% !important; background: #4ade80 !important; flex: 0 0 6px !important; }\n" +
            ".bb-ver-dot.paused { background: #f59e0b !important; }\n" +
            ".bb-ver-tag {\n" +
            "  display: none !important; padding: 1px 5px !important; border-radius: 4px !important;\n" +
            "  font: 800 9px/1.2 \"Segoe UI\", sans-serif !important; letter-spacing: 0.04em !important;\n" +
            "  text-transform: uppercase !important;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 0.9) !important;\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 0.92) !important;\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1) !important;\n" +
            "}\n" +
            ".bb-ver-tag.show { display: inline-flex !important; align-items: center !important; }\n" +
            /* Theme picker button in What's New slot (dual-tone active swatch dot) */
            ".app-actions > .tooltip-trigger:has(> #bb-theme-trigger) {\n" +
            "  display: inline-flex !important; align-items: center !important; justify-content: center !important;\n" +
            "  width: 32px !important; height: 32px !important; flex: 0 0 32px !important;\n" +
            "  -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            ".bb-theme-trigger {\n" +
            "  width: 32px !important; height: 32px !important; min-width: 32px !important; min-height: 32px !important;\n" +
            "  flex: 0 0 32px !important; border-radius: 8px !important; box-sizing: border-box !important;\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1) !important;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1) !important;\n" +
            "  display: inline-flex !important; align-items: center !important; justify-content: center !important;\n" +
            "  cursor: pointer !important; padding: 0 !important; margin: 0 !important;\n" +
            "  -webkit-app-region: no-drag !important; pointer-events: auto !important;\n" +
            "  transition: border-color 140ms ease, transform 120ms ease;\n" +
            "}\n" +
            ".bb-theme-trigger:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1) !important; }\n" +
            ".bb-swatch-dot {\n" +
            "  display: block !important; width: 16px !important; height: 16px !important;\n" +
            "  min-width: 16px !important; min-height: 16px !important; flex: 0 0 16px !important;\n" +
            "  border-radius: 50% !important; box-sizing: border-box !important;\n" +
            "  border: 2px solid hsla(var(--shade0-hsl, 264deg 40% 96%) / 0.9) !important;\n" +
            "  pointer-events: none !important;\n" +
            "}\n" +
            /* Shared Popover Base */
            ".bb-popover {\n" +
            "  position: fixed; z-index: 2147483640; -webkit-app-region: no-drag !important;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.98);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 12px; padding: 14px;\n" +
            "  box-shadow: 0 18px 44px rgba(0, 0, 0, 0.65);\n" +
            "  font: 12px/1.4 \"Segoe UI\", system-ui, sans-serif;\n" +
            "  display: none; box-sizing: border-box; max-width: calc(100vw - 20px);\n" +
            "}\n" +
            ".bb-popover.open { display: block; }\n" +
            ".bb-popover * { box-sizing: border-box; }\n" +
            "#bb-dashboard-pop { width: 310px; }\n" +
            "#bb-theme-pop { width: 356px; }\n" +
            ".bb-pop-head { display: flex; align-items: center; justify-content: space-between; margin-bottom: 10px; }\n" +
            ".bb-pop-title { font-size: 13px; font-weight: 700; display: flex; align-items: center; gap: 6px; }\n" +
            ".bb-pop-badge {\n" +
            "  font-size: 10px; font-weight: 700; padding: 2px 6px; border-radius: 999px;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-pop-muted { font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-stat-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; margin-bottom: 10px; }\n" +
            ".bb-stat-box {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 8px; padding: 8px 10px;\n" +
            "}\n" +
            ".bb-stat-num { font-size: 16px; font-weight: 700; color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-stat-lbl { font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-toggle-row {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 10px;\n" +
            "  padding: 8px 0; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-toggle-row small { display: block; font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-switch {\n" +
            "  width: 34px; height: 19px; border-radius: 999px; flex-shrink: 0; position: relative; cursor: pointer;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); padding: 0;\n" +
            "}\n" +
            ".bb-switch:focus-visible { outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: 2px; }\n" +
            ".bb-switch[disabled] { cursor: default; }\n" +
            ".bb-switch::after {\n" +
            "  content: \"\"; position: absolute; top: 2px; left: 2px; width: 13px; height: 13px; border-radius: 50%;\n" +
            "  background: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); transition: transform 140ms ease, background 140ms ease;\n" +
            "}\n" +
            ".bb-switch.on {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.2);\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-switch.on::after { transform: translateX(15px); background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-extras-block { transition: opacity 150ms ease; }\n" +
            ".bb-extras-block.bb-extras-off { opacity: 0.42; pointer-events: none; filter: grayscale(0.45); }\n" +
            ".bb-adonly-row {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 10px;\n" +
            "  margin-top: 8px; padding-top: 10px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-adonly-row small { display: block; font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            /* Small confirmation dialog for enabling Ad-blocking only */
            "#bb-adonly-modal {\n" +
            "  position: fixed; inset: 0; z-index: 2147483647; display: none; align-items: center; justify-content: center;\n" +
            "  padding: 16px; background: rgba(0, 0, 0, 0.58); backdrop-filter: blur(2px);\n" +
            "  -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            "#bb-adonly-modal.open { display: flex; }\n" +
            ".bb-dlg-card {\n" +
            "  width: 300px; max-width: calc(100vw - 24px); padding: 14px; border-radius: 12px;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.98);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  box-shadow: 0 18px 44px rgba(0, 0, 0, 0.65);\n" +
            "  font: 12px/1.45 \"Segoe UI\", system-ui, sans-serif; box-sizing: border-box;\n" +
            "  animation: bb-dlg-in 120ms ease-out;\n" +
            "}\n" +
            ".bb-dlg-card * { box-sizing: border-box; }\n" +
            ".bb-dlg-title { font-size: 13px; font-weight: 700; margin: 0 0 6px; }\n" +
            ".bb-dlg-body { margin: 0; font-size: 12px; color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); }\n" +
            ".bb-dlg-note { margin: 6px 0 0; font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-dlg-actions { display: flex; align-items: center; justify-content: flex-end; gap: 8px; margin-top: 14px; }\n" +
            "@keyframes bb-dlg-in { from { opacity: 0; transform: scale(0.97); } to { opacity: 1; transform: scale(1); } }\n" +
            "@media (prefers-reduced-motion: reduce) { .bb-dlg-card { animation: none; } .bb-switch::after { transition: none; } }\n" +
            ".bb-pop-foot {\n" +
            "  margin-top: 8px; padding-top: 8px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; font-size: 11px;\n" +
            "}\n" +
            ".bb-link-btn {\n" +
            "  background: none; border: 0; padding: 0; cursor: pointer;\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); font: 600 11px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-link-btn:hover { text-decoration: underline; }\n" +
            /* Update status card (check for updates / update now) */
            ".bb-upd-card {\n" +
            "  display: flex; align-items: center; gap: 10px; padding: 10px; margin-bottom: 10px; border-radius: 10px;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1); border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-upd-card.hot {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.6); box-shadow: 0 0 0 3px hsla(var(--primary-hsl, 266deg 100% 79%) / 0.08);\n" +
            "  background: linear-gradient(135deg, hsla(var(--primary-hsl, 266deg 100% 79%) / 0.18), hsla(var(--primary-hsl, 266deg 100% 79%) / 0.04));\n" +
            "}\n" +
            ".bb-upd-disc {\n" +
            "  width: 30px; height: 30px; flex: 0 0 30px; border-radius: 8px; display: grid; place-items: center;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.12); color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-upd-disc svg { width: 16px; height: 16px; }\n" +
            ".bb-upd-card.good .bb-upd-disc { background: rgba(74, 222, 128, 0.12); color: #4ade80; }\n" +
            ".bb-upd-card.bad .bb-upd-disc { background: rgba(251, 113, 133, 0.12); color: #fb7185; }\n" +
            ".bb-upd-txt { flex: 1; min-width: 0; }\n" +
            ".bb-upd-txt b { display: block; font-size: 12px; }\n" +
            ".bb-upd-bar { height: 3px; border-radius: 3px; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); margin-top: 6px; overflow: hidden; }\n" +
            ".bb-upd-bar i { display: block; height: 100%; width: 40%; border-radius: 3px; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); animation: bb-upd-slide 1.2s ease-in-out infinite; }\n" +
            ".bb-upd-btn {\n" +
            "  flex-shrink: 0; display: inline-flex; align-items: center; gap: 6px; margin: 0; padding: 5px 10px; height: auto;\n" +
            "  border-radius: 7px; border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1); color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 600 11px/1.4 \"Segoe UI\", sans-serif; white-space: nowrap; cursor: pointer;\n" +
            "  transition: border-color 140ms ease, filter 140ms ease;\n" +
            "}\n" +
            ".bb-upd-btn:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-upd-btn:focus-visible { outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: 2px; }\n" +
            ".bb-upd-btn.primary { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); color: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1); font-weight: 700; }\n" +
            ".bb-upd-btn.primary:hover { filter: brightness(1.1); }\n" +
            ".bb-upd-btn[disabled] { cursor: default; opacity: 0.7; }\n" +
            ".bb-upd-btn svg { width: 14px; height: 14px; }\n" +
            ".bb-upd-spin { box-sizing: border-box; width: 10px; height: 10px; border-radius: 50%; border: 2px solid currentColor; border-right-color: transparent; animation: bb-upd-spin 0.8s linear infinite; }\n" +
            "@keyframes bb-upd-spin { to { transform: rotate(360deg); } }\n" +
            "@keyframes bb-upd-slide { from { transform: translateX(-100%); } to { transform: translateX(250%); } }\n" +
            "@media (prefers-reduced-motion: reduce) { .bb-upd-spin { animation: none; } .bb-upd-bar i { animation: none; width: 100%; } }\n" +
            /* Theme Picker 1A: 2-Column Visual Mini-Cards (scrollable for 10+ themes) */
            ".bb-theme-grid {\n" +
            "  display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 7px;\n" +
            "  max-height: 360px; overflow-y: auto; padding-right: 6px;\n" +
            "}\n" +
            ".bb-theme-grid::-webkit-scrollbar { width: 6px; }\n" +
            ".bb-theme-grid::-webkit-scrollbar-track { background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 0.5); border-radius: 999px; }\n" +
            ".bb-theme-grid::-webkit-scrollbar-thumb {\n" +
            "  background: hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9);\n" +
            "  border-radius: 999px;\n" +
            "}\n" +
            ".bb-theme-grid::-webkit-scrollbar-thumb:hover {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.85);\n" +
            "}\n" +
            ".bb-theme-grid::-webkit-scrollbar-button { display: none; width: 0; height: 0; }\n" +
            ".bb-theme-card {\n" +
            "  display: flex; flex-direction: column; gap: 5px; width: 100%; padding: 7px 8px; border-radius: 9px;\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); cursor: pointer; text-align: left;\n" +
            "  transition: border-color 120ms ease, transform 120ms ease;\n" +
            "}\n" +
            ".bb-theme-card:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.85); transform: translateY(-1px); }\n" +
            ".bb-theme-card.selected {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  box-shadow: inset 0 0 0 1px hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-theme-bar {\n" +
            "  height: 18px; border-radius: 5px; padding: 3px 5px; display: flex; align-items: center; gap: 4px;\n" +
            "  border: 1px solid rgba(255, 255, 255, 0.08);\n" +
            "}\n" +
            ".bb-theme-dot { width: 7px; height: 7px; border-radius: 50%; flex-shrink: 0; }\n" +
            ".bb-theme-pill { margin-left: auto; width: 22px; height: 6px; border-radius: 999px; }\n" +
            ".bb-theme-name { font-size: 11.5px; font-weight: 700; display: flex; align-items: center; justify-content: space-between; gap: 4px; }\n" +
            ".bb-theme-sub { font-size: 9.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }\n" +
            ".bb-theme-check { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); font-weight: 700; font-size: 12px; }\n" +
            ".bb-new-tag { font-size: 8.5px; font-weight: 700; padding: 1px 4px; border-radius: 4px; background: rgba(56, 189, 248, 0.16); color: #7dd3fc; text-transform: uppercase; }\n" +
            /* 3A: LCU section inside BB Popover */
            ".bb-lcu-head {\n" +
            "  margin-top: 6px; padding-top: 8px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px;\n" +
            "  font-size: 10px; font-weight: 700; letter-spacing: 0.05em; text-transform: uppercase;\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "}\n" +
            ".bb-lcu-phase { text-transform: none; letter-spacing: 0; font-size: 11px; color: #4ade80; }\n" +
            ".bb-lcu-phase.off { color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            /* 2D: Default site 1-click split button + caret menu */
            ".bb-ext-split {\n" +
            "  display: inline-flex !important; align-items: center !important; justify-content: center !important;\n" +
            "  width: fit-content !important; max-width: max-content !important; flex: 0 0 auto !important; align-self: center !important;\n" +
            "  border-radius: 5px !important; overflow: hidden !important; margin: 3px 0 0 6px !important;\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1) !important;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1) !important; vertical-align: middle !important;\n" +
            "}\n" +
            ".bb-ext-split button {\n" +
            "  border: 0 !important; background: transparent !important; color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1) !important;\n" +
            "  width: auto !important; min-width: 0 !important; flex: 0 0 auto !important; white-space: nowrap !important;\n" +
            "  padding: 2px 7px !important; font: 700 10px/1.3 \"Segoe UI\", sans-serif !important; cursor: pointer !important;\n" +
            "  display: inline-flex !important; align-items: center !important; justify-content: center !important;\n" +
            "}\n" +
            ".bb-ext-split button:hover { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16) !important; color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1) !important; }\n" +
            ".bb-ext-split .bb-ext-caret {\n" +
            "  border-left: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1) !important;\n" +
            "  width: 20px !important; padding: 2px 0 !important;\n" +
            "}\n" +
            "#bb-ext-menu {\n" +
            "  position: fixed; z-index: 2147483645; display: none; min-width: 155px;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.98);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 8px; padding: 4px; box-shadow: 0 12px 30px rgba(0,0,0,0.65);\n" +
            "  font: 11.5px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            "#bb-ext-menu.open { display: block; }\n" +
            ".bb-ext-item {\n" +
            "  display: flex; align-items: center; justify-content: space-between; width: 100%;\n" +
            "  border: 0; background: transparent; color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  padding: 5px 8px; border-radius: 5px; cursor: pointer; text-align: left; font: 600 11px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-ext-item:hover { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.15); }\n" +
            /* 4C -> 1A+2A: Team Health vs Enemy Team Health (In-Game + Post-Game, hidden in Champ Select) */
            "#bb-health-wrap {\n" +
            "  position: fixed; top: 52px; right: 16px; z-index: 2147483625;\n" +
            "  display: none; flex-direction: column; align-items: flex-end; gap: 7px;\n" +
            "  font: 11.5px/1.4 \"Segoe UI\", system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "  -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            "#bb-health-wrap.visible { display: flex; }\n" +
            "#bb-health-wrap * { box-sizing: border-box; }\n" +
            ".bb-health-pill {\n" +
            "  display: inline-flex; align-items: center; gap: 7px; padding: 5px 11px; border-radius: 999px;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.96);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 700 11.5px \"Segoe UI\", sans-serif; cursor: pointer; box-shadow: 0 8px 22px rgba(0,0,0,0.55);\n" +
            "}\n" +
            ".bb-health-pill:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.9); }\n" +
            ".bb-h-ally { color: #38bdf8; }\n" +
            ".bb-h-enemy { color: #fb7185; }\n" +
            ".bb-h-edge { padding: 1px 6px; border-radius: 999px; font-size: 10px; font-weight: 700; background: rgba(74,222,128,0.16); color: #4ade80; }\n" +
            ".bb-h-edge.neg { background: rgba(248,113,113,0.16); color: #f87171; }\n" +
            ".bb-health-pop {\n" +
            "  display: none; width: 470px; max-width: calc(100vw - 28px); max-height: calc(100vh - 110px); overflow-y: auto;\n" +
            "  padding: 13px; border-radius: 13px;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.98);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); box-shadow: 0 20px 50px rgba(0,0,0,0.75);\n" +
            "  flex-direction: column; gap: 10px;\n" +
            "}\n" +
            ".bb-health-pop.open { display: flex; }\n" +
            ".bb-health-pop::-webkit-scrollbar { width: 6px; }\n" +
            ".bb-health-pop::-webkit-scrollbar-track { background: transparent; }\n" +
            ".bb-health-pop::-webkit-scrollbar-thumb { background: hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9); border-radius: 999px; }\n" +
            ".bb-health-pop::-webkit-scrollbar-button { display: none; width: 0; height: 0; }\n" +
            ".bb-vs-banner {\n" +
            "  display: grid; grid-template-columns: 1fr auto 1fr; gap: 8px; align-items: center;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); border-radius: 10px; padding: 9px 11px;\n" +
            "}\n" +
            ".bb-vs-num { font-size: 21px; font-weight: 800; line-height: 1.1; }\n" +
            ".bb-vs-bar { grid-column: 1 / -1; height: 6px; border-radius: 999px; background: rgba(251,113,133,0.22); overflow: hidden; display: flex; }\n" +
            ".bb-vs-bar .a { background: #38bdf8; } .bb-vs-bar .e { background: #fb7185; }\n" +
            ".bb-ins-box {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.09);\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.28);\n" +
            "  border-radius: 9px; padding: 8px 10px; display: flex; flex-direction: column; gap: 4px;\n" +
            "}\n" +
            ".bb-ins-row { font-size: 11px; display: flex; align-items: baseline; gap: 6px; }\n" +
            ".bb-ins-dot { width: 6px; height: 6px; border-radius: 50%; flex-shrink: 0; }\n" +
            ".bb-h-cols { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; }\n" +
            "@media (max-width: 600px) { .bb-h-cols { grid-template-columns: 1fr; } }\n" +
            ".bb-p-card {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 8px; padding: 6px 8px; display: flex; flex-direction: column; gap: 3px;\n" +
            "}\n" +
            ".bb-p-head { display: flex; align-items: center; justify-content: space-between; gap: 6px; font-size: 11px; }\n" +
            ".bb-p-chip { font-size: 9.5px; font-weight: 700; padding: 1px 5px; border-radius: 4px; }\n" +
            ".bb-p-chip.good { background: rgba(74,222,128,0.16); color: #4ade80; }\n" +
            ".bb-p-chip.warn { background: rgba(251,191,36,0.16); color: #fbbf24; }\n" +
            ".bb-p-chip.bad { background: rgba(248,113,113,0.16); color: #f87171; }\n" +
            ".bb-p-bar { height: 4px; border-radius: 999px; background: rgba(255,255,255,0.08); overflow: hidden; margin-top: 2px; }\n" +
            ".bb-p-bar > div { height: 100%; border-radius: 999px; }\n" +
            /* 5C: Live Client Data floating compact mini-HUD */
            "#bb-live-hud {\n" +
            "  position: fixed; left: 14px; bottom: 14px; width: 235px; z-index: 2147483630;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.95);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.5);\n" +
            "  border-radius: 10px; padding: 10px; box-shadow: 0 12px 30px rgba(0,0,0,0.6);\n" +
            "  font: 11.5px/1.4 \"Segoe UI\", system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "  display: none; box-sizing: border-box; -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            "#bb-live-hud.visible { display: block; }\n" +
            ".bb-live-row { display: flex; align-items: center; justify-content: space-between; margin-top: 4px; }\n" +
            "#bb-postgame-toast {\n" +
            "  position: fixed; left: 14px; bottom: 14px; z-index: 2147483632; display: none;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.98);\n" +
            "  border: 1px solid #4ade80; color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  padding: 8px 12px; border-radius: 9px; font: 600 11.5px \"Segoe UI\", sans-serif;\n" +
            "  box-shadow: 0 10px 26px rgba(0,0,0,0.55);\n" +
            "}\n" +
            "#bb-postgame-toast.visible { display: block; }\n" +
            BlitzBlockEncountersUi.Css() +
            BlitzBlockInsightsUi.Css();
    }

    internal static string BuildStateJson(string version, int filterVersion, int blockedCount,
        BlitzBlockSettings settings, string filterCss, string customCss)
    {
        return BuildStateJson(version, filterVersion, blockedCount, settings, filterCss, customCss, null);
    }

    internal static string BuildStateJson(string version, int filterVersion, int blockedCount,
        BlitzBlockSettings settings, string filterCss, string customCss,
        Dictionary<string, object> league)
    {
        return BuildStateJson(version, filterVersion, blockedCount, settings, filterCss, customCss, league, null);
    }

    internal static string BuildStateJson(string version, int filterVersion, int blockedCount,
        BlitzBlockSettings settings, string filterCss, string customCss,
        Dictionary<string, object> league, Dictionary<string, object> update)
    {
        var map = new Dictionary<string, object>();
        map["version"] = (!String.IsNullOrEmpty(version) && Regex.IsMatch(version, @"^\d+\.\d+\.\d+$")) ? version : "1.4.0";
        map["filterVersion"] = filterVersion;
        map["blockedCount"] = blockedCount;
        map["theme"] = BlitzBlockSettings.NormalizeTheme(settings == null ? null : settings.Theme);
        map["paused"] = settings != null && settings.Paused;
        bool adOnly = settings != null && settings.AdOnly;
        map["adOnly"] = adOnly;
        map["muted"] = !adOnly && settings != null && settings.Muted;
        map["defaultSite"] = BlitzBlockSettings.NormalizeSite(settings == null ? null : settings.DefaultSite);
        map["lcuAutoFocus"] = settings == null || settings.LcuAutoFocus;
        map["lcuMinimizeInGame"] = settings != null && settings.LcuMinimizeInGame;
        map["lcuAutoAccept"] = settings != null && settings.LcuAutoAccept;
        map["liveHudEnabled"] = settings == null || settings.LiveHudEnabled;
        map["liveAutoPostGame"] = settings == null || settings.LiveAutoPostGame;
        map["league"] = league ?? new Dictionary<string, object>();
        map["update"] = update ?? new Dictionary<string, object>();
        map["filterCss"] = filterCss ?? "";
        map["themeCss"] = adOnly ? "" : ThemeCss(settings == null ? null : settings.Theme);
        map["customCss"] = adOnly ? "" : (customCss ?? "");
        return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Serialize(map);
    }

    internal static string BuildBootstrapScript(string initialStateJson)
    {
        string uiCssJson = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Serialize(BrandingAndUiCss());
        return
            "(() => {\n" +
            "  if (!['https://blitzapp.gg', 'https://blitz-desktop.blitz.gg'].includes(location.origin)) return;\n" +
            "  const INITIAL = " + initialStateJson + ";\n" +
            "  if (window.__blitzBlockSync) { window.__blitzBlockSync(INITIAL); return; }\n" +
            "  const THEMES = [\n" +
            "    { id: 'blitz', name: 'Default Blitz', sub: 'Original Blitz dark', bg: '#0f1117', surface: '#1b1f2b', border: '#282d3b', accent: '#f5003d' },\n" +
            "    { id: 'blitzblock', name: 'BlitzBlock', tag: 'Default', sub: 'Deep royal purple', bg: '#120e1e', surface: '#1f1833', border: '#32284d', accent: '#c296ff' },\n" +
            "    { id: 'dracula', name: 'Ionia Blossom', sub: 'Spirit violet & pink', bg: '#21222c', surface: '#282a36', border: '#363949', accent: '#ff79c6' },\n" +
            "    { id: 'emerald', name: 'Shadow Isles', sub: 'Deep mist & spectral mint', bg: '#091412', surface: '#122622', border: '#1a3830', accent: '#34d399' },\n" +
            "    { id: 'oled', name: 'The Void', sub: 'True #000 & rift blue', bg: '#000000', surface: '#111118', border: '#1f1f29', accent: '#38bdf8' },\n" +
            "    { id: 'hextech', name: 'Piltover Hextech', isNew: true, sub: 'Navy & burnished gold', bg: '#07101f', surface: '#11223d', border: '#1f395e', accent: '#c89b3c' },\n" +
            "    { id: 'nord', name: 'Freljord Frost', isNew: true, sub: 'Arctic slate & True Ice', bg: '#191e27', surface: '#2a3242', border: '#3b4559', accent: '#88c0d0' },\n" +
            "    { id: 'crimson', name: 'Noxus Crimson', isNew: true, sub: 'Obsidian & blood ruby', bg: '#12090c', surface: '#26131a', border: '#42202c', accent: '#fb7185' },\n" +
            "    { id: 'amber', name: 'Targon Sunset', isNew: true, sub: 'Solari dusk & amber', bg: '#140e0a', surface: '#291c14', border: '#453022', accent: '#fb923c' },\n" +
            "    { id: 'mocha', name: 'Demacia Twilight', isNew: true, sub: 'Velvet dusk & sky blue', bg: '#11111b', surface: '#242436', border: '#383852', accent: '#89b4fa' }\n" +
            "  ];\n" +
            "  let state = INITIAL;\n" +
            "  const esc = (s) => String(s || '').replace(/[&<>\"']/g, c => ({ '&':'&amp;','<':'&lt;','>':'&gt;','\"':'&quot;',\"'\":'&#39;' }[c]));\n" +
            "  // reg has its trailing 1 stripped (euw1 -> euw); u.gg wants the full Riot platform id\n" +
            "  const UGG_REGIONS = { euw: 'euw1', na: 'na1', eun: 'eun1', br: 'br1', jp: 'jp1', oc: 'oc1', tr: 'tr1', la: 'la1', me: 'me1' };\n" +
            "  const SITES = [\n" +
            "    { id: 'opgg', label: 'OP.GG', build: (reg, name, tag) => 'https://www.op.gg/summoners/' + encodeURIComponent(reg) + '/' + encodeURIComponent(name + '-' + tag) },\n" +
            "    { id: 'ugg', label: 'U.GG', build: (reg, name, tag) => 'https://u.gg/lol/profile/' + encodeURIComponent(UGG_REGIONS[reg] || reg) + '/' + encodeURIComponent(name + '-' + tag) + '/overview' },\n" +
            "    { id: 'lolalytics', label: 'XDX.GG', build: (reg, name, tag) => 'https://xdx.gg/' + encodeURIComponent(name + '-' + tag) + '/' },\n" +
            "    { id: 'deeplol', label: 'Deeplol', build: (reg, name, tag) => 'https://www.deeplol.gg/summoner/' + encodeURIComponent(reg) + '/' + encodeURIComponent(name + '-' + tag) }\n" +
            "  ];\n" +
            "  let healthOpen = false, liveDismissed = false, lolScanTimer = null;\n" +
            "  const sendAction = (action, value) => {\n" +
            "    if (typeof window.__blitzBlockBridge === 'function') {\n" +
            "      window.__blitzBlockBridge(JSON.stringify({ action, value: String(value ?? '') }));\n" +
            "    }\n" +
            "  };\n" +
            "  const setStyle = (id, text) => {\n" +
            "    let el = document.getElementById(id);\n" +
            "    if (!el) { el = document.createElement('style'); el.id = id; }\n" +
            "    if (el.textContent !== text) el.textContent = text;\n" +
            "    if (!el.isConnected && document.head) document.head.append(el);\n" +
            "  };\n" +
            "  const applyStyles = () => {\n" +
            "    if (!document.head) return;\n" +
            "    setStyle('blitz-local-promo-filter', state.paused ? '' : (state.filterCss || ''));\n" +
            "    setStyle('blitzblock-ui-style', " + uiCssJson + ");\n" +
            "    setStyle('blitzblock-theme-style', state.adOnly ? '' : (state.themeCss || ''));\n" +
            "    setStyle('blitzblock-custom-style', state.adOnly ? '' : (state.customCss || ''));\n" +
            "    if (document.body) document.body.classList.toggle('bb-ad-only', !!state.adOnly);\n" +
            "    if (document.title !== 'BlitzBlock') document.title = 'BlitzBlock';\n" +
            "  };\n" +
            "  const applyMute = () => {\n" +
            "    const shouldMute = !state.adOnly && !!state.muted;\n" +
            "    document.querySelectorAll('video, audio').forEach(m => { if (m.muted !== shouldMute) m.muted = shouldMute; });\n" +
            "  };\n" +
            "  const OrigAudio = window.Audio;\n" +
            "  if (OrigAudio && !OrigAudio.__bbWrapped) {\n" +
            "    const Wrapped = function(...a) { const inst = new OrigAudio(...a); if (!state.adOnly && state.muted) inst.muted = true; return inst; };\n" +
            "    Wrapped.prototype = OrigAudio.prototype; Wrapped.__bbWrapped = true; window.Audio = Wrapped;\n" +
            "  }\n" +
            "  const countHiddenPromos = () => {\n" +
            "    if (state.paused) return 0;\n" +
            "    try { return document.querySelectorAll('[class~=\"\uD83E\uDD11-wrapper\"], [class^=\"\uD83E\uDD11-\"], [class*=\" \uD83E\uDD11-\"], a.leaderboard-promo, [src*=\"/self-promotion/\"], [src*=\"/blitz/premium/cta/\"]').length; }\n" +
            "    catch { return 0; }\n" +
            "  };\n" +
            "  const positionPopover = (pop, anchor) => {\n" +
            "    if (!pop || !anchor) return;\n" +
            "    const r = anchor.getBoundingClientRect();\n" +
            "    const pw = pop.offsetWidth || 300;\n" +
            "    const ph = pop.offsetHeight || 260;\n" +
            "    let left = Math.min(window.innerWidth - pw - 10, Math.max(10, r.right - pw));\n" +
            "    let top = r.bottom + 8;\n" +
            "    if (top + ph > window.innerHeight - 10) top = Math.max(10, r.top - ph - 8);\n" +
            "    pop.style.left = left + 'px';\n" +
            "    pop.style.top = top + 'px';\n" +
            "  };\n" +
            "  const readBlitzVersion = () => {\n" +
            "    const el = document.querySelector('button.app-version-label');\n" +
            "    return el ? el.textContent.trim() : '';\n" +
            "  };\n" +
            "  const UPD_ICONS = {\n" +
            "    refresh: '<svg viewBox=\"0 0 16 16\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M13.5 8a5.5 5.5 0 1 1-1.6-3.9M13.5 2.5v3h-3\"/></svg>',\n" +
            "    check: '<svg viewBox=\"0 0 16 16\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M3 8.5l3 3 7-7\"/></svg>',\n" +
            "    up: '<svg viewBox=\"0 0 16 16\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M8 13V3M4 7l4-4 4 4\"/></svg>',\n" +
            "    warn: '<svg viewBox=\"0 0 16 16\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\"><path d=\"M8 4.5v4M8 11.3v.2\"/><circle cx=\"8\" cy=\"8\" r=\"6.3\" stroke-width=\"1.6\"/></svg>'\n" +
            "  };\n" +
            "  const updateCard = () => {\n" +
            "    const u = state.update || {};\n" +
            "    const v = esc(u.version);\n" +
            "    const UPD = {\n" +
            "      idle: ['', 'refresh', 'Updates', 'Last checked at launch', 'Check for updates'],\n" +
            "      checking: ['', 'refresh', 'Checking for updates', 'Checking GitHub releases\u2026', 'Checking\u2026'],\n" +
            "      current: ['good', 'check', 'Up to date', 'You\u2019re on the latest version', 'Check again'],\n" +
            "      available: ['hot', 'up', 'Update available', 'v' + v + ' is ready to install', 'Update now'],\n" +
            "      updating: ['hot', 'up', 'Installing v' + v, 'Downloading \u00B7 BlitzBlock will restart', ''],\n" +
            "      error: ['bad', 'warn', 'Update check failed', esc(u.message), 'Retry'],\n" +
            "      failed: ['bad', 'warn', 'Update failed', esc(u.message), 'Retry']\n" +
            "    };\n" +
            "    const s = UPD[u.status] || UPD.idle;\n" +
            "    const busy = u.status === 'checking', primary = u.status === 'available';\n" +
            "    const btn = !s[4] ? '' : '<button type=\"button\" class=\"bb-upd-btn' + (primary ? ' primary' : '') + '\" id=\"bb-upd-btn\"' + (busy ? ' disabled' : '') + '>' +\n" +
            "      (busy ? '<span class=\"bb-upd-spin\"></span>' : '') + (primary ? UPD_ICONS.up : '') + s[4] + '</button>';\n" +
            "    return '<div class=\"bb-upd-card ' + s[0] + '\"><span class=\"bb-upd-disc\">' + UPD_ICONS[s[1]] + '</span>' +\n" +
            "      '<div class=\"bb-upd-txt\"><b>' + s[2] + '</b><span class=\"bb-pop-muted\">' + s[3] + '</span>' +\n" +
            "      (u.status === 'updating' ? '<div class=\"bb-upd-bar\"><i></i></div>' : '') + '</div>' + btn + '</div>';\n" +
            "  };\n" +
            "  const closeAdOnlyConfirm = (restoreFocus) => {\n" +
            "    const m = document.getElementById('bb-adonly-modal');\n" +
            "    if (m) m.classList.remove('open');\n" +
            "    if (restoreFocus) { const sw = document.getElementById('bb-sw-adonly'); if (sw) sw.focus(); }\n" +
            "  };\n" +
            "  const setAdOnlyMode = (on) => {\n" +
            "    state.adOnly = !!on;\n" +
            "    if (state.adOnly) {\n" +
            "      const tp = document.getElementById('bb-theme-pop'); if (tp) tp.classList.remove('open');\n" +
            "      const em = document.getElementById('bb-ext-menu'); if (em) em.classList.remove('open');\n" +
            "      const igp = document.getElementById('bb-ig-enc-pop'); if (igp) igp.classList.remove('open');\n" +
            "    }\n" +
            "    sendAction('setAdOnly', state.adOnly);\n" +
            "    applyStyles();\n" +
            "    applyMute();\n" +
            "    renderAll();\n" +
            "    runLolScanNow();\n" +
            "  };\n" +
            "  const openAdOnlyConfirm = () => {\n" +
            "    if (!document.body) return;\n" +
            "    let m = document.getElementById('bb-adonly-modal');\n" +
            "    if (!m) {\n" +
            "      m = document.createElement('div'); m.id = 'bb-adonly-modal';\n" +
            "      m.setAttribute('role', 'dialog'); m.setAttribute('aria-modal', 'true');\n" +
            "      m.setAttribute('aria-labelledby', 'bb-adonly-dlg-title'); m.setAttribute('aria-describedby', 'bb-adonly-dlg-desc');\n" +
            "      m.innerHTML =\n" +
            "        '<div class=\"bb-dlg-card\">' +\n" +
            "          '<div class=\"bb-dlg-title\" id=\"bb-adonly-dlg-title\">Switch to ad-blocking only?</div>' +\n" +
            "          '<p class=\"bb-dlg-body\" id=\"bb-adonly-dlg-desc\">Turns off themes, custom CSS, audio mute, external profile links, Encounters, Team Health, live mini-HUD, and LCU automation.</p>' +\n" +
            "          '<p class=\"bb-dlg-note\">Ad blocking stays on. Your saved settings stay intact and return if you turn this off.</p>' +\n" +
            "          '<div class=\"bb-dlg-actions\">' +\n" +
            "            '<button type=\"button\" class=\"bb-upd-btn\" id=\"bb-adonly-cancel\">Cancel</button>' +\n" +
            "            '<button type=\"button\" class=\"bb-upd-btn primary\" id=\"bb-adonly-confirm\">Turn on</button>' +\n" +
            "          '</div>' +\n" +
            "        '</div>';\n" +
            "      m.onclick = (ev) => { if (ev.target === m) closeAdOnlyConfirm(true); };\n" +
            "      m.querySelector('#bb-adonly-cancel').onclick = () => closeAdOnlyConfirm(true);\n" +
            "      m.querySelector('#bb-adonly-confirm').onclick = () => { closeAdOnlyConfirm(false); setAdOnlyMode(true); const sw = document.getElementById('bb-sw-adonly'); if (sw) sw.focus(); };\n" +
            "      document.body.append(m);\n" +
            "    }\n" +
            "    m.classList.add('open');\n" +
            "    const cancelBtn = m.querySelector('#bb-adonly-cancel');\n" +
            "    if (cancelBtn) cancelBtn.focus();\n" +
            "  };\n" +
            "  const renderDashboard = () => {\n" +
            "    let pop = document.getElementById('bb-dashboard-pop');\n" +
            "    if (!pop && document.body) {\n" +
            "      pop = document.createElement('div'); pop.id = 'bb-dashboard-pop'; pop.className = 'bb-popover';\n" +
            "      document.body.append(pop);\n" +
            "    }\n" +
            "    if (!pop) return;\n" +
            "    const lcu = state.league || {};\n" +
            "    const adOnly = !!state.adOnly;\n" +
            "    const disAttr = adOnly ? ' disabled tabindex=\"-1\"' : '';\n" +
            "    const blitzVer = readBlitzVersion();\n" +
            "    const metaVer = (blitzVer ? 'Blitz ' + blitzVer + ' \u00B7 ' : '') + 'filters v' + state.filterVersion;\n" +
            "    const lcuPhaseText = adOnly ? '\u25CB Paused' : (lcu.lcuConnected ? '\u25CF ' + esc(lcu.lcuPhase || 'Connected') : '\u25CB Disconnected');\n" +
            "    pop.innerHTML =\n" +
            "      '<div class=\"bb-pop-head\">' +\n" +
            "        '<span class=\"bb-pop-title\">\u26A1 BlitzBlock <span class=\"bb-pop-badge\">v' + state.version + '</span></span>' +\n" +
            "        '<span class=\"bb-pop-muted\">' + metaVer + '</span>' +\n" +
            "      '</div>' +\n" +
            "      updateCard() +\n" +
            "      '<div class=\"bb-stat-grid\">' +\n" +
            "        '<div class=\"bb-stat-box\"><div class=\"bb-stat-num\">' + state.blockedCount + '</div><div class=\"bb-stat-lbl\">Requests blocked</div></div>' +\n" +
            "        '<div class=\"bb-stat-box\"><div class=\"bb-stat-num\">' + countHiddenPromos() + '</div><div class=\"bb-stat-lbl\">Promos hidden</div></div>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-toggle-row\">' +\n" +
            "        '<div><div>Ad &amp; promo filter</div><small>' + (state.paused ? 'Paused for this session' : 'Network + CSS rules') + '</small></div>' +\n" +
            "        '<button type=\"button\" class=\"bb-switch ' + (!state.paused ? 'on' : '') + '\" id=\"bb-sw-filter\" role=\"switch\" aria-checked=\"' + (!state.paused ? 'true' : 'false') + '\" aria-label=\"Toggle filter\"></button>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-extras-block' + (adOnly ? ' bb-extras-off' : '') + '\"' + (adOnly ? ' aria-disabled=\"true\"' : '') + '>' +\n" +
            "        '<div class=\"bb-toggle-row\">' +\n" +
            "          '<div><div>Mute Blitz audio</div><small>Silences stray video ads</small></div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (state.muted ? 'on' : '') + '\" id=\"bb-sw-mute\" aria-label=\"Toggle mute\"' + disAttr + '></button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-lcu-head\">' +\n" +
            "          '<span>League Client (LCU)</span>' +\n" +
            "          '<span class=\"bb-lcu-phase ' + (!adOnly && lcu.lcuConnected ? '' : 'off') + '\">' + lcuPhaseText + '</span>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-toggle-row\">' +\n" +
            "          '<div><div>Auto-focus on Champ Select</div><small>Brings BlitzBlock up &amp; post-game</small></div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (state.lcuAutoFocus ? 'on' : '') + '\" id=\"bb-sw-lcu-focus\" aria-label=\"Toggle auto-focus\"' + disAttr + '></button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-toggle-row\">' +\n" +
            "          '<div><div>Minimize during active game</div><small>Saves GPU/RAM while in match</small></div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (state.lcuMinimizeInGame ? 'on' : '') + '\" id=\"bb-sw-lcu-min\" aria-label=\"Toggle minimize in game\"' + disAttr + '></button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-toggle-row\">' +\n" +
            "          '<div><div>Auto-accept queue</div><small>Clicks Ready Check via local LCU</small></div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (state.lcuAutoAccept ? 'on' : '') + '\" id=\"bb-sw-lcu-accept\" aria-label=\"Toggle auto-accept\"' + disAttr + '></button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-toggle-row\">' +\n" +
            "          '<div><div>Live mini-HUD (2999)</div><small>CS/min &amp; gold floating widget</small></div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (state.liveHudEnabled ? 'on' : '') + '\" id=\"bb-sw-live-hud\" aria-label=\"Toggle live mini-HUD\"' + disAttr + '></button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-toggle-row\">' +\n" +
            "          '<div><div>Auto post-game jump</div><small>Focus Blitz when Nexus falls</small></div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (state.liveAutoPostGame ? 'on' : '') + '\" id=\"bb-sw-live-pg\" aria-label=\"Toggle auto post-game\"' + disAttr + '></button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-pop-foot\">' +\n" +
            "          '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-open-css\"' + disAttr + '>custom.css \u00B7 auto-reload</button>' +\n" +
            "          '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-reload-css\"' + disAttr + '>Reload CSS</button>' +\n" +
            "        '</div>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-adonly-row\">' +\n" +
            "        '<div><div>Ad-blocking only</div><small>' + (adOnly ? 'Extras paused \u00B7 saved settings kept' : 'Turn off themes, LCU, HUD &amp; Encounters') + '</small></div>' +\n" +
            "        '<button type=\"button\" class=\"bb-switch ' + (adOnly ? 'on' : '') + '\" id=\"bb-sw-adonly\" role=\"switch\" aria-checked=\"' + (adOnly ? 'true' : 'false') + '\" aria-label=\"Ad-blocking only\"></button>' +\n" +
            "      '</div>';\n" +
            "    pop.querySelector('#bb-sw-filter').onclick = () => { state.paused = !state.paused; applyStyles(); renderAll(); sendAction('setPaused', state.paused); };\n" +
            "    pop.querySelector('#bb-sw-mute').onclick = () => { if (state.adOnly) return; state.muted = !state.muted; applyMute(); renderAll(); sendAction('setMuted', state.muted); };\n" +
            "    pop.querySelector('#bb-sw-lcu-focus').onclick = () => { if (state.adOnly) return; state.lcuAutoFocus = !state.lcuAutoFocus; renderAll(); sendAction('setLcuAutoFocus', state.lcuAutoFocus); };\n" +
            "    pop.querySelector('#bb-sw-lcu-min').onclick = () => { if (state.adOnly) return; state.lcuMinimizeInGame = !state.lcuMinimizeInGame; renderAll(); sendAction('setLcuMinimizeInGame', state.lcuMinimizeInGame); };\n" +
            "    pop.querySelector('#bb-sw-lcu-accept').onclick = () => { if (state.adOnly) return; state.lcuAutoAccept = !state.lcuAutoAccept; renderAll(); sendAction('setLcuAutoAccept', state.lcuAutoAccept); };\n" +
            "    pop.querySelector('#bb-sw-live-hud').onclick = () => { if (state.adOnly) return; state.liveHudEnabled = !state.liveHudEnabled; renderAll(); sendAction('setLiveHudEnabled', state.liveHudEnabled); };\n" +
            "    pop.querySelector('#bb-sw-live-pg').onclick = () => { if (state.adOnly) return; state.liveAutoPostGame = !state.liveAutoPostGame; renderAll(); sendAction('setLiveAutoPostGame', state.liveAutoPostGame); };\n" +
            "    pop.querySelector('#bb-reload-css').onclick = () => { if (state.adOnly) return; sendAction('reloadCustomCss', ''); };\n" +
            "    pop.querySelector('#bb-open-css').onclick = () => { if (state.adOnly) return; sendAction('openCustomCss', ''); };\n" +
            "    pop.querySelector('#bb-sw-adonly').onclick = () => { if (state.adOnly) setAdOnlyMode(false); else openAdOnlyConfirm(); };\n" +
            "    const ub = pop.querySelector('#bb-upd-btn');\n" +
            "    if (ub) ub.onclick = () => {\n" +
            "      const u = state.update || {};\n" +
            "      if (u.status === 'available') { state.update = { status: 'updating', version: u.version }; renderAll(); sendAction('applyUpdate', ''); }\n" +
            "      else { state.update = { status: 'checking' }; renderAll(); sendAction('checkUpdate', ''); }\n" +
            "    };\n" +
            "  };\n" +
            "  const renderThemePop = () => {\n" +
            "    let pop = document.getElementById('bb-theme-pop');\n" +
            "    if (!pop && document.body) {\n" +
            "      pop = document.createElement('div'); pop.id = 'bb-theme-pop'; pop.className = 'bb-popover';\n" +
            "      document.body.append(pop);\n" +
            "    }\n" +
            "    if (!pop) return;\n" +
            "    const cards = THEMES.map(t => {\n" +
            "      const sel = t.id === state.theme;\n" +
            "      const rightBadge = sel ? '<span class=\"bb-theme-check\">\u2713</span>' : (t.isNew ? '<span class=\"bb-new-tag\">New</span>' : '');\n" +
            "      return '<button type=\"button\" class=\"bb-theme-card ' + (sel ? 'selected' : '') + '\" data-bb-theme=\"' + t.id + '\">' +\n" +
            "        '<div class=\"bb-theme-bar\" style=\"background:' + t.bg + '\">' +\n" +
            "          '<span class=\"bb-theme-dot\" style=\"background:' + t.surface + '\"></span>' +\n" +
            "          '<span class=\"bb-theme-dot\" style=\"background:' + t.border + '\"></span>' +\n" +
            "          '<span class=\"bb-theme-pill\" style=\"background:' + t.accent + '\"></span>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-theme-name\"><span>' + t.name + '</span>' + rightBadge + '</div>' +\n" +
            "        '<div class=\"bb-theme-sub\">' + t.sub + '</div>' +\n" +
            "      '</button>';\n" +
            "    }).join('');\n" +
            "    pop.innerHTML =\n" +
            "      '<div class=\"bb-pop-head\">' +\n" +
            "        '<span class=\"bb-pop-title\">Themes <span class=\"bb-pop-badge\">' + THEMES.length + ' built-in</span></span>' +\n" +
            "        '<span class=\"bb-pop-muted\">Click to apply</span>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-theme-grid\">' + cards + '</div>' +\n" +
            "      '<div class=\"bb-pop-foot\">' +\n" +
            "        '<span class=\"bb-pop-muted\">custom.css \u00B7 watched</span>' +\n" +
            "        '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-edit-css\">Edit custom.css</button>' +\n" +
            "      '</div>';\n" +
            "    pop.querySelectorAll('[data-bb-theme]').forEach(btn => {\n" +
            "      btn.onclick = () => { state.theme = btn.dataset.bbTheme; renderAll(); sendAction('setTheme', state.theme); };\n" +
            "    });\n" +
            "    pop.querySelector('#bb-edit-css').onclick = () => sendAction('openCustomCss', '');\n" +
            "  };\n" +
            "  const ensureControls = () => {\n" +
            "    const ver = document.querySelector('.app-version');\n" +
            "    if (ver) {\n" +
            "      let pill = document.getElementById('bb-ver-pill');\n" +
            "      if (!pill) {\n" +
            "        pill = document.createElement('button'); pill.id = 'bb-ver-pill'; pill.type = 'button'; pill.className = 'bb-ver-pill';\n" +
            "        pill.innerHTML = '<span class=\"bb-ver-dot\"></span><span class=\"bb-ver-txt\"></span><span class=\"bb-ver-tag\">ADS ONLY</span>';\n" +
            "        pill.onclick = (e) => {\n" +
            "          e.stopPropagation();\n" +
            "          const tp = document.getElementById('bb-theme-pop'); if (tp) tp.classList.remove('open');\n" +
            "          renderDashboard();\n" +
            "          const dp = document.getElementById('bb-dashboard-pop');\n" +
            "          if (dp) { dp.classList.toggle('open'); if (dp.classList.contains('open')) positionPopover(dp, pill); }\n" +
            "        };\n" +
            "      }\n" +
            "      if (!pill.isConnected) ver.append(pill);\n" +
            "      const vdot = pill.querySelector('.bb-ver-dot');\n" +
            "      const vtxt = pill.querySelector('.bb-ver-txt');\n" +
            "      const vtag = pill.querySelector('.bb-ver-tag');\n" +
            "      if (vdot) vdot.classList.toggle('paused', !!state.paused);\n" +
            "      if (vtag) vtag.classList.toggle('show', !!state.adOnly);\n" +
            "      const wantTxt = 'BB v' + state.version;\n" +
            "      if (vtxt && vtxt.textContent !== wantTxt) vtxt.textContent = wantTxt;\n" +
            "    }\n" +
            "    if (state.adOnly) {\n" +
            "      const exBtn = document.getElementById('bb-theme-trigger'); if (exBtn) exBtn.remove();\n" +
            "      const tp = document.getElementById('bb-theme-pop'); if (tp) tp.classList.remove('open');\n" +
            "      return;\n" +
            "    }\n" +
            "    const changelog = document.querySelector('.app-actions button.changelog-button');\n" +
            "    const slot = changelog ? changelog.parentElement : null;\n" +
            "    if (slot) {\n" +
            "      let btn = document.getElementById('bb-theme-trigger');\n" +
            "      if (!btn) {\n" +
            "        btn = document.createElement('button'); btn.id = 'bb-theme-trigger'; btn.type = 'button';\n" +
            "        btn.className = 'bb-theme-trigger'; btn.title = 'BlitzBlock Themes'; btn.setAttribute('aria-label', 'BlitzBlock Themes');\n" +
            "        btn.innerHTML = '<span class=\"bb-swatch-dot\"></span>';\n" +
            "        btn.onclick = (e) => {\n" +
            "          e.stopPropagation();\n" +
            "          const dp = document.getElementById('bb-dashboard-pop'); if (dp) dp.classList.remove('open');\n" +
            "          renderThemePop();\n" +
            "          const tp = document.getElementById('bb-theme-pop');\n" +
            "          if (tp) { tp.classList.toggle('open'); if (tp.classList.contains('open')) positionPopover(tp, btn); }\n" +
            "        };\n" +
            "      }\n" +
            "      if (!btn.isConnected) slot.append(btn);\n" +
            "      const active = THEMES.find(t => t.id === state.theme) || THEMES[1];\n" +
            "      const dot = btn.querySelector('.bb-swatch-dot');\n" +
            "      if (dot) dot.style.background = 'conic-gradient(' + active.accent + ' 0 180deg, ' + active.surface + ' 180deg 360deg)';\n" +
            "    }\n" +
            "  };\n" +
            "  const openExtMenu = (anchor, reg, name, tag, multiNames) => {\n" +
            "    let menu = document.getElementById('bb-ext-menu');\n" +
            "    if (!menu && document.body) { menu = document.createElement('div'); menu.id = 'bb-ext-menu'; document.body.append(menu); }\n" +
            "    if (!menu) return;\n" +
            "    const defId = state.defaultSite || 'opgg';\n" +
            "    let html = SITES.map(s => '<button type=\"button\" class=\"bb-ext-item\" data-site=\"' + s.id + '\"><span>' + s.label + '</span>' + (s.id === defId ? '<span class=\"bb-pop-badge\">Default</span>' : '<span class=\"bb-pop-muted\">Set default</span>') + '</button>').join('');\n" +
            "    if (multiNames && multiNames.length >= 2) {\n" +
            "      html += '<button type=\"button\" class=\"bb-ext-item\" data-multi=\"1\" style=\"border-top:1px solid hsla(var(--shade5-hsl)/1);margin-top:3px;\"><span>\u2197 Multi-Search (' + multiNames.length + ')</span></button>';\n" +
            "    }\n" +
            "    menu.innerHTML = html;\n" +
            "    menu.querySelectorAll('[data-site]').forEach(b => {\n" +
            "      b.onclick = (ev) => {\n" +
            "        ev.stopPropagation();\n" +
            "        const s = SITES.find(x => x.id === b.dataset.site) || SITES[0];\n" +
            "        state.defaultSite = s.id;\n" +
            "        sendAction('setDefaultSite', s.id);\n" +
            "        sendAction('openExternalUrl', s.build(reg, name, tag));\n" +
            "        menu.classList.remove('open');\n" +
            "      };\n" +
            "    });\n" +
            "    const mb = menu.querySelector('[data-multi]');\n" +
            "    if (mb) mb.onclick = (ev) => {\n" +
            "      ev.stopPropagation();\n" +
            "      sendAction('openExternalUrl', 'https://www.op.gg/multisearch/' + encodeURIComponent(reg) + '?summoners=' + encodeURIComponent(multiNames.join(',')));\n" +
            "      menu.classList.remove('open');\n" +
            "    };\n" +
            "    menu.classList.add('open');\n" +
            "    positionPopover(menu, anchor);\n" +
            "  };\n" +
            "  const parseProfilePath = (p) => {\n" +
            "    const m = (p || '').match(/\\/lol\\/profile\\/([^\\/]+)\\/([^\\/?#]+)(?:\\/([^?#]*))?/i);\n" +
            "    if (!m) return null;\n" +
            "    const rawReg = m[1].toUpperCase();\n" +
            "    const reg = m[1].toLowerCase().replace(/1$/, '');\n" +
            "    const raw = decodeURIComponent(m[2]);\n" +
            "    const parts = raw.split('-');\n" +
            "    const tag = parts.length > 1 ? parts.pop() : reg.toUpperCase();\n" +
            "    const name = parts.join('-');\n" +
            "    const subPath = (m[3] || '').replace(/\\/+$/, '');\n" +
            "    const encKey = (rawReg + '/' + name + '#' + tag).toLowerCase();\n" +
            "    return { rawReg, reg, raw, name, tag, subPath, encKey, key: (reg + '/' + raw).toLowerCase() };\n" +
            "  };\n" +
            "  const makeExtSplit = (reg, name, tag, multiNames, id) => {\n" +
            "    const defSite = SITES.find(s => s.id === state.defaultSite) || SITES[0];\n" +
            "    const wrap = document.createElement('span'); wrap.className = 'bb-ext-split';\n" +
            "    if (id) wrap.id = id;\n" +
            "    const b1 = document.createElement('button'); b1.type = 'button'; b1.className = 'bb-ext-main'; b1.textContent = defSite.label;\n" +
            "    b1.onclick = (e) => { e.preventDefault(); e.stopPropagation(); const s = SITES.find(x => x.id === state.defaultSite) || SITES[0]; sendAction('openExternalUrl', s.build(reg, name, tag)); };\n" +
            "    const b2 = document.createElement('button'); b2.type = 'button'; b2.className = 'bb-ext-caret'; b2.textContent = '\u25BE'; b2.setAttribute('aria-label', 'More sites');\n" +
            "    b2.onclick = (e) => { e.preventDefault(); e.stopPropagation(); openExtMenu(b2, reg, name, tag, multiNames); };\n" +
            "    wrap.append(b1, b2);\n" +
            "    return wrap;\n" +
            "  };\n" +
            "  const findProfileTagEl = (name, tag) => {\n" +
            "    const wantTag = '#' + tag.toLowerCase();\n" +
            "    const wantName = name.toLowerCase();\n" +
            "    const skipSel = '#bb-health-wrap, #bb-dashboard-pop, #bb-theme-pop, #bb-ext-menu, nav, aside, [role=\"tablist\"], [role=\"navigation\"]';\n" +
            "    let fallback = null, combined = null;\n" +
            "    const els = document.querySelectorAll('span, div, p, h1, h2, h3, strong, small');\n" +
            "    for (const el of els) {\n" +
            "      if (el.children.length > 2 || el.closest(skipSel)) continue;\n" +
            "      const rawTxt = (el.textContent || '').trim().toLowerCase();\n" +
            "      if (!rawTxt) continue;\n" +
            "      const normTxt = rawTxt.replace(/\\s+/g, '');\n" +
            "      const r = el.getBoundingClientRect();\n" +
            "      if (r.width === 0 || r.height === 0 || r.top > 480) continue;\n" +
            "      if (normTxt === wantTag) {\n" +
            "        let anc = el.parentElement;\n" +
            "        for (let i = 0; i < 3 && anc && anc !== document.body; i++, anc = anc.parentElement) {\n" +
            "          if ((anc.textContent || '').toLowerCase().includes(wantName)) return el;\n" +
            "        }\n" +
            "        if (!fallback) fallback = el;\n" +
            "      } else if (!combined && el.children.length === 0 && rawTxt.endsWith(wantTag) && rawTxt.includes(wantName) && rawTxt.length <= wantName.length + wantTag.length + 8) {\n" +
            "        combined = el;\n" +
            "      }\n" +
            "    }\n" +
            "    return fallback || combined;\n" +
            "  };\n" +
            "  const enhanceExternalLinks = () => {\n" +
            "    if (state.adOnly) {\n" +
            "      document.querySelectorAll('.bb-ext-split').forEach(el => el.remove());\n" +
            "      document.querySelectorAll('a[data-bb-ext]').forEach(a => a.removeAttribute('data-bb-ext'));\n" +
            "      const em = document.getElementById('bb-ext-menu'); if (em) em.classList.remove('open');\n" +
            "      return;\n" +
            "    }\n" +
            "    const curProfile = parseProfilePath(location.pathname || '');\n" +
            "    const foundSet = new Set();\n" +
            "    document.querySelectorAll('a[href*=\"/lol/profile/\"]').forEach(a => {\n" +
            "      const info = parseProfilePath(a.getAttribute('href') || '');\n" +
            "      if (info && !info.subPath) foundSet.add(info.name + '#' + info.tag);\n" +
            "    });\n" +
            "    const found = Array.from(foundSet).slice(0, 5);\n" +
            "    const existingProf = document.getElementById('bb-profile-ext');\n" +
            "    if (!curProfile) {\n" +
            "      if (existingProf) existingProf.remove();\n" +
            "    } else {\n" +
            "      if (existingProf && existingProf.dataset.bbProfileKey !== curProfile.key) existingProf.remove();\n" +
            "      const liveProf = document.getElementById('bb-profile-ext');\n" +
            "      if (!liveProf || !liveProf.isConnected) {\n" +
            "        const tagEl = findProfileTagEl(curProfile.name, curProfile.tag);\n" +
            "        if (tagEl) {\n" +
            "          const wrap = makeExtSplit(curProfile.reg, curProfile.name, curProfile.tag, found, 'bb-profile-ext');\n" +
            "          wrap.dataset.bbProfileKey = curProfile.key;\n" +
            "          wrap.style.marginTop = '0';\n" +
            "          tagEl.insertAdjacentElement('afterend', wrap);\n" +
            "        }\n" +
            "      }\n" +
            "    }\n" +
            "    const links = document.querySelectorAll('a[href*=\"/lol/profile/\"]:not([data-bb-ext])');\n" +
            "    links.forEach(a => {\n" +
            "      a.setAttribute('data-bb-ext', '1');\n" +
            "      const info = parseProfilePath(a.getAttribute('href') || '');\n" +
            "      if (!info || info.subPath) return;\n" +
            "      if (!(a.textContent || '').trim()) return;\n" +
            "      if (a.closest('nav, aside, [role=\"tablist\"], [role=\"navigation\"], #bb-enc-panel, #bb-ig-enc-pop')) return;\n" +
            "      if (curProfile && info.key === curProfile.key) return;\n" +
            "      if (a.nextElementSibling && a.nextElementSibling.classList.contains('bb-ext-split')) return;\n" +
            "      a.insertAdjacentElement('afterend', makeExtSplit(info.reg, info.name, info.tag, found));\n" +
            "    });\n" +
            "    const defSite = SITES.find(s => s.id === state.defaultSite) || SITES[0];\n" +
            "    document.querySelectorAll('.bb-ext-main').forEach(b => { if (b.textContent !== defSite.label) b.textContent = defSite.label; });\n" +
            "  };\n" +
            "  const scoreGrade = (s) => s >= 80 ? 'Strong' : (s >= 65 ? 'Solid' : (s >= 52 ? 'Shaky' : 'Rough'));\n" +
            "  const scoreCol = (s) => s >= 78 ? '#4ade80' : (s < 58 ? '#f87171' : '#fbbf24');\n" +
            "  const scoreCls = (s) => s >= 78 ? 'good' : (s < 58 ? 'bad' : 'warn');\n" +
            "  const findPlayerCard = (link) => {\n" +
            "    let el = link.parentElement, best = null;\n" +
            "    for (let i = 0; i < 6 && el && el !== document.body; i++, el = el.parentElement) {\n" +
            "      const cnt = el.querySelectorAll('a[href*=\"/lol/profile/\"]').length;\n" +
            "      if (cnt === 1 && (el.textContent || '').trim().length >= 25) best = el;\n" +
            "      else if (cnt > 1) break;\n" +
            "    }\n" +
            "    return best;\n" +
            "  };\n" +
            "  const evalInGamePlayer = (name, txt) => {\n" +
            "    let score = 65;\n" +
            "    const notes = [];\n" +
            "    const wrM = txt.match(/(\\d{1,3})%\\s*WR/i);\n" +
            "    const gamesM = txt.match(/(\\d+)\\s*Games?/i);\n" +
            "    const kdaM = txt.match(/(\\d+(?:\\.\\d+)?)\\s*KDA/i);\n" +
            "    const mastM = txt.match(/Mastery\\s*(\\d+)/i);\n" +
            "    const wr = wrM ? parseInt(wrM[1], 10) : null;\n" +
            "    const games = gamesM ? parseInt(gamesM[1], 10) : 0;\n" +
            "    const kda = kdaM ? parseFloat(kdaM[1]) : null;\n" +
            "    const mastery = mastM ? parseInt(mastM[1], 10) : null;\n" +
            "    const offRole = /off\\s*role|autofill/i.test(txt);\n" +
            "    const mainRole = /main\\s*role/i.test(txt);\n" +
            "    const lossStreak = /\\b([3-9]|1\\d)L\\b|loss streak|cold streak/i.test(txt);\n" +
            "    const winStreak = /\\b([3-9]|1\\d)W\\b|win streak|hot streak/i.test(txt);\n" +
            "    if (wr !== null && games > 0) {\n" +
            "      const conf = Math.min(1, games / 20);\n" +
            "      score += Math.max(-24, Math.min(24, (wr - 50) * 0.9 * conf));\n" +
            "      if (games >= 50 && wr >= 52) { score += 8; notes.push('OTP ' + wr + '% (' + games + 'g)'); }\n" +
            "      else if (games >= 15 && wr >= 55) { score += 5; notes.push('Strong ' + wr + '% (' + games + 'g)'); }\n" +
            "      else if (games <= 3) { score -= 7; notes.push('Low sample (' + games + 'g)'); }\n" +
            "      else { notes.push(wr + '% WR (' + games + 'g)'); }\n" +
            "    } else if (/first[- ]?time|0\\s*Games/i.test(txt)) {\n" +
            "      score -= 12; notes.push('1st-time champ');\n" +
            "    }\n" +
            "    if (mastery !== null) { if (mastery >= 20) score += 4; else if (mastery <= 3) score -= 3; }\n" +
            "    if (offRole) { score -= 10; notes.push('Off-role'); }\n" +
            "    else if (mainRole) { score += 4; }\n" +
            "    if (kda !== null) { if (kda >= 3.0) score += 5; else if (kda < 1.8) score -= 6; }\n" +
            "    if (lossStreak) { score -= 10; notes.push('Loss streak'); }\n" +
            "    else if (winStreak) { score += 5; notes.push('Hot streak'); }\n" +
            "    score = Math.round(Math.max(25, Math.min(99, score)));\n" +
            "    const meta = (wr !== null ? wr + '% WR' : 'No WR') + (games ? ' (' + games + 'g)' : '') + (kda !== null ? ' \u00B7 ' + kda + ' KDA' : '');\n" +
            "    return { name, score, meta, note: notes.slice(0, 2).join(' \u00B7 ') || (mainRole ? 'Main role' : 'Standard'), offRole, wr, games };\n" +
            "  };\n" +
            "  const evalPostGamePlayer = (name, txt) => {\n" +
            "    let score = 60;\n" +
            "    const notes = [];\n" +
            "    const kdaM = txt.match(/(\\d+)\\s*\\/\\s*(\\d+)\\s*\\/\\s*(\\d+)/);\n" +
            "    const csmM = txt.match(/(\\d+(?:\\.\\d+)?)\\s*(?:CS\\/m|cs\\/min|\\(\\d+\\.\\d+\\))/i);\n" +
            "    const mvp = /\\b(MVP|ACE)\\b/.test(txt);\n" +
            "    let kdaStr = '';\n" +
            "    if (kdaM) {\n" +
            "      const k = parseInt(kdaM[1], 10), d = parseInt(kdaM[2], 10), a = parseInt(kdaM[3], 10);\n" +
            "      const ratio = (k + a) / Math.max(1, d);\n" +
            "      kdaStr = k + '/' + d + '/' + a;\n" +
            "      if (ratio >= 4.0) { score += 18; notes.push('Carry (' + ratio.toFixed(1) + ' KDA)'); }\n" +
            "      else if (ratio >= 2.5) { score += 9; notes.push('Solid (' + ratio.toFixed(1) + ' KDA)'); }\n" +
            "      else if (ratio < 1.2) { score -= 15; notes.push('Struggled (' + ratio.toFixed(1) + ' KDA)'); }\n" +
            "      if (d >= 8) { score -= 7; notes.push(d + ' deaths'); }\n" +
            "    }\n" +
            "    if (csmM) {\n" +
            "      const cs = parseFloat(csmM[1]);\n" +
            "      if (cs >= 7.5) { score += 6; notes.push(cs + ' CS/m'); }\n" +
            "      else if (cs > 0 && cs < 5.0) score -= 4;\n" +
            "    }\n" +
            "    if (mvp) { score += 10; notes.unshift('MVP/ACE'); }\n" +
            "    score = Math.round(Math.max(25, Math.min(99, score)));\n" +
            "    return { name, score, meta: kdaStr || 'Match stats', note: notes.slice(0, 2).join(' \u00B7 ') || 'Even game', offRole: false, wr: null, games: 0 };\n" +
            "  };\n" +
            "  const updateLobbyHealth = () => {\n" +
            "    if (!document.body) return;\n" +
            "    let wrap = document.getElementById('bb-health-wrap');\n" +
            "    if (state.adOnly) {\n" +
            "      healthOpen = false;\n" +
            "      if (wrap) wrap.classList.remove('visible');\n" +
            "      return;\n" +
            "    }\n" +
            "    if (!wrap) { wrap = document.createElement('div'); wrap.id = 'bb-health-wrap'; document.body.append(wrap); }\n" +
            "    const path = location.pathname || '';\n" +
            "    const phase = (state.league && state.league.lcuPhase) || '';\n" +
            "    const isChampSelect = phase === 'ChampSelect' || /champ[-_]?select|\\/lobby/i.test(path);\n" +
            "    if (isChampSelect) { wrap.classList.remove('visible'); return; }\n" +
            "    const isPostGame = /\\/lol\\/match\\//i.test(path) || phase === 'PreEndOfGame' || phase === 'EndOfGame' || phase === 'WaitingForStats';\n" +
            "    const isInGame = !isPostGame && (phase === 'InProgress' || (state.league && state.league.liveActive) || /\\/lol\\/live|\\/live\\b/i.test(path));\n" +
            "    if (/^\\/lol\\/profile\\//i.test(path) && !isInGame && !isPostGame) { wrap.classList.remove('visible'); return; }\n" +
            "    const links = Array.from(document.querySelectorAll('a[href*=\"/lol/profile/\"]'));\n" +
            "    const players = [], seenNames = new Set();\n" +
            "    for (const a of links) {\n" +
            "      const card = findPlayerCard(a);\n" +
            "      if (!card) continue;\n" +
            "      const name = (a.textContent || '').trim();\n" +
            "      if (!name || seenNames.has(name)) continue;\n" +
            "      seenNames.add(name);\n" +
            "      const txt = (card.textContent || '').replace(/\\s+/g, ' ').trim();\n" +
            "      players.push({ name, txt });\n" +
            "      if (players.length >= 10) break;\n" +
            "    }\n" +
            "    const hasLiveCards = players.length >= 5 && players.some(p => /WR|Mastery|MAIN ROLE|OFF ROLE/i.test(p.txt));\n" +
            "    const hasPostCards = players.length >= 5 && players.some(p => /\\d+\\s*\\/\\s*\\d+\\s*\\/\\s*\\d+/.test(p.txt));\n" +
            "    const mode = isPostGame ? 'postgame' : ((isInGame || hasLiveCards) ? 'ingame' : (hasPostCards ? 'postgame' : ''));\n" +
            "    if (!mode || players.length < 5) { wrap.classList.remove('visible'); return; }\n" +
            "    const evalFn = mode === 'postgame' ? evalPostGamePlayer : evalInGamePlayer;\n" +
            "    const scored = players.map(p => evalFn(p.name, p.txt));\n" +
            "    const ally = scored.slice(0, 5);\n" +
            "    const enemy = scored.slice(5, 10);\n" +
            "    const avg = (arr) => arr.length ? Math.round(arr.reduce((s, p) => s + p.score, 0) / arr.length) : 0;\n" +
            "    const allyScore = avg(ally);\n" +
            "    const enemyScore = enemy.length ? avg(enemy) : 0;\n" +
            "    const hasEnemy = enemy.length > 0;\n" +
            "    const diff = hasEnemy ? (allyScore - enemyScore) : 0;\n" +
            "    const diffTxt = (diff >= 0 ? '+' : '') + diff;\n" +
            "    const insights = [];\n" +
            "    const aBest = ally.slice().sort((x, y) => y.score - x.score)[0];\n" +
            "    const aWeak = ally.slice().sort((x, y) => x.score - y.score)[0];\n" +
            "    if (aBest) insights.push({ col: '#4ade80', txt: (mode === 'postgame' ? 'Team MVP: ' : 'Strongest carry: ') + aBest.name + ' (' + aBest.score + ' \u00B7 ' + aBest.note + ')' });\n" +
            "    if (mode === 'ingame') {\n" +
            "      const offCnt = ally.filter(p => p.offRole).length;\n" +
            "      if (offCnt > 0) insights.push({ col: '#fbbf24', txt: offCnt + ' off-role ' + (offCnt === 1 ? 'ally' : 'allies') + ' on your team — play around your mains.' });\n" +
            "      else if (aWeak && aWeak.score < 60) insights.push({ col: '#fbbf24', txt: 'Watch lane risk: ' + aWeak.name + ' (' + aWeak.note + ')' });\n" +
            "    } else if (aWeak) {\n" +
            "      insights.push({ col: '#fbbf24', txt: 'Toughest match on your team: ' + aWeak.name + ' (' + aWeak.score + ' \u00B7 ' + aWeak.meta + ')' });\n" +
            "    }\n" +
            "    if (hasEnemy) {\n" +
            "      const eWeak = enemy.slice().sort((x, y) => x.score - y.score)[0];\n" +
            "      const eBest = enemy.slice().sort((x, y) => y.score - x.score)[0];\n" +
            "      if (mode === 'ingame' && eWeak && eWeak.score < 60) insights.push({ col: '#38bdf8', txt: 'Exploit enemy weak link: ' + eWeak.name + ' (' + eWeak.score + ' \u00B7 ' + eWeak.note + ')' });\n" +
            "      else if (eBest) insights.push({ col: '#fb7185', txt: (mode === 'postgame' ? 'Enemy top threat: ' : 'Respect enemy threat: ') + eBest.name + ' (' + eBest.score + ' \u00B7 ' + eBest.note + ')' });\n" +
            "    }\n" +
            "    const cardHtml = (p) => '<div class=\"bb-p-card\">' +\n" +
            "      '<div class=\"bb-p-head\"><strong style=\"overflow:hidden;text-overflow:ellipsis;white-space:nowrap\">' + esc(p.name) + '</strong><span class=\"bb-p-chip ' + scoreCls(p.score) + '\">' + p.score + '</span></div>' +\n" +
            "      '<div class=\"bb-pop-muted\" style=\"font-size:10px\">' + esc(p.meta) + '</div>' +\n" +
            "      '<div class=\"bb-pop-muted\" style=\"font-size:9.5px\">' + esc(p.note) + '</div>' +\n" +
            "      '<div class=\"bb-p-bar\"><div style=\"width:' + p.score + '%;background:' + scoreCol(p.score) + '\"></div></div>' +\n" +
            "    '</div>';\n" +
            "    const tot = allyScore + (hasEnemy ? enemyScore : 100 - allyScore);\n" +
            "    const pct = tot > 0 ? Math.round((allyScore / tot) * 100) : 50;\n" +
            "    wrap.classList.add('visible');\n" +
            "    wrap.innerHTML =\n" +
            "      '<button type=\"button\" class=\"bb-health-pill\" id=\"bb-health-btn\">' +\n" +
            "        '<span class=\"bb-h-ally\">Team ' + allyScore + '</span>' +\n" +
            "        (hasEnemy ? '<span class=\"bb-pop-muted\">vs</span><span class=\"bb-h-enemy\">Enemy ' + enemyScore + '</span><span class=\"bb-h-edge ' + (diff < 0 ? 'neg' : '') + '\">' + diffTxt + '</span>' : '') +\n" +
            "        '<span class=\"bb-pop-muted\">\u25BE</span>' +\n" +
            "      '</button>' +\n" +
            "      '<div class=\"bb-health-pop ' + (healthOpen ? 'open' : '') + '\">' +\n" +
            "        '<div class=\"bb-pop-head\" style=\"margin-bottom:0\">' +\n" +
            "          '<span class=\"bb-pop-title\">Match Health Breakdown</span>' +\n" +
            "          '<span class=\"bb-pop-badge\">' + (mode === 'postgame' ? 'Post-Game Eval' : 'Live Scout') + '</span>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-vs-banner\">' +\n" +
            "          '<div><div class=\"bb-pop-muted\">Team Health</div><div style=\"display:flex;align-items:baseline;gap:6px\"><span class=\"bb-vs-num bb-h-ally\">' + allyScore + '</span><span class=\"bb-p-chip ' + scoreCls(allyScore) + '\">' + scoreGrade(allyScore) + '</span></div></div>' +\n" +
            "          '<div style=\"text-align:center\">' + (hasEnemy ? '<span class=\"bb-h-edge ' + (diff < 0 ? 'neg' : '') + '\">' + diffTxt + ' Edge</span>' : '') + '</div>' +\n" +
            "          '<div style=\"text-align:right\"><div class=\"bb-pop-muted\">Enemy Team Health</div><div style=\"display:flex;align-items:baseline;justify-content:flex-end;gap:6px\">' + (hasEnemy ? '<span class=\"bb-p-chip ' + scoreCls(enemyScore) + '\">' + scoreGrade(enemyScore) + '</span><span class=\"bb-vs-num bb-h-enemy\">' + enemyScore + '</span>' : '<span class=\"bb-pop-muted\">Not visible</span>') + '</div></div>' +\n" +
            "          '<div class=\"bb-vs-bar\"><div class=\"a\" style=\"width:' + pct + '%\"></div><div class=\"e\" style=\"width:' + (100 - pct) + '%\"></div></div>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-ins-box\">' +\n" +
            "          '<div style=\"font-size:10px;font-weight:700;text-transform:uppercase;letter-spacing:0.05em;color:hsla(var(--primary-hsl)/1)\">Key Match Insights</div>' +\n" +
            "          insights.map(i => '<div class=\"bb-ins-row\"><span class=\"bb-ins-dot\" style=\"background:' + i.col + '\"></span><span>' + esc(i.txt) + '</span></div>').join('') +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-h-cols\">' +\n" +
            "          '<div style=\"display:flex;flex-direction:column;gap:5px\"><div class=\"bb-pop-muted\" style=\"font-weight:700;color:#38bdf8\">YOUR TEAM</div>' + ally.map(cardHtml).join('') + '</div>' +\n" +
            "          '<div style=\"display:flex;flex-direction:column;gap:5px\"><div class=\"bb-pop-muted\" style=\"font-weight:700;color:#fb7185\">ENEMY TEAM</div>' + (hasEnemy ? enemy.map(cardHtml).join('') : '<div class=\"bb-pop-muted\">Scroll or switch to full match view to load enemy cards.</div>') + '</div>' +\n" +
            "        '</div>' +\n" +
            "      '</div>';\n" +
            "    wrap.querySelector('#bb-health-btn').onclick = (e) => { e.stopPropagation(); healthOpen = !healthOpen; updateLobbyHealth(); };\n" +
            "  };\n" +
            "  const renderLiveHud = () => {\n" +
            "    if (!document.body) return;\n" +
            "    const l = state.league || {};\n" +
            "    let hud = document.getElementById('bb-live-hud');\n" +
            "    if (!hud) { hud = document.createElement('div'); hud.id = 'bb-live-hud'; document.body.append(hud); }\n" +
            "    if (!l.liveActive) liveDismissed = false;\n" +
            "    const showHud = Boolean(!state.adOnly && l.liveActive && state.liveHudEnabled && !liveDismissed);\n" +
            "    hud.classList.toggle('visible', showHud);\n" +
            "    if (showHud) {\n" +
            "      const mins = Math.floor((l.liveGameSeconds || 0) / 60);\n" +
            "      const secs = String((l.liveGameSeconds || 0) % 60).padStart(2, '0');\n" +
            "      const cspm = Number(l.liveCsPerMin || 0).toFixed(1);\n" +
            "      hud.innerHTML =\n" +
            "        '<div style=\"display:flex;justify-content:space-between;align-items:center;margin-bottom:5px;\">' +\n" +
            "          '<strong>Live \u00B7 ' + mins + ':' + secs + (l.liveChampion ? ' \u00B7 ' + esc(l.liveChampion) : '') + '</strong>' +\n" +
            "          '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-hud-hide\" aria-label=\"Hide HUD\">\u2715</button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-live-row\"><span class=\"bb-pop-muted\">CS/min</span><strong style=\"color:' + (Number(cspm) >= 7 ? '#4ade80' : 'inherit') + '\">' + cspm + ' / 8.0</strong></div>' +\n" +
            "        '<div class=\"bb-live-row\"><span class=\"bb-pop-muted\">Current Gold</span><strong style=\"color:hsla(var(--primary-hsl)/1)\">' + (l.liveGold || 0) + 'g</strong></div>' +\n" +
            "        '<div class=\"bb-live-row\"><span class=\"bb-pop-muted\">KDA \u00B7 CS</span><strong>' + (l.liveKills || 0) + '/' + (l.liveDeaths || 0) + '/' + (l.liveAssists || 0) + ' \u00B7 ' + (l.liveCs || 0) + '</strong></div>';\n" +
            "      hud.querySelector('#bb-hud-hide').onclick = () => { liveDismissed = true; renderLiveHud(); };\n" +
            "    }\n" +
            "    let toast = document.getElementById('bb-postgame-toast');\n" +
            "    if (!toast) { toast = document.createElement('div'); toast.id = 'bb-postgame-toast'; document.body.append(toast); }\n" +
            "    const showPg = Boolean(!state.adOnly && l.postGameRecent && state.liveAutoPostGame && !l.liveActive);\n" +
            "    toast.classList.toggle('visible', showPg);\n" +
            "    if (showPg) toast.textContent = '\u2713 Match ended \u00B7 BlitzBlock focused for Post-Game';\n" +
            "  };\n" +
            BlitzBlockEncountersUi.Script() +
            BlitzBlockInsightsUi.Script() +
            "  const runLolScanNow = () => {\n" +
            "    enhanceExternalLinks();\n" +
            "    ensureEncountersTab();\n" +
            "    ensureInsightsTab();\n" +
            "    enhanceInGameEncounters();\n" +
            "    updateLobbyHealth();\n" +
            "    renderLiveHud();\n" +
            "  };\n" +
            "  const scheduleLolScan = () => {\n" +
            "    if (lolScanTimer) return;\n" +
            "    lolScanTimer = setTimeout(() => {\n" +
            "      lolScanTimer = null;\n" +
            "      runLolScanNow();\n" +
            "    }, 450);\n" +
            "  };\n" +
            "  const renderAll = () => {\n" +
            "    ensureControls();\n" +
            "    renderLiveHud();\n" +
            "    const dp = document.getElementById('bb-dashboard-pop');\n" +
            "    if (dp && dp.classList.contains('open')) renderDashboard();\n" +
            "    const tp = document.getElementById('bb-theme-pop');\n" +
            "    if (tp && tp.classList.contains('open')) renderThemePop();\n" +
            "  };\n" +
            "  document.addEventListener('click', (e) => {\n" +
            "    const dlg = document.getElementById('bb-adonly-modal');\n" +
            "    if (dlg && dlg.classList.contains('open') && dlg.contains(e.target)) return;\n" +
            "    const dp = document.getElementById('bb-dashboard-pop');\n" +
            "    const tp = document.getElementById('bb-theme-pop');\n" +
            "    const em = document.getElementById('bb-ext-menu');\n" +
            "    const igp = document.getElementById('bb-ig-enc-pop');\n" +
            "    if (dp && dp.classList.contains('open') && !dp.contains(e.target) && !e.target.closest('#bb-ver-pill')) dp.classList.remove('open');\n" +
            "    if (tp && tp.classList.contains('open') && !tp.contains(e.target) && !e.target.closest('#bb-theme-trigger')) tp.classList.remove('open');\n" +
            "    if (em && em.classList.contains('open') && !em.contains(e.target) && !e.target.closest('.bb-ext-caret')) em.classList.remove('open');\n" +
            "    if (igp && igp.classList.contains('open') && !igp.contains(e.target) && !e.target.closest('.bb-ig-enc')) igp.classList.remove('open');\n" +
            "    const hw = document.getElementById('bb-health-wrap');\n" +
            "    if (healthOpen && hw && !hw.contains(e.target)) { healthOpen = false; updateLobbyHealth(); }\n" +
            "  }, true);\n" +
            "  document.addEventListener('keydown', (e) => {\n" +
            "    if (e.key !== 'Escape') return;\n" +
            "    const dlg = document.getElementById('bb-adonly-modal');\n" +
            "    if (dlg && dlg.classList.contains('open')) { e.stopPropagation(); closeAdOnlyConfirm(true); return; }\n" +
            "    const dp = document.getElementById('bb-dashboard-pop'); if (dp) dp.classList.remove('open');\n" +
            "    const tp = document.getElementById('bb-theme-pop'); if (tp) tp.classList.remove('open');\n" +
            "    const em = document.getElementById('bb-ext-menu'); if (em) em.classList.remove('open');\n" +
            "    const igp = document.getElementById('bb-ig-enc-pop'); if (igp) igp.classList.remove('open');\n" +
            "    if (healthOpen) { healthOpen = false; updateLobbyHealth(); }\n" +
            "  }, true);\n" +
            "  window.__blitzBlockSync = (next) => {\n" +
            "    const prevAdOnly = !!state.adOnly;\n" +
            "    state = Object.assign({}, state, next);\n" +
            "    applyStyles();\n" +
            "    applyMute();\n" +
            "    renderAll();\n" +
            "    if (!!state.adOnly !== prevAdOnly) runLolScanNow();\n" +
            "  };\n" +
            "  const restore = () => { applyStyles(); applyMute(); ensureControls(); scheduleLolScan(); };\n" +
            "  new MutationObserver(restore).observe(document, { childList: true, subtree: true });\n" +
            "  restore();\n" +
            "})()";
    }
}
