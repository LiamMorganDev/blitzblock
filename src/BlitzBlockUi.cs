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
            case "dracula": // Ionia Blossom: sakura twilight mulberry, lantern ivory & spirit blossom pink
                return BuildRootTheme(
                    "340deg 45% 96%", "328deg 26% 78%", "322deg 22% 66%", "318deg 18% 49%",
                    "314deg 22% 33%", "312deg 26% 24%", "310deg 30% 15%", "308deg 32% 12%",
                    "306deg 34% 9%", "304deg 36% 7%", "302deg 40% 5%", "306deg 34% 9%",
                    "338deg 88% 76%", "338deg 92% 83%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 65% 45% at 88% 0%, hsla(338deg 88% 70% / 0.08), transparent 68%), radial-gradient(ellipse 55% 40% at 12% 100%, hsla(165deg 52% 45% / 0.045), transparent 66%) !important; background-attachment: fixed !important; }\n");
            case "emerald": // Shadow Isles: decayed crypt ash-slate & bottom-up Black Mist spectral teal
                return BuildRootTheme(
                    "174deg 28% 94%", "184deg 16% 74%", "188deg 16% 62%", "192deg 14% 46%",
                    "194deg 18% 30%", "192deg 26% 20%", "194deg 30% 13%", "195deg 32% 10%",
                    "196deg 34% 7%", "198deg 38% 5%", "200deg 42% 3%", "196deg 34% 6%",
                    "171deg 76% 52%", "171deg 82% 62%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 90% 44% at 50% 100%, hsla(171deg 82% 46% / 0.09), transparent 72%) !important; background-attachment: fixed !important; }\n");
            case "oled": // The Void: true #000000 OLED abyss & bioluminescent Void plasma violet-magenta
                return BuildRootTheme(
                    "290deg 30% 97%", "286deg 18% 76%", "284deg 16% 62%", "282deg 14% 46%",
                    "282deg 22% 26%", "284deg 30% 18%", "282deg 28% 8%", "282deg 28% 5%",
                    "0deg 0% 0%", "0deg 0% 0%", "0deg 0% 0%", "282deg 34% 3%",
                    "292deg 88% 69%", "292deg 94% 78%",
                    ".app-drag-bar { box-shadow: inset 0 1px 0 hsla(292deg 88% 69% / 0.24) !important; }\n");
            case "hextech": // Piltover Hextech: official LoL #010A13/#091428 navy, antique brass trim & Minion Cream
                return BuildRootTheme(
                    "40deg 52% 88%", "40deg 34% 72%", "38deg 24% 60%", "208deg 24% 46%",
                    "39deg 32% 33%", "39deg 38% 25%", "208deg 58% 13%", "210deg 62% 10%",
                    "211deg 66% 7%", "212deg 74% 5%", "214deg 85% 3%", "211deg 66% 8%",
                    "41deg 62% 57%", "41deg 70% 66%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 60% 42% at 10% 0%, hsla(175deg 90% 41% / 0.055), transparent 68%), radial-gradient(ellipse 55% 40% at 92% 100%, hsla(41deg 62% 54% / 0.06), transparent 68%) !important; background-attachment: fixed !important; }\n");
            case "zaun": // Zaun Chemtech: industrial undercity sump soot & volatile chem-green
                return BuildRootTheme(
                    "105deg 24% 94%", "138deg 14% 74%", "148deg 14% 61%", "152deg 12% 46%",
                    "150deg 14% 30%", "148deg 18% 21%", "154deg 18% 12%", "156deg 18% 9%",
                    "158deg 18% 7%", "160deg 20% 5%", "162deg 22% 3%", "158deg 18% 7%",
                    "108deg 80% 58%", "108deg 86% 68%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 70% 42% at 15% 100%, hsla(108deg 84% 52% / 0.075), transparent 70%), radial-gradient(ellipse 50% 36% at 90% 8%, hsla(288deg 70% 56% / 0.045), transparent 65%) !important; background-attachment: fixed !important; }\n");
            case "nord": // Freljord Frost: deep glacial fjord navy, fresh snow & crystalline True Ice
                return BuildRootTheme(
                    "202deg 55% 96%", "204deg 32% 78%", "206deg 24% 64%", "208deg 22% 49%",
                    "208deg 28% 34%", "206deg 36% 24%", "210deg 38% 15%", "212deg 42% 12%",
                    "213deg 45% 9%", "214deg 48% 7%", "216deg 52% 4%", "212deg 44% 10%",
                    "196deg 91% 69%", "196deg 95% 78%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 85% 40% at 50% 0%, hsla(196deg 92% 68% / 0.075), transparent 70%) !important; background-attachment: fixed !important; }\n");
            case "crimson": // Noxus Crimson: brutalist forged iron basalt & imperial war-banner crimson
                return BuildRootTheme(
                    "20deg 22% 95%", "15deg 12% 75%", "12deg 12% 62%", "10deg 10% 46%",
                    "10deg 14% 30%", "8deg 18% 22%", "10deg 16% 13%", "10deg 16% 10%",
                    "10deg 16% 7%", "10deg 18% 5%", "10deg 20% 3%", "10deg 16% 8%",
                    "3deg 82% 62%", "3deg 88% 70%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 75% 42% at 15% 100%, hsla(3deg 82% 52% / 0.075), transparent 70%), radial-gradient(ellipse 45% 32% at 88% 0%, hsla(22deg 70% 46% / 0.04), transparent 65%) !important; background-attachment: fixed !important; }\n");
            case "amber": // Targon Sunset: cosmic Lunari twilight indigo & Solari sunburst amber
                return BuildRootTheme(
                    "38deg 65% 95%", "244deg 24% 78%", "244deg 20% 66%", "245deg 18% 50%",
                    "246deg 24% 34%", "246deg 28% 24%", "246deg 34% 14%", "247deg 36% 11%",
                    "248deg 38% 8%", "248deg 42% 6%", "250deg 46% 4%", "247deg 38% 9%",
                    "32deg 96% 62%", "32deg 98% 71%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 75% 40% at 50% 0%, hsla(32deg 96% 58% / 0.085), transparent 68%), radial-gradient(ellipse 60% 42% at 90% 100%, hsla(262deg 72% 58% / 0.06), transparent 68%) !important; background-attachment: fixed !important; }\n");
            case "mocha": // Demacia Twilight: regal royal-banner sapphire, petricite alabaster & gilded stone trim
                return BuildRootTheme(
                    "42deg 36% 94%", "220deg 24% 78%", "220deg 20% 66%", "222deg 20% 50%",
                    "222deg 26% 35%", "42deg 24% 26%", "224deg 42% 15%", "225deg 45% 11%",
                    "226deg 48% 9%", "226deg 50% 7%", "228deg 54% 4%", "225deg 46% 10%",
                    "218deg 90% 68%", "218deg 95% 76%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 65% 38% at 12% 0%, hsla(42deg 52% 72% / 0.055), transparent 66%), radial-gradient(ellipse 60% 42% at 88% 100%, hsla(218deg 90% 60% / 0.06), transparent 68%) !important; background-attachment: fixed !important; }\n");
            case "shurima": // Shurima Sun Disc: sun-baked sandstone umber & Ascended Sun Disc gold
                return BuildRootTheme(
                    "44deg 58% 95%", "38deg 30% 76%", "36deg 24% 62%", "34deg 22% 47%",
                    "32deg 28% 32%", "34deg 36% 24%", "30deg 36% 13%", "30deg 38% 10%",
                    "29deg 40% 7%", "28deg 42% 5%", "26deg 46% 3%", "29deg 40% 8%",
                    "48deg 92% 60%", "48deg 96% 69%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 75% 40% at 50% 0%, hsla(48deg 94% 56% / 0.085), transparent 68%), radial-gradient(ellipse 48% 35% at 10% 100%, hsla(188deg 72% 48% / 0.04), transparent 65%) !important; background-attachment: fixed !important; }\n");
            case "bilgewater": // Bilgewater Harbor: murky sea-slate dockwater & weathered hull-copper rust
                return BuildRootTheme(
                    "32deg 35% 94%", "200deg 16% 75%", "200deg 14% 62%", "200deg 14% 47%",
                    "199deg 18% 31%", "198deg 22% 22%", "200deg 26% 13%", "202deg 28% 10%",
                    "203deg 30% 8%", "204deg 32% 6%", "206deg 36% 4%", "202deg 28% 8%",
                    "16deg 78% 59%", "16deg 84% 68%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 65% 40% at 14% 0%, hsla(16deg 82% 54% / 0.075), transparent 68%), radial-gradient(ellipse 65% 42% at 88% 100%, hsla(194deg 64% 38% / 0.06), transparent 68%) !important; background-attachment: fixed !important; }\n");
            case "ixtal": // Ixtal Arcology: deep primordial rainforest canopy & elemental jade-emerald
                return BuildRootTheme(
                    "130deg 30% 95%", "144deg 18% 75%", "146deg 16% 62%", "148deg 16% 47%",
                    "150deg 22% 31%", "150deg 30% 22%", "150deg 36% 13%", "152deg 38% 10%",
                    "153deg 40% 7%", "154deg 42% 5%", "156deg 46% 3%", "152deg 38% 8%",
                    "148deg 70% 54%", "148deg 76% 64%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 70% 42% at 85% 0%, hsla(148deg 72% 48% / 0.08), transparent 68%), radial-gradient(ellipse 50% 34% at 12% 100%, hsla(45deg 72% 52% / 0.04), transparent 65%) !important; background-attachment: fixed !important; }\n");
            case "bandle": // Bandle City: whimsical twilight glade plum & Bandle Tree firefly chartreuse-gold
                return BuildRootTheme(
                    "76deg 42% 95%", "268deg 24% 78%", "268deg 20% 66%", "270deg 18% 50%",
                    "272deg 22% 34%", "272deg 26% 24%", "274deg 28% 14%", "276deg 30% 11%",
                    "277deg 32% 8%", "278deg 34% 6%", "280deg 38% 4%", "276deg 30% 9%",
                    "74deg 76% 58%", "74deg 84% 68%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 68% 40% at 82% 0%, hsla(74deg 80% 54% / 0.075), transparent 68%), radial-gradient(ellipse 55% 40% at 14% 100%, hsla(320deg 74% 60% / 0.055), transparent 66%) !important; background-attachment: fixed !important; }\n");
            case "runeterra": // Runeterra: ancient cartographer's slate-obsidian & World Rune arcane indigo
                return BuildRootTheme(
                    "40deg 26% 95%", "228deg 18% 76%", "228deg 16% 64%", "228deg 14% 48%",
                    "228deg 18% 32%", "228deg 22% 23%", "228deg 24% 14%", "228deg 26% 11%",
                    "228deg 28% 8%", "228deg 30% 6%", "228deg 34% 4%", "228deg 26% 9%",
                    "240deg 88% 75%", "240deg 94% 83%",
                    "body, body[class*=\"theme-\"] { background-image: radial-gradient(ellipse 75% 42% at 50% 0%, hsla(240deg 88% 68% / 0.075), transparent 70%) !important; background-attachment: fixed !important; }\n");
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
        string primary, string primaryHover, string extraCss = "")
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
        sb.Append("::selection { background: hsla(var(--primary-hsl, ").Append(primary).Append(") / 0.28); color: hsla(var(--shade0-hsl, ").Append(s0).Append(") / 1); }\n");
        if (!String.IsNullOrEmpty(extraCss)) sb.Append(extraCss);
        return sb.ToString();
    }

    internal static string AccentCss(int hue, int sat)
    {
        int h = BlitzBlockSettings.NormalizeHue(hue);
        if (h < 0) return "";
        int s = BlitzBlockSettings.NormalizeSat(sat);
        string p = h + "deg " + s + "% 74%";
        string ph = h + "deg " + s + "% 82%";
        var sb = new System.Text.StringBuilder();
        sb.Append(":root, body, body[class*=\"theme-\"] {\n");
        sb.Append("  --primary-hsl: ").Append(p).Append(" !important;\n");
        sb.Append("  --primary-hsl-hover: ").Append(ph).Append(" !important;\n");
        sb.Append("  --primary: hsl(").Append(p).Append(") !important;\n");
        sb.Append("  --primary-hover: hsl(").Append(ph).Append(") !important;\n");
        sb.Append("  --primary-15: hsla(").Append(p).Append(" / 0.15) !important;\n");
        sb.Append("  --primary-25: hsla(").Append(p).Append(" / 0.25) !important;\n");
        sb.Append("  --primary-50: hsla(").Append(p).Append(" / 0.50) !important;\n");
        sb.Append("}\n");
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
            "#bb-dashboard-pop { width: 320px; padding: 0; overflow: hidden; font-variant-numeric: tabular-nums; }\n" +
            "#bb-dashboard-pop.open { display: flex; flex-direction: column; }\n" +
            ".bb-pop-scroll { padding: 12px 14px; max-height: calc(100vh - 110px); overflow-y: auto; flex: 1 1 auto; }\n" +
            ".bb-pop-scroll::-webkit-scrollbar, #bb-theme-pop::-webkit-scrollbar, .bb-hover-list::-webkit-scrollbar { width: 6px; }\n" +
            ".bb-pop-scroll::-webkit-scrollbar-track, #bb-theme-pop::-webkit-scrollbar-track, .bb-hover-list::-webkit-scrollbar-track { background: transparent; }\n" +
            ".bb-pop-scroll::-webkit-scrollbar-thumb, #bb-theme-pop::-webkit-scrollbar-thumb, .bb-hover-list::-webkit-scrollbar-thumb { background: hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9); border-radius: 999px; }\n" +
            ".bb-pop-scroll::-webkit-scrollbar-thumb:hover, #bb-theme-pop::-webkit-scrollbar-thumb:hover, .bb-hover-list::-webkit-scrollbar-thumb:hover { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.85); }\n" +
            ".bb-pop-scroll::-webkit-scrollbar-button, #bb-theme-pop::-webkit-scrollbar-button, .bb-hover-list::-webkit-scrollbar-button { display: none; width: 0; height: 0; }\n" +
            "#bb-theme-pop { width: 356px; max-height: calc(100vh - 70px); overflow-y: auto; }\n" +
            ".bb-ver-pill:focus-visible, .bb-theme-trigger:focus-visible, .bb-link-btn:focus-visible, .bb-theme-card:focus-visible, .bb-icon-btn:focus-visible, .bb-seg button:focus-visible, .bb-tabs button:focus-visible, .bb-mode-seg button:focus-visible, .bb-mini-tile:focus-visible, .bb-role-chip:focus-visible, .bb-hover-role:focus-visible, .bb-hover-item:focus-visible, .bb-hover-search:focus-visible, .bb-cs-pill:focus-visible, .bb-hue-slider:focus-visible, .bb-sat-slider:focus-visible { outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: 2px; }\n" +
            ".bb-ico { width: 13px; height: 13px; display: inline-block; vertical-align: middle; flex-shrink: 0; }\n" +
            ".bb-icon-btn {\n" +
            "  display: inline-flex; align-items: center; justify-content: center; gap: 3px;\n" +
            "  min-width: 24px; min-height: 24px;\n" +
            "  border: 0; background: transparent; padding: 2px 4px; border-radius: 5px; cursor: pointer;\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); font: 600 10.5px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-icon-btn:hover { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 0.85); }\n" +
            ".bb-icon-btn.active { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16); }\n" +
            ".bb-inset {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 8px; padding: 8px 10px;\n" +
            "}\n" +
            ".bb-inset-deep {\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 7px; padding: 5px 8px;\n" +
            "}\n" +
            ".bb-pill {\n" +
            "  display: inline-flex; align-items: center; gap: 4px; padding: 1px 6px; border-radius: 5px;\n" +
            "  font-size: 10px; font-weight: 700; white-space: nowrap; line-height: 1.4;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-pill.good { background: rgba(74, 222, 128, 0.15); color: #4ade80; }\n" +
            ".bb-pill.bad { background: rgba(251, 113, 133, 0.15); color: #fb7185; }\n" +
            ".bb-pill.warn { background: rgba(245, 158, 11, 0.16); color: #f59e0b; }\n" +
            ".bb-pill.sky { background: rgba(56, 189, 248, 0.15); color: #38bdf8; }\n" +
            ".bb-pill.muted { background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.75); color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); }\n" +
            ".bb-seg {\n" +
            "  display: grid; grid-template-columns: 1fr 1fr; gap: 3px; padding: 2px; border-radius: 7px;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-seg button {\n" +
            "  border: 0; background: transparent; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "  padding: 3px 7px; border-radius: 5px; font: 600 10.5px/1.3 \"Segoe UI\", sans-serif;\n" +
            "  cursor: pointer; white-space: nowrap; transition: background 110ms ease, color 110ms ease;\n" +
            "}\n" +
            ".bb-seg button:hover { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-seg button.active {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.18);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-track { height: 2px; width: 100%; border-radius: 999px; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.85); overflow: hidden; }\n" +
            ".bb-fill { height: 100%; border-radius: 999px; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-fill.good { background: #4ade80; }\n" +
            ".bb-fill.bad { background: #fb7185; }\n" +
            ".bb-good { color: #4ade80; } .bb-bad { color: #fb7185; } .bb-warn { color: #f59e0b; } .bb-sky { color: #38bdf8; }\n" +
            ".bb-pop-head { display: flex; align-items: center; justify-content: space-between; gap: 8px; margin-bottom: 10px; }\n" +
            ".bb-pop-title { font-size: 13px; font-weight: 700; display: flex; align-items: center; gap: 6px; min-width: 0; }\n" +
            ".bb-pop-badge {\n" +
            "  font-size: 10px; font-weight: 700; padding: 2px 6px; border-radius: 999px;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); white-space: nowrap;\n" +
            "}\n" +
            ".bb-pop-muted { font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-pop-counters { margin: -5px 0 9px; font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-pop-counters .bb-count-accent { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-pop-counters strong { font-weight: 700; color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-mode-seg {\n" +
            "  display: inline-flex; gap: 2px; padding: 2px; border-radius: 6px; flex-shrink: 0;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-mode-seg button {\n" +
            "  border: 0; background: transparent; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "  padding: 2px 7px; border-radius: 4px; font: 600 10.5px/1.3 \"Segoe UI\", sans-serif;\n" +
            "  cursor: pointer; white-space: nowrap; transition: background 110ms ease, color 110ms ease;\n" +
            "}\n" +
            ".bb-mode-seg button:hover { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-mode-seg button.active {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.18);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-tabs {\n" +
            "  display: grid; grid-template-columns: repeat(3, 1fr); gap: 3px; padding: 2px;\n" +
            "  border-radius: 8px; margin-bottom: 10px;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-tabs button {\n" +
            "  border: 0; background: transparent; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "  padding: 5px 6px; border-radius: 6px; font: 600 11px/1.2 \"Segoe UI\", sans-serif;\n" +
            "  cursor: pointer; display: inline-flex; align-items: center; justify-content: center;\n" +
            "  gap: 5px; white-space: nowrap; transition: background 120ms ease, color 120ms ease;\n" +
            "}\n" +
            ".bb-tabs button:hover { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-tabs button.active {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.18);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-tab-dot { width: 5px; height: 5px; border-radius: 50%; flex: 0 0 5px; background: #4ade80; }\n" +
            ".bb-tab-dot.off { background: hsla(var(--shade3-hsl, 260deg 14% 48%) / 1); }\n" +
            ".bb-toggle-row {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 10px;\n" +
            "  padding: 8px 0; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-toggle-row.first-clean { border-top: 0; padding-top: 4px; }\n" +
            ".bb-toggle-row small { display: block; font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-row-main { min-width: 0; flex: 1; }\n" +
            ".bb-row-right { display: inline-flex; align-items: center; gap: 7px; flex-shrink: 0; }\n" +
            ".bb-switch {\n" +
            "  width: 34px; height: 19px; border-radius: 999px; flex-shrink: 0; position: relative; cursor: pointer;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); padding: 0;\n" +
            "}\n" +
            ".bb-switch:focus-visible { outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: 2px; }\n" +
            ".bb-switch[disabled] { cursor: default; opacity: 0.45; }\n" +
            ".bb-switch::after {\n" +
            "  content: \"\"; position: absolute; top: 2px; left: 2px; width: 13px; height: 13px; border-radius: 50%;\n" +
            "  background: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); transition: transform 140ms ease, background 140ms ease;\n" +
            "}\n" +
            ".bb-switch.on {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.2);\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-switch.on::after { transform: translateX(15px); background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-card-group {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 9px; padding: 4px 10px;\n" +
            "}\n" +
            ".bb-card-group .bb-toggle-row:first-child { border-top: 0; }\n" +
            ".bb-extras-off { opacity: 0.45; pointer-events: none; filter: grayscale(0.4); }\n" +
            ".bb-info-note {\n" +
            "  display: flex; align-items: flex-start; gap: 8px; padding: 9px 10px; margin: 8px 0 2px;\n" +
            "  border-radius: 8px; background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); font-size: 11px;\n" +
            "}\n" +
            ".bb-info-ico { width: 14px; height: 14px; flex: 0 0 14px; margin-top: 1px; color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-mini-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 6px; margin: 6px 0 8px; }\n" +
            ".bb-mini-tile {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 6px;\n" +
            "  padding: 7px 8px; border-radius: 8px; cursor: pointer; text-align: left;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); font: 600 11px/1.2 \"Segoe UI\", sans-serif;\n" +
            "  transition: border-color 120ms ease, background 120ms ease, color 120ms ease;\n" +
            "}\n" +
            ".bb-mini-tile:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.65); color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-mini-tile.on {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.65);\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.12);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "}\n" +
            ".bb-mini-dot { width: 7px; height: 7px; border-radius: 50%; flex: 0 0 7px; background: hsla(var(--shade3-hsl, 260deg 14% 48%) / 1); }\n" +
            ".bb-mini-tile.on .bb-mini-dot { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-role-chips { display: flex; flex-wrap: wrap; gap: 4px; padding: 0 0 8px; }\n" +
            ".bb-role-chip {\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "  border-radius: 5px; padding: 2px 6px; font: 700 10px/1.3 \"Segoe UI\", sans-serif; cursor: pointer;\n" +
            "  transition: border-color 120ms ease, background 120ms ease, color 120ms ease;\n" +
            "}\n" +
            ".bb-role-chip:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.7); color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-role-chip.set {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.5);\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "}\n" +
            ".bb-role-chip span { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); margin-left: 3px; font-weight: 600; }\n" +
            ".bb-pinned-foot {\n" +
            "  padding: 9px 14px; background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 0.72);\n" +
            "  border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; font-size: 11px;\n" +
            "}\n" +
            ".bb-foot-row { display: flex; align-items: center; justify-content: space-between; gap: 8px; font-size: 11px; }\n" +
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
            "  background: none; border: 0; padding: 0; cursor: pointer; display: inline-flex; align-items: center; gap: 5px;\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); font: 600 11px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-link-btn:hover { text-decoration: underline; }\n" +
            ".bb-link-btn.muted { color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-link-btn.muted:hover { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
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
            ".bb-upd-btn.sm { padding: 3px 8px; font-size: 10.5px; border-radius: 6px; }\n" +
            ".bb-upd-btn.active { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16); border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.85); color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-upd-btn.primary:hover { filter: brightness(1.1); }\n" +
            ".bb-upd-btn[disabled] { cursor: default; opacity: 0.7; }\n" +
            ".bb-upd-btn svg { width: 14px; height: 14px; }\n" +
            ".bb-upd-spin { box-sizing: border-box; width: 10px; height: 10px; border-radius: 50%; border: 2px solid currentColor; border-right-color: transparent; animation: bb-upd-spin 0.8s linear infinite; }\n" +
            "@keyframes bb-upd-spin { to { transform: rotate(360deg); } }\n" +
            "@keyframes bb-upd-slide { from { transform: translateX(-100%); } to { transform: translateX(250%); } }\n" +
            "@media (prefers-reduced-motion: reduce) { .bb-upd-spin { animation: none; } .bb-upd-bar i { animation: none; width: 100%; } }\n" +
            /* Theme Picker 1A: 2-Column Visual Mini-Cards + Region Auto-Theme (D8-A) + Accent Studio (D7-D) */
            ".bb-region-card { margin-bottom: 9px; }\n" +
            ".bb-region-top { display: flex; align-items: center; justify-content: space-between; gap: 8px; }\n" +
            ".bb-region-title { display: flex; align-items: center; gap: 6px; font-weight: 600; font-size: 12px; flex-wrap: wrap; }\n" +
            ".bb-region-sub { font-size: 10.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); margin-top: 1px; }\n" +
            ".bb-accent-studio { margin-top: 9px; display: flex; flex-direction: column; gap: 7px; }\n" +
            ".bb-accent-head { display: flex; align-items: center; justify-content: space-between; gap: 6px; }\n" +
            ".bb-accent-head-r { display: inline-flex; align-items: center; gap: 7px; }\n" +
            ".bb-accent-preview-pill { pointer-events: none !important; font-size: 10px !important; padding: 1px 6px !important; margin-left: 0 !important; }\n" +
            ".bb-slider-lbl { display: flex; justify-content: space-between; font-size: 10.5px; margin-bottom: 4px; font-variant-numeric: tabular-nums; }\n" +
            ".bb-hue-slider {\n" +
            "  -webkit-appearance: none; appearance: none; width: 100%; height: 8px; border-radius: 999px; cursor: pointer;\n" +
            "  background: linear-gradient(90deg, hsl(0 90% 66%), hsl(45 90% 62%), hsl(90 80% 56%), hsl(150 75% 52%), hsl(195 90% 58%), hsl(240 90% 72%), hsl(280 95% 74%), hsl(330 90% 68%), hsl(360 90% 66%));\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-hue-slider::-webkit-slider-thumb {\n" +
            "  -webkit-appearance: none; appearance: none; width: 14px; height: 14px; border-radius: 50%;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  border: 2px solid hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.6);\n" +
            "}\n" +
            ".bb-sat-slider {\n" +
            "  -webkit-appearance: none; appearance: none; width: 100%; height: 7px; border-radius: 999px; cursor: pointer;\n" +
            "  background: linear-gradient(90deg, hsla(var(--shade3-hsl, 260deg 14% 48%) / 1), hsla(var(--primary-hsl, 266deg 100% 79%) / 1));\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-sat-slider::-webkit-slider-thumb {\n" +
            "  -webkit-appearance: none; appearance: none; width: 13px; height: 13px; border-radius: 50%;\n" +
            "  background: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border: 2px solid hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  box-shadow: 0 2px 5px rgba(0, 0, 0, 0.55);\n" +
            "}\n" +
            ".bb-link-btn[disabled] { opacity: 0.4; cursor: default; text-decoration: none; }\n" +
            ".bb-theme-grid {\n" +
            "  display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 7px;\n" +
            "  max-height: 256px; overflow-y: auto; padding-right: 6px;\n" +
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
            /* Section heads inside BB Popover */
            ".bb-sec-head {\n" +
            "  margin-top: 8px; padding: 8px 0 4px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px;\n" +
            "  font-size: 10px; font-weight: 700; letter-spacing: 0.05em; text-transform: uppercase;\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "}\n" +
            ".bb-sec-head.first { margin-top: 0; padding-top: 2px; border-top: 0; }\n" +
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
            /* Auto-Hover In-Popover Sheet Dialog (DESIGN.md Popover Dialog) */
            ".bb-pop-scrim {\n" +
            "  position: absolute; inset: 0; border-radius: 12px; z-index: 20;\n" +
            "  background: hsla(var(--shade9-hsl, 256deg 40% 7%) / 0.78);\n" +
            "  display: flex; align-items: flex-end; justify-content: center; padding: 10px;\n" +
            "  animation: bb-sheet-in 140ms ease-out;\n" +
            "}\n" +
            ".bb-pop-sheet {\n" +
            "  width: 100%; max-height: calc(100% - 8px); display: flex; flex-direction: column; gap: 8px;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.99);\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.6);\n" +
            "  border-radius: 10px; padding: 12px; box-shadow: 0 10px 26px rgba(0, 0, 0, 0.65);\n" +
            "}\n" +
            "@keyframes bb-sheet-in { from { opacity: 0; transform: translateY(6px); } to { opacity: 1; transform: translateY(0); } }\n" +
            ".bb-hover-roles { display: flex; flex-direction: column; gap: 4px; }\n" +
            ".bb-hover-role {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 6px; width: 100%;\n" +
            "  padding: 5px 8px; border-radius: 7px; cursor: pointer; text-align: left;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); font: 600 11px/1.3 \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-hover-role:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.65); }\n" +
            ".bb-hover-role.active {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14);\n" +
            "}\n" +
            ".bb-hover-role-tag { font-size: 10px; font-weight: 800; letter-spacing: 0.04em; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); width: 32px; flex-shrink: 0; }\n" +
            ".bb-hover-role.active .bb-hover-role-tag { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-hover-role-val { flex: 1; min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }\n" +
            ".bb-hover-role-val.none { color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); font-weight: 400; }\n" +
            ".bb-hover-search {\n" +
            "  width: 100%; padding: 6px 8px; border-radius: 7px;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 11.5px/1.3 \"Segoe UI\", system-ui, sans-serif;\n" +
            "}\n" +
            ".bb-hover-search::placeholder { color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-hover-list {\n" +
            "  max-height: 132px; overflow-y: auto; display: flex; flex-direction: column; gap: 2px;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 7px; padding: 4px;\n" +
            "}\n" +
            ".bb-hover-sec {\n" +
            "  font-size: 9.5px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em;\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); padding: 4px 6px 2px;\n" +
            "}\n" +
            ".bb-hover-item {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 6px; width: 100%;\n" +
            "  border: 0; background: transparent; padding: 5px 6px; border-radius: 5px; cursor: pointer; text-align: left;\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); font: 600 11px/1.3 \"Segoe UI\", sans-serif;\n" +
            "  font-variant-numeric: tabular-nums;\n" +
            "}\n" +
            ".bb-hover-item:hover { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14); }\n" +
            ".bb-hover-item.selected { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.22); color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            /* D1-A (Modified 1x2 Pit): Live Client Data floating compact mini-HUD */
            "#bb-live-hud {\n" +
            "  position: fixed; left: 14px; bottom: 14px; width: 248px; max-width: calc(100vw - 28px); z-index: 2147483630;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.96);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 10px; padding: 10px 11px; box-shadow: 0 12px 30px rgba(0,0,0,0.62);\n" +
            "  font: 11.5px/1.4 \"Segoe UI\", system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "  display: none; box-sizing: border-box; -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            "#bb-live-hud.visible { display: block; }\n" +
            "#bb-live-hud * { box-sizing: border-box; }\n" +
            ".bb-live-head { display: flex; justify-content: space-between; align-items: center; gap: 6px; margin-bottom: 6px; }\n" +
            ".bb-live-head strong { font-size: 12px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }\n" +
            ".bb-live-row { display: flex; align-items: center; justify-content: space-between; gap: 6px; margin-top: 4px; }\n" +
            ".bb-live-cs-r { display: inline-flex; align-items: center; gap: 5px; min-width: 0; }\n" +
            ".bb-live-cs-r .bb-pill { max-width: 126px; overflow: hidden; text-overflow: ellipsis; }\n" +
            ".bb-live-timers {\n" +
            "  margin-top: 8px; padding-top: 7px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: grid; grid-template-columns: 1fr 1fr; gap: 6px;\n" +
            "}\n" +
            ".bb-live-timer {\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 7px; padding: 5px 7px; display: flex; align-items: center; justify-content: space-between; gap: 6px;\n" +
            "}\n" +
            ".bb-live-timer.up { border-color: rgba(74, 222, 128, 0.5); background: rgba(74, 222, 128, 0.08); }\n" +
            ".bb-live-timer.soon { border-color: rgba(245, 158, 11, 0.55); background: rgba(245, 158, 11, 0.08); }\n" +
            ".bb-live-t-lbl { font-size: 10px; font-weight: 700; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-live-timer.up .bb-live-t-lbl, .bb-live-timer.up .bb-live-t-val { color: #4ade80; }\n" +
            ".bb-live-timer.soon .bb-live-t-lbl, .bb-live-timer.soon .bb-live-t-val { color: #f59e0b; }\n" +
            ".bb-live-t-val { font-size: 11.5px; font-weight: 700; }\n" +
            ".bb-live-aram {\n" +
            "  margin-top: 8px; padding-top: 7px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; justify-content: space-between; align-items: center;\n" +
            "}\n" +
            /* D3-A + D4-A: Post-Game Auto-Debrief Card (+ Cancel Requeue Strip) */
            "#bb-postgame-toast {\n" +
            "  position: fixed; left: 14px; bottom: 14px; width: 286px; max-width: calc(100vw - 28px); z-index: 2147483632; display: none;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.98);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  padding: 10px 11px; border-radius: 10px; font: 11.5px/1.4 \"Segoe UI\", system-ui, sans-serif;\n" +
            "  font-variant-numeric: tabular-nums; box-shadow: 0 12px 30px rgba(0,0,0,0.62);\n" +
            "  box-sizing: border-box; -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            "#bb-postgame-toast.visible { display: block; }\n" +
            "#bb-postgame-toast.win { border-color: rgba(74, 222, 128, 0.48); }\n" +
            "#bb-postgame-toast.loss { border-color: rgba(251, 113, 133, 0.48); }\n" +
            "#bb-postgame-toast * { box-sizing: border-box; }\n" +
            ".bb-pg-head { display: flex; align-items: center; justify-content: space-between; gap: 6px; margin-bottom: 7px; }\n" +
            ".bb-pg-title { display: inline-flex; align-items: center; gap: 5px; min-width: 0; overflow: hidden; white-space: nowrap; text-overflow: ellipsis; }\n" +
            ".bb-pg-dot { width: 6px; height: 6px; border-radius: 50%; flex-shrink: 0; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-pg-dot.win { background: #4ade80; } .bb-pg-dot.loss { background: #fb7185; }\n" +
            ".bb-pg-actions { display: inline-flex; align-items: center; gap: 3px; flex-shrink: 0; }\n" +
            ".bb-pg-levers { display: flex; flex-direction: column; gap: 5px; }\n" +
            ".bb-pg-lever { display: flex; align-items: center; justify-content: space-between; gap: 6px; }\n" +
            ".bb-pg-val { display: inline-flex; align-items: center; gap: 5px; flex-shrink: 0; }\n" +
            ".bb-pg-enc {\n" +
            "  margin-top: 7px; padding-top: 7px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 6px; font-size: 11px;\n" +
            "}\n" +
            ".bb-pg-requeue {\n" +
            "  margin-top: 7px; padding-top: 7px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; font-size: 11px;\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); font-weight: 600;\n" +
            "}\n" +
            ".bb-pg-timer { margin-top: 8px; }\n" +
            ".bb-pg-timer-meta { display: flex; justify-content: space-between; font-size: 9.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); margin-top: 3px; }\n" +
            /* D5-C + D6-D: Champ Select Matchup Whisper (Bottom-Left 2-Col Scout Matrix) */
            "#bb-cs-whisper {\n" +
            "  position: fixed; left: 14px; bottom: 14px; z-index: 2147483631; display: none;\n" +
            "  font: 11.5px/1.4 \"Segoe UI\", system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); -webkit-app-region: no-drag !important;\n" +
            "}\n" +
            "#bb-cs-whisper.visible { display: block; }\n" +
            "#bb-cs-whisper * { box-sizing: border-box; }\n" +
            ".bb-cs-panel {\n" +
            "  width: 340px; max-width: calc(100vw - 28px); padding: 10px 11px; border-radius: 10px;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.97);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  box-shadow: 0 12px 30px rgba(0, 0, 0, 0.62);\n" +
            "}\n" +
            ".bb-cs-head { display: flex; align-items: center; justify-content: space-between; gap: 6px; margin-bottom: 8px; }\n" +
            ".bb-cs-head-l { display: inline-flex; align-items: center; gap: 6px; min-width: 0; }\n" +
            ".bb-cs-head-r { display: inline-flex; align-items: center; gap: 5px; flex-shrink: 0; }\n" +
            ".bb-cs-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 6px; }\n" +
            ".bb-cs-card {\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 7px; padding: 6px 8px; display: flex; flex-direction: column; gap: 3px; min-width: 0;\n" +
            "}\n" +
            ".bb-cs-card-top { display: flex; align-items: center; justify-content: space-between; gap: 4px; }\n" +
            ".bb-cs-champ { display: inline-flex; align-items: center; gap: 5px; font-weight: 700; font-size: 11.5px; min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }\n" +
            ".bb-cs-dot { width: 6px; height: 6px; border-radius: 50%; flex-shrink: 0; background: #fb7185; }\n" +
            ".bb-cs-dot.hover { background: transparent; border: 1.5px solid #f59e0b; }\n" +
            ".bb-cs-rec { display: flex; align-items: center; justify-content: space-between; gap: 4px; font-size: 10.5px; color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); }\n" +
            ".bb-cs-try { font-size: 10.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }\n" +
            ".bb-cs-try strong { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-cs-pill {\n" +
            "  display: inline-flex; align-items: center; gap: 6px; padding: 6px 10px; border-radius: 999px; cursor: pointer;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.96);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); font: 700 11px \"Segoe UI\", sans-serif;\n" +
            "  box-shadow: 0 8px 22px rgba(0, 0, 0, 0.55);\n" +
            "}\n" +
            ".bb-cs-pill:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.9); }\n" +
            "@media (prefers-reduced-motion: reduce) { .bb-pop-scrim { animation: none; } .bb-seg button, .bb-tabs button, .bb-mode-seg button, .bb-mini-tile, .bb-role-chip, .bb-theme-card { transition: none; } }\n" +
            BlitzBlockEncountersUi.Css() +
            BlitzBlockInsightsUi.Css();
    }

    internal static string BuildStateJson(string version, int filterVersion, int blockedCount,
        BlitzBlockSettings settings, string filterCss, string customCss,
        Dictionary<string, object> league, Dictionary<string, object> update)
    {
        var map = new Dictionary<string, object>();
        map["version"] = (!String.IsNullOrEmpty(version) && Regex.IsMatch(version, @"^\d+\.\d+\.\d+$")) ? version : "1.4.0";
        map["filterVersion"] = filterVersion;
        map["blockedCount"] = blockedCount;
        string baseTheme = BlitzBlockSettings.NormalizeTheme(settings == null ? null : settings.Theme);
        map["theme"] = baseTheme;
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
        map["lcuAutoMuteInGame"] = settings != null && settings.LcuAutoMuteInGame;
        map["lcuAutoHover"] = settings != null && settings.LcuAutoHover;
        map["lcuHoverChamps"] = (settings != null && settings.LcuHoverChamps != null) ? settings.LcuHoverChamps : new Dictionary<string, string>();
        map["lcuAutoRequeue"] = settings != null && settings.LcuAutoRequeue;
        int customAccentHue = settings == null ? -1 : BlitzBlockSettings.NormalizeHue(settings.CustomAccentHue);
        int customAccentSat = settings == null ? 100 : BlitzBlockSettings.NormalizeSat(settings.CustomAccentSat);
        bool autoRegionTheme = settings != null && settings.AutoRegionTheme;
        bool regionThemeWinsAccent = settings == null || settings.RegionThemeWinsAccent;
        map["customAccentHue"] = customAccentHue;
        map["customAccentSat"] = customAccentSat;
        map["autoRegionTheme"] = autoRegionTheme;
        map["regionThemeWinsAccent"] = regionThemeWinsAccent;
        string activeRegionTheme = "";
        object rtObj;
        if (league != null && league.TryGetValue("activeRegionTheme", out rtObj) && rtObj != null)
            activeRegionTheme = Convert.ToString(rtObj) ?? "";
        string effectiveTheme = (!adOnly && autoRegionTheme && !String.IsNullOrEmpty(activeRegionTheme))
            ? BlitzBlockSettings.NormalizeTheme(activeRegionTheme)
            : baseTheme;
        map["effectiveTheme"] = effectiveTheme;
        map["league"] = league ?? new Dictionary<string, object>();
        map["update"] = update ?? new Dictionary<string, object>();
        map["filterCss"] = filterCss ?? "";
        map["themeCss"] = adOnly ? "" : ThemeCss(effectiveTheme);
        bool suppressAccent = adOnly || (autoRegionTheme && !String.IsNullOrEmpty(activeRegionTheme) && regionThemeWinsAccent);
        map["accentCss"] = suppressAccent ? "" : AccentCss(customAccentHue, customAccentSat);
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
            "    { id: 'blitz', name: 'Default Blitz', sub: 'Original Blitz dark', bg: '#0f1117', surface: '#1b1f2b', border: '#282d3b', accent: '#f5003d', hue: 345, sat: 100 },\n" +
            "    { id: 'blitzblock', name: 'BlitzBlock', tag: 'Default', sub: 'Deep royal purple', bg: '#120e1e', surface: '#1f1833', border: '#32284d', accent: '#c296ff', hue: 266, sat: 100 },\n" +
            "    { id: 'dracula', name: 'Ionia Blossom', sub: 'Sakura twilight & spirit pink', bg: '#180b17', barBg: 'linear-gradient(125deg, #180b17 55%, #3d1c35 100%)', surface: '#321b2e', border: '#4d2d47', accent: '#f88cb3', hue: 338, sat: 88 },\n" +
            "    { id: 'emerald', name: 'Shadow Isles', sub: 'Black Mist & spectral teal', bg: '#080f12', barBg: 'linear-gradient(180deg, #080f12 45%, #123331 100%)', surface: '#17262b', border: '#263b40', accent: '#28e2c6', hue: 171, sat: 76 },\n" +
            "    { id: 'oled', name: 'The Void', sub: 'True #000 abyss & Void violet', bg: '#000000', barBg: 'linear-gradient(125deg, #000000 68%, #281034 100%)', surface: '#170f1a', border: '#34203c', accent: '#e36af6', hue: 292, sat: 88 },\n" +
            "    { id: 'hextech', name: 'Piltover Hextech', sub: 'Hextech navy, brass & gold', bg: '#030c16', barBg: 'linear-gradient(125deg, #061b26 0%, #030c16 62%, #292011 100%)', surface: '#0e2234', border: '#584728', accent: '#d5aa4d', hue: 41, sat: 62 },\n" +
            "    { id: 'zaun', name: 'Zaun Chemtech', isNew: true, sub: 'Undercity soot & chem-green', bg: '#0a0f0e', barBg: 'linear-gradient(125deg, #122714 0%, #0a0f0e 65%, #1e1326 100%)', surface: '#19241f', border: '#2c3f35', accent: '#60ea3e', hue: 108, sat: 80 },\n" +
            "    { id: 'nord', name: 'Freljord Frost', sub: 'Glacial navy & True Ice', bg: '#09111a', barBg: 'linear-gradient(180deg, #143248 0%, #09111a 100%)', surface: '#182635', border: '#274053', accent: '#68d2f8', hue: 196, sat: 91 },\n" +
            "    { id: 'crimson', name: 'Noxus Crimson', sub: 'Bastion iron & blood crimson', bg: '#0f0b0a', barBg: 'linear-gradient(125deg, #2d1211 0%, #0f0b0a 72%)', surface: '#261e1c', border: '#42312e', accent: '#ee574f', hue: 3, sat: 82 },\n" +
            "    { id: 'amber', name: 'Targon Sunset', sub: 'Lunari cosmos & Solari amber', bg: '#0b0916', barBg: 'linear-gradient(125deg, #331f10 0%, #14122b 62%, #221536 100%)', surface: '#1a1830', border: '#2f2c4e', accent: '#fba441', hue: 32, sat: 96 },\n" +
            "    { id: 'mocha', name: 'Demacia Twilight', sub: 'Royal sapphire & petricite', bg: '#090d1b', barBg: 'linear-gradient(125deg, #282419 0%, #0d162c 60%, #15294c 100%)', surface: '#161f36', border: '#524932', accent: '#649af7', hue: 218, sat: 90 },\n" +
            "    { id: 'shurima', name: 'Shurima Sun Disc', isNew: true, sub: 'Sandstone dusk & Sun Disc gold', bg: '#120c07', barBg: 'linear-gradient(125deg, #36280f 0%, #120c07 70%)', surface: '#2d2115', border: '#534027', accent: '#f7d13b', hue: 48, sat: 92 },\n" +
            "    { id: 'bilgewater', name: 'Bilgewater Harbor', isNew: true, sub: 'Harbor slate & hull copper', bg: '#0a1014', barBg: 'linear-gradient(125deg, #2d1912 0%, #0a1014 58%, #10242c 100%)', surface: '#19242a', border: '#2c3d44', accent: '#e87045', hue: 16, sat: 78 },\n" +
            "    { id: 'ixtal', name: 'Ixtal Arcology', isNew: true, sub: 'Rainforest canopy & jade', bg: '#07120d', barBg: 'linear-gradient(125deg, #07120d 45%, #123624 100%)', surface: '#152d21', border: '#274938', accent: '#38dc84', hue: 148, sat: 70 },\n" +
            "    { id: 'bandle', name: 'Bandle City', isNew: true, sub: 'Fey twilight & Bandle gold', bg: '#110a15', barBg: 'linear-gradient(125deg, #2b1429 0%, #110a15 55%, #232a12 100%)', surface: '#251a2e', border: '#3e2d4d', accent: '#bfe543', hue: 74, sat: 76 },\n" +
            "    { id: 'runeterra', name: 'Runeterra', isNew: true, sub: 'Ancient slate & World Rune', bg: '#0b0d14', barBg: 'linear-gradient(180deg, #1b1e3d 0%, #0b0d14 100%)', surface: '#1b1f2c', border: '#2e3348', accent: '#8787f7', hue: 240, sat: 88 }\n" +
            "  ];\n" +
            "  const HOVER_ROLES = ['TOP', 'JGL', 'MID', 'ADC', 'SUP'];\n" +
            "  const ICONS = {\n" +
            "    x: '<svg class=\"bb-ico\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" aria-hidden=\"true\"><path d=\"M18 6 6 18M6 6l12 12\"/></svg>',\n" +
            "    pin: '<svg class=\"bb-ico\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\"><path d=\"M12 17v5\"/><path d=\"M9 10.76a2 2 0 0 1-1.11 1.79l-1.78.9A2 2 0 0 0 5 15.24V16h14v-.76a2 2 0 0 0-1.11-1.79l-1.78-.9A2 2 0 0 1 15 10.76V6a1 1 0 0 1 1-1h1V3H7v2h1a1 1 0 0 1 1 1z\"/></svg>',\n" +
            "    chevDown: '<svg class=\"bb-ico\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\"><polyline points=\"6 9 12 15 18 9\"/></svg>',\n" +
            "    chevUp: '<svg class=\"bb-ico\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\"><polyline points=\"18 15 12 9 6 15\"/></svg>',\n" +
            "    info: '<svg class=\"bb-info-ico\" viewBox=\"0 0 16 16\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.7\" stroke-linecap=\"round\" aria-hidden=\"true\"><circle cx=\"8\" cy=\"8\" r=\"6.2\"/><path d=\"M8 7.2v3.6M8 4.9v.2\"/></svg>'\n" +
            "  };\n" +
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
            "  let healthOpen = false, liveDismissed = false, lolScanTimer = null, dashTab = 'core';\n" +
            "  let hoverSheetOpen = false, hoverDraft = {}, hoverRole = 'MID', hoverQuery = '', champRoster = [], rosterRequested = false;\n" +
            "  let accentDraft = null;\n" +
            "  let csScope = 'direct', csWhisperCollapsed = false, csEnteredPhase = false;\n" +
            "  let lastPostGameSeq = 0, prevAutoRequeue = false, pgOpen = false, pgPinned = false, pgHovered = false, pgFocused = false, pgDismissedInit = false, pgRemainingMs = 18000, pgTimerId = null, pgLastTick = 0, pgRenderedSig = '';\n" +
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
            "  const buildAccentCss = (hue, sat) => {\n" +
            "    const h = Number(hue);\n" +
            "    if (!Number.isFinite(h) || h < 0) return '';\n" +
            "    const ch = Math.max(0, Math.min(359, Math.round(h)));\n" +
            "    const cs = Math.max(25, Math.min(100, Math.round(Number(sat) || 100)));\n" +
            "    const p = ch + 'deg ' + cs + '% 74%';\n" +
            "    const ph = ch + 'deg ' + cs + '% 82%';\n" +
            "    return ':root, body, body[class*=\"theme-\"] {\\n' +\n" +
            "      '  --primary-hsl: ' + p + ' !important;\\n' +\n" +
            "      '  --primary-hsl-hover: ' + ph + ' !important;\\n' +\n" +
            "      '  --primary: hsl(' + p + ') !important;\\n' +\n" +
            "      '  --primary-hover: hsl(' + ph + ') !important;\\n' +\n" +
            "      '  --primary-15: hsla(' + p + ' / 0.15) !important;\\n' +\n" +
            "      '  --primary-25: hsla(' + p + ' / 0.25) !important;\\n' +\n" +
            "      '  --primary-50: hsla(' + p + ' / 0.50) !important;\\n' +\n" +
            "      '}\\n';\n" +
            "  };\n" +
            "  const isRegionThemeActive = () => {\n" +
            "    const l = state.league || {};\n" +
            "    return !state.adOnly && !!state.autoRegionTheme && !!l.activeRegionTheme;\n" +
            "  };\n" +
            "  const isAccentSuppressed = () => {\n" +
            "    return !!state.adOnly || (isRegionThemeActive() && state.regionThemeWinsAccent !== false);\n" +
            "  };\n" +
            "  const computeEffectiveAccentCss = () => {\n" +
            "    if (isAccentSuppressed()) return '';\n" +
            "    if (accentDraft) return buildAccentCss(accentDraft.hue, accentDraft.sat);\n" +
            "    const h = typeof state.customAccentHue === 'number' ? state.customAccentHue : -1;\n" +
            "    if (h >= 0) return buildAccentCss(h, typeof state.customAccentSat === 'number' ? state.customAccentSat : 100);\n" +
            "    return state.accentCss || '';\n" +
            "  };\n" +
            "  const applyStyles = () => {\n" +
            "    if (!document.head) return;\n" +
            "    setStyle('blitz-local-promo-filter', state.paused ? '' : (state.filterCss || ''));\n" +
            "    setStyle('blitzblock-ui-style', " + uiCssJson + ");\n" +
            "    setStyle('blitzblock-theme-style', state.adOnly ? '' : (state.themeCss || ''));\n" +
            "    setStyle('blitzblock-accent-style', state.adOnly ? '' : computeEffectiveAccentCss());\n" +
            "    setStyle('blitzblock-custom-style', state.adOnly ? '' : (state.customCss || ''));\n" +
            "    if (document.body) document.body.classList.toggle('bb-ad-only', !!state.adOnly);\n" +
            "    if (document.title !== 'BlitzBlock') document.title = 'BlitzBlock';\n" +
            "  };\n" +
            "  const shouldMuteAudio = () => {\n" +
            "    if (state.adOnly) return false;\n" +
            "    if (state.muted) return true;\n" +
            "    const l = state.league || {};\n" +
            "    return !!(state.lcuAutoMuteInGame && (l.lcuPhase === 'InProgress' || l.liveActive));\n" +
            "  };\n" +
            "  const applyMute = () => {\n" +
            "    const shouldMute = shouldMuteAudio();\n" +
            "    document.querySelectorAll('video, audio').forEach(m => { if (m.muted !== shouldMute) m.muted = shouldMute; });\n" +
            "  };\n" +
            "  const OrigAudio = window.Audio;\n" +
            "  if (OrigAudio && !OrigAudio.__bbWrapped) {\n" +
            "    const Wrapped = function(...a) { const inst = new OrigAudio(...a); if (shouldMuteAudio()) inst.muted = true; return inst; };\n" +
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
            "    if (restoreFocus) { const btn = document.getElementById('bb-mode-adonly') || document.getElementById('bb-mode-full'); if (btn) btn.focus(); }\n" +
            "  };\n" +
            "  const setAdOnlyMode = (on) => {\n" +
            "    state.adOnly = !!on;\n" +
            "    if (state.adOnly) {\n" +
            "      hoverSheetOpen = false; accentDraft = null; pgOpen = false; stopPgTimer();\n" +
            "      const tp = document.getElementById('bb-theme-pop'); if (tp) tp.classList.remove('open');\n" +
            "      const em = document.getElementById('bb-ext-menu'); if (em) em.classList.remove('open');\n" +
            "      const igp = document.getElementById('bb-ig-enc-pop'); if (igp) igp.classList.remove('open');\n" +
            "      const cw = document.getElementById('bb-cs-whisper'); if (cw) cw.classList.remove('visible');\n" +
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
            "      m.querySelector('#bb-adonly-confirm').onclick = () => { closeAdOnlyConfirm(false); setAdOnlyMode(true); const btn = document.getElementById('bb-mode-adonly'); if (btn) btn.focus(); };\n" +
            "      document.body.append(m);\n" +
            "    }\n" +
            "    m.classList.add('open');\n" +
            "    const cancelBtn = m.querySelector('#bb-adonly-cancel');\n" +
            "    if (cancelBtn) cancelBtn.focus();\n" +
            "  };\n" +
            "  const closeHoverSheet = (restoreFocus) => {\n" +
            "    if (!hoverSheetOpen) return;\n" +
            "    hoverSheetOpen = false;\n" +
            "    const pop = document.getElementById('bb-dashboard-pop');\n" +
            "    if (pop) {\n" +
            "      const sc = pop.querySelector('.bb-pop-scroll');\n" +
            "      if (sc) sc.inert = false;\n" +
            "      const ft = pop.querySelector('.bb-pinned-foot');\n" +
            "      if (ft) ft.inert = false;\n" +
            "      const sh = pop.querySelector('#bb-hover-sheet');\n" +
            "      if (sh) sh.remove();\n" +
            "    }\n" +
            "    if (restoreFocus) { const b = document.querySelector('#bb-dashboard-pop [data-hover-chip=\"' + hoverRole + '\"]') || document.getElementById('bb-sw-lcu-autohover'); if (b) b.focus(); }\n" +
            "  };\n" +
            "  const renderHoverList = () => {\n" +
            "    const listEl = document.getElementById('bb-hover-list');\n" +
            "    if (!listEl) return;\n" +
            "    const lcu = state.league || {};\n" +
            "    const q = (hoverQuery || '').trim().toLowerCase();\n" +
            "    const curVal = hoverDraft[hoverRole] || '';\n" +
            "    const topRaw = (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.getTopChampsByRole === 'function')\n" +
            "      ? (window.__bbInsightsHelpers.getTopChampsByRole(lcu.lcuSummoner, hoverRole) || []) : [];\n" +
            "    const topFiltered = topRaw.filter(x => x && x.champ && (!q || x.champ.toLowerCase().includes(q)));\n" +
            "    const topSet = new Set(topFiltered.map(x => String(x.champ || '').toLowerCase()));\n" +
            "    const rosterFiltered = (champRoster || []).filter(c => {\n" +
            "      const nm = String(c.name || c.alias || '');\n" +
            "      if (!nm) return false;\n" +
            "      if (q && !nm.toLowerCase().includes(q) && !String(c.alias || '').toLowerCase().includes(q)) return false;\n" +
            "      return !topSet.has(nm.toLowerCase()) && !topSet.has(String(c.alias || '').toLowerCase());\n" +
            "    });\n" +
            "    let html = '';\n" +
            "    if (topFiltered.length > 0) {\n" +
            "      html += '<div class=\"bb-hover-sec\">Top played \u00B7 ' + esc(hoverRole) + '</div>';\n" +
            "      html += topFiltered.slice(0, 8).map(x => {\n" +
            "        const sel = curVal.toLowerCase() === String(x.champ || '').toLowerCase();\n" +
            "        const wr = Math.round(Number(x.wr || 0));\n" +
            "        return '<button type=\"button\" class=\"bb-hover-item' + (sel ? ' selected' : '') + '\" data-pick-champ=\"' + esc(x.champ) + '\">' +\n" +
            "          '<span>' + esc(x.champ) + '</span>' +\n" +
            "          '<span class=\"bb-pop-muted\">' + Number(x.games || 0) + 'g \u00B7 <strong class=\"' + (wr >= 55 ? 'bb-good' : (wr < 45 ? 'bb-bad' : '')) + '\">' + wr + '%</strong></span>' +\n" +
            "        '</button>';\n" +
            "      }).join('');\n" +
            "    }\n" +
            "    if (rosterFiltered.length > 0) {\n" +
            "      html += '<div class=\"bb-hover-sec\">All champions (A\u2013Z)</div>';\n" +
            "      html += rosterFiltered.slice(0, 80).map(c => {\n" +
            "        const nm = c.name || c.alias;\n" +
            "        const sel = curVal.toLowerCase() === String(nm).toLowerCase() || curVal.toLowerCase() === String(c.alias || '').toLowerCase();\n" +
            "        return '<button type=\"button\" class=\"bb-hover-item' + (sel ? ' selected' : '') + '\" data-pick-champ=\"' + esc(nm) + '\">' +\n" +
            "          '<span>' + esc(nm) + '</span>' + (sel ? '<span class=\"bb-pop-badge\">Picked</span>' : '') +\n" +
            "        '</button>';\n" +
            "      }).join('');\n" +
            "    }\n" +
            "    if (!html) {\n" +
            "      const rawQ = (hoverQuery || '').trim();\n" +
            "      if (rawQ) {\n" +
            "        html = '<button type=\"button\" class=\"bb-hover-item\" data-pick-champ=\"' + esc(rawQ) + '\"><span>Use \u201C' + esc(rawQ) + '\u201D for ' + esc(hoverRole) + '</span><span class=\"bb-pop-badge\">Enter</span></button>';\n" +
            "      } else {\n" +
            "        html = '<div class=\"bb-pop-muted\" style=\"padding:6px\">' + (champRoster.length === 0 ? 'League client offline \u2014 type a champion name above and press Enter.' : 'No matching champions.') + '</div>';\n" +
            "      }\n" +
            "    }\n" +
            "    listEl.innerHTML = html;\n" +
            "    listEl.querySelectorAll('[data-pick-champ]').forEach(btn => {\n" +
            "      btn.onclick = () => {\n" +
            "        hoverDraft[hoverRole] = btn.dataset.pickChamp;\n" +
            "        hoverQuery = '';\n" +
            "        renderHoverSheet(false);\n" +
            "      };\n" +
            "    });\n" +
            "  };\n" +
            "  const renderHoverSheet = (focusSearch) => {\n" +
            "    const pop = document.getElementById('bb-dashboard-pop');\n" +
            "    if (!pop || !hoverSheetOpen) return;\n" +
            "    const sc = pop.querySelector('.bb-pop-scroll');\n" +
            "    if (sc) sc.inert = true;\n" +
            "    const ft = pop.querySelector('.bb-pinned-foot');\n" +
            "    if (ft) ft.inert = true;\n" +
            "    let scrim = pop.querySelector('#bb-hover-sheet');\n" +
            "    if (!scrim) {\n" +
            "      scrim = document.createElement('div');\n" +
            "      scrim.id = 'bb-hover-sheet';\n" +
            "      scrim.className = 'bb-pop-scrim';\n" +
            "      scrim.setAttribute('role', 'dialog');\n" +
            "      scrim.setAttribute('aria-modal', 'true');\n" +
            "      scrim.setAttribute('aria-labelledby', 'bb-hover-sheet-title');\n" +
            "      pop.append(scrim);\n" +
            "    }\n" +
            "    const roleRows = HOVER_ROLES.map(r => {\n" +
            "      const val = hoverDraft[r] || '';\n" +
            "      const act = hoverRole === r;\n" +
            "      return '<div style=\"display:flex;align-items:center;gap:4px\">' +\n" +
            "        '<button type=\"button\" class=\"bb-hover-role' + (act ? ' active' : '') + '\" data-hover-role=\"' + r + '\">' +\n" +
            "          '<span class=\"bb-hover-role-tag\">' + r + '</span>' +\n" +
            "          '<span class=\"bb-hover-role-val' + (val ? '' : ' none') + '\">' + (val ? esc(val) : 'None') + '</span>' +\n" +
            "        '</button>' +\n" +
            "        (val ? '<button type=\"button\" class=\"bb-icon-btn\" data-clear-role=\"' + r + '\" aria-label=\"Clear ' + r + ' champion\" title=\"Clear ' + r + '\">' + ICONS.x + '</button>' : '') +\n" +
            "      '</div>';\n" +
            "    }).join('');\n" +
            "    scrim.innerHTML =\n" +
            "      '<div class=\"bb-pop-sheet\">' +\n" +
            "        '<div>' +\n" +
            "          '<div style=\"font-size:13px;font-weight:700\" id=\"bb-hover-sheet-title\">Auto-Hover Champions</div>' +\n" +
            "          '<div class=\"bb-pop-muted\">Picked automatically per assigned role in Champ Select.</div>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-hover-roles\">' + roleRows + '</div>' +\n" +
            "        '<input type=\"text\" class=\"bb-hover-search\" id=\"bb-hover-search\" placeholder=\"Search champion for ' + esc(hoverRole) + '\u2026\" value=\"' + esc(hoverQuery) + '\" autocomplete=\"off\" />' +\n" +
            "        '<div class=\"bb-hover-list\" id=\"bb-hover-list\"></div>' +\n" +
            "        '<div style=\"display:flex;justify-content:flex-end;gap:6px;margin-top:2px\">' +\n" +
            "          '<button type=\"button\" class=\"bb-upd-btn\" id=\"bb-hover-cancel\">Cancel</button>' +\n" +
            "          '<button type=\"button\" class=\"bb-upd-btn primary\" id=\"bb-hover-save\">Save picks</button>' +\n" +
            "        '</div>' +\n" +
            "      '</div>';\n" +
            "    scrim.onclick = (ev) => { if (ev.target === scrim) { ev.stopPropagation(); closeHoverSheet(true); } };\n" +
            "    scrim.querySelectorAll('[data-hover-role]').forEach(b => {\n" +
            "      b.onclick = () => { hoverRole = b.dataset.hoverRole; hoverQuery = ''; renderHoverSheet(true); };\n" +
            "    });\n" +
            "    scrim.querySelectorAll('[data-clear-role]').forEach(b => {\n" +
            "      b.onclick = (ev) => { ev.stopPropagation(); delete hoverDraft[b.dataset.clearRole]; renderHoverSheet(false); };\n" +
            "    });\n" +
            "    const inp = scrim.querySelector('#bb-hover-search');\n" +
            "    if (inp) {\n" +
            "      inp.oninput = () => { hoverQuery = inp.value; renderHoverList(); };\n" +
            "      inp.onkeydown = (ev) => {\n" +
            "        if (ev.key === 'Enter') {\n" +
            "          ev.preventDefault();\n" +
            "          const firstBtn = scrim.querySelector('#bb-hover-list [data-pick-champ]');\n" +
            "          if (firstBtn) firstBtn.click();\n" +
            "          else if (inp.value.trim()) { hoverDraft[hoverRole] = inp.value.trim(); hoverQuery = ''; renderHoverSheet(false); }\n" +
            "        }\n" +
            "      };\n" +
            "    }\n" +
            "    scrim.querySelector('#bb-hover-cancel').onclick = () => closeHoverSheet(true);\n" +
            "    scrim.querySelector('#bb-hover-save').onclick = () => {\n" +
            "      const clean = {};\n" +
            "      for (const r of HOVER_ROLES) { if (hoverDraft[r] && String(hoverDraft[r]).trim()) clean[r] = String(hoverDraft[r]).trim(); }\n" +
            "      state.lcuHoverChamps = clean;\n" +
            "      sendAction('setLcuHoverChamps', JSON.stringify(clean));\n" +
            "      hoverSheetOpen = false;\n" +
            "      renderDashboard();\n" +
            "      const chipBtn = document.querySelector('#bb-dashboard-pop [data-hover-chip=\"' + hoverRole + '\"]') || document.getElementById('bb-sw-lcu-autohover');\n" +
            "      if (chipBtn) chipBtn.focus();\n" +
            "    };\n" +
            "    renderHoverList();\n" +
            "    if (focusSearch && inp) inp.focus();\n" +
            "  };\n" +
            "  const openHoverSheet = (initialRole) => {\n" +
            "    if (state.adOnly) return;\n" +
            "    hoverDraft = Object.assign({}, state.lcuHoverChamps || {});\n" +
            "    hoverRole = (initialRole && HOVER_ROLES.includes(initialRole))\n" +
            "      ? initialRole\n" +
            "      : ((state.league && HOVER_ROLES.includes(state.league.csMyRole)) ? state.league.csMyRole : 'MID');\n" +
            "    hoverQuery = '';\n" +
            "    hoverSheetOpen = true;\n" +
            "    if (!rosterRequested || champRoster.length === 0) { rosterRequested = true; sendAction('getChampRoster', ''); }\n" +
            "    if (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.ensureLoaded === 'function') window.__bbInsightsHelpers.ensureLoaded();\n" +
            "    renderHoverSheet(true);\n" +
            "  };\n" +
            "  window.__blitzBlockChampRoster = (list) => {\n" +
            "    champRoster = Array.isArray(list) ? list : [];\n" +
            "    if (hoverSheetOpen) renderHoverList();\n" +
            "  };\n" +
            "  const renderDashboard = () => {\n" +
            "    let pop = document.getElementById('bb-dashboard-pop');\n" +
            "    if (!pop && document.body) {\n" +
            "      pop = document.createElement('div'); pop.id = 'bb-dashboard-pop'; pop.className = 'bb-popover';\n" +
            "      document.body.append(pop);\n" +
            "    }\n" +
            "    if (!pop) return;\n" +
            "    if (hoverSheetOpen) return;\n" +
            "    const prevScroll = pop.querySelector('.bb-pop-scroll');\n" +
            "    const prevScrollTop = prevScroll ? prevScroll.scrollTop : 0;\n" +
            "    const lcu = state.league || {};\n" +
            "    const u = state.update || {};\n" +
            "    const adOnly = !!state.adOnly;\n" +
            "    const disAttr = adOnly ? ' disabled tabindex=\"-1\"' : '';\n" +
            "    const blitzVer = readBlitzVersion();\n" +
            "    const metaVer = (blitzVer ? 'Blitz ' + blitzVer + ' \u00B7 ' : '') + 'filters v' + state.filterVersion;\n" +
            "    const lcuConnected = !adOnly && !!lcu.lcuConnected;\n" +
            "    const lcuPhaseText = adOnly ? '\u25CB Paused' : (lcu.lcuConnected ? '\u25CF ' + esc(lcu.lcuPhase || 'Connected') : '\u25CB Disconnected');\n" +
            "    const updActionable = u.status === 'available' || u.status === 'updating' || u.status === 'error' || u.status === 'failed';\n" +
            "    const hMap = state.lcuHoverChamps || {};\n" +
            "    const blockedNum = state.paused ? 0 : (state.blockedCount || 0);\n" +
            "    const hiddenNum = countHiddenPromos();\n" +
            "    if (dashTab !== 'core' && dashTab !== 'league' && dashTab !== 'system') dashTab = 'core';\n" +
            "    const swRow = (id, label, helper, on, isFirst, disabled, ariaLbl) => {\n" +
            "      return '<div class=\"bb-toggle-row' + (isFirst ? ' first-clean' : '') + '\">' +\n" +
            "        '<div class=\"bb-row-main\"><div>' + label + '</div>' + (helper ? '<small>' + helper + '</small>' : '') + '</div>' +\n" +
            "        '<button type=\"button\" class=\"bb-switch' + (on ? ' on' : '') + '\" id=\"' + id + '\" role=\"switch\" aria-checked=\"' + (on ? 'true' : 'false') + '\" aria-label=\"' + ariaLbl + '\"' + (disabled ? disAttr : '') + '></button>' +\n" +
            "      '</div>';\n" +
            "    };\n" +
            "    const infoNoteHtml = (msg) =>\n" +
            "      '<div class=\"bb-info-note\">' + ICONS.info +\n" +
            "        '<div><div>' + msg + '</div>' +\n" +
            "        '<div style=\"margin-top:6px\"><button type=\"button\" class=\"bb-link-btn\" id=\"bb-restore-extras\">Restore all extras</button></div></div>' +\n" +
            "      '</div>';\n" +
            "    let tabBody = '';\n" +
            "    if (dashTab === 'core') {\n" +
            "      tabBody = swRow('bb-sw-filter', 'Ad &amp; promo filter', state.paused ? 'Paused for this session' : 'Network + CSS rules active', !state.paused, true, false, 'Toggle filter') +\n" +
            "        (adOnly\n" +
            "          ? infoNoteHtml('<strong>Ad-blocking only is on.</strong> Themes, LCU automation, HUD, and Encounters are paused \u2014 your saved settings are kept.')\n" +
            "          : '<div class=\"bb-sec-head\"><span>Audio &amp; Window</span></div>' +\n" +
            "            swRow('bb-sw-mute', 'Mute Blitz audio', '', !!state.muted, true, true, 'Toggle mute') +\n" +
            "            swRow('bb-sw-lcu-focus', 'Auto-focus on Champ Select', '', !!state.lcuAutoFocus, false, true, 'Toggle auto-focus') +\n" +
            "            swRow('bb-sw-lcu-min', 'Minimize during game', '', !!state.lcuMinimizeInGame, false, true, 'Toggle minimize in game'));\n" +
            "    } else if (dashTab === 'league') {\n" +
            "      if (adOnly) {\n" +
            "        tabBody = infoNoteHtml('<strong>League automation paused</strong> in Ad-blocking only mode.');\n" +
            "      } else {\n" +
            "        const tile = (id, label, on, tip) =>\n" +
            "          '<button type=\"button\" class=\"bb-mini-tile' + (on ? ' on' : '') + '\" id=\"' + id + '\" role=\"switch\" aria-checked=\"' + (on ? 'true' : 'false') + '\" title=\"' + esc(tip) + '\">' +\n" +
            "            '<span>' + label + '</span><span class=\"bb-mini-dot\" aria-hidden=\"true\"></span>' +\n" +
            "          '</button>';\n" +
            "        const roleChips = HOVER_ROLES.map(r => {\n" +
            "          const c = hMap[r] || '';\n" +
            "          return '<button type=\"button\" class=\"bb-role-chip' + (c ? ' set' : '') + '\" data-hover-chip=\"' + r + '\" title=\"Configure ' + r + ' auto-hover champion\">' +\n" +
            "            r + (c ? '<span>' + esc(c) + '</span>' : '') +\n" +
            "          '</button>';\n" +
            "        }).join('');\n" +
            "        tabBody =\n" +
            "          '<div class=\"bb-sec-head first\"><span>Queue &amp; Draft (LCU)</span><span class=\"bb-lcu-phase' + (lcuConnected ? '' : ' off') + '\">' + lcuPhaseText + '</span></div>' +\n" +
            "          '<div class=\"bb-mini-grid\">' +\n" +
            "            tile('bb-sw-lcu-accept', 'Auto-accept', !!state.lcuAutoAccept, 'Clicks Ready Check via local LCU') +\n" +
            "            tile('bb-sw-lcu-requeue', 'Auto-requeue', !!state.lcuAutoRequeue, 'One-shot Play Again + queue search when party leader') +\n" +
            "            tile('bb-sw-lcu-automute', 'Auto-mute', !!state.lcuAutoMuteInGame, 'Mute Blitz audio while League is in progress') +\n" +
            "          '</div>' +\n" +
            "          swRow('bb-sw-lcu-autohover', 'Auto-hover preferred champ', '', !!state.lcuAutoHover, false, true, 'Toggle auto-hover preferred champ') +\n" +
            "          '<div class=\"bb-role-chips\">' + roleChips + '</div>' +\n" +
            "          '<div class=\"bb-sec-head\"><span>In-Game &amp; Post-Game</span></div>' +\n" +
            "          swRow('bb-sw-live-hud', 'Live mini-HUD', '', !!state.liveHudEnabled, true, true, 'Toggle live mini-HUD') +\n" +
            "          swRow('bb-sw-live-pg', 'Auto post-game debrief', '', !!state.liveAutoPostGame, false, true, 'Toggle auto post-game');\n" +
            "      }\n" +
            "    } else {\n" +
            "      tabBody =\n" +
            "        '<div class=\"bb-sec-head first\"><span>Customization</span></div>' +\n" +
            "        '<div class=\"bb-card-group' + (adOnly ? ' bb-extras-off' : '') + '\"' + (adOnly ? ' aria-disabled=\"true\"' : '') + '>' +\n" +
            "          '<div class=\"bb-toggle-row first-clean\">' +\n" +
            "            '<div class=\"bb-row-main\"><div>custom.css</div><small>Watched \u00B7 reloads on save</small></div>' +\n" +
            "            '<div class=\"bb-row-right\">' +\n" +
            "              '<button type=\"button\" class=\"bb-upd-btn sm\" id=\"bb-open-css\"' + disAttr + '>Open</button>' +\n" +
            "              '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-reload-css\"' + disAttr + '>Reload</button>' +\n" +
            "            '</div>' +\n" +
            "          '</div>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-sec-head\"><span>Build Info</span></div>' +\n" +
            "        '<div class=\"bb-card-group\">' +\n" +
            "          '<div class=\"bb-foot-row\" style=\"padding:5px 0\">' +\n" +
            "            '<span class=\"bb-pop-muted\">BlitzBlock v' + esc(state.version) + '</span>' +\n" +
            "            '<span class=\"bb-pop-muted\">' + esc(metaVer) + '</span>' +\n" +
            "          '</div>' +\n" +
            "        '</div>';\n" +
            "    }\n" +
            "    const footUpdBtn = u.status === 'checking'\n" +
            "      ? '<button type=\"button\" class=\"bb-link-btn muted\" id=\"bb-upd-btn\" disabled><span class=\"bb-upd-spin\"></span>Checking\u2026</button>'\n" +
            "      : (u.status === 'current'\n" +
            "          ? '<button type=\"button\" class=\"bb-link-btn muted\" id=\"bb-upd-btn\">Up to date \u00B7 Check</button>'\n" +
            "          : '<button type=\"button\" class=\"bb-link-btn muted\" id=\"bb-upd-btn\">Check for updates</button>');\n" +
            "    const pinnedFoot = updActionable\n" +
            "      ? ''\n" +
            "      : '<div class=\"bb-pinned-foot\"><span class=\"bb-pop-muted\">' + esc(metaVer) + '</span>' + footUpdBtn + '</div>';\n" +
            "    pop.innerHTML =\n" +
            "      '<div class=\"bb-pop-scroll\">' +\n" +
            "        '<div class=\"bb-pop-head\">' +\n" +
            "          '<span class=\"bb-pop-title\">BlitzBlock <span class=\"bb-pop-badge\">v' + esc(state.version) + '</span></span>' +\n" +
            "          '<div class=\"bb-mode-seg\" role=\"group\" aria-label=\"Mode\">' +\n" +
            "            '<button type=\"button\" id=\"bb-mode-full\" class=\"' + (!adOnly ? 'active' : '') + '\" aria-pressed=\"' + (!adOnly ? 'true' : 'false') + '\">Full</button>' +\n" +
            "            '<button type=\"button\" id=\"bb-mode-adonly\" class=\"' + (adOnly ? 'active' : '') + '\" aria-pressed=\"' + (adOnly ? 'true' : 'false') + '\">Ads only</button>' +\n" +
            "          '</div>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-pop-counters\"><strong class=\"bb-count-accent\">' + blockedNum + '</strong> requests blocked \u00B7 <strong>' + hiddenNum + '</strong> promos hidden \u00B7 filters v' + state.filterVersion + '</div>' +\n" +
            "        (updActionable ? updateCard() : '') +\n" +
            "        '<div class=\"bb-tabs\" role=\"tablist\" aria-label=\"Settings sections\">' +\n" +
            "          '<button type=\"button\" role=\"tab\" data-bb-tab=\"core\" class=\"' + (dashTab === 'core' ? 'active' : '') + '\" aria-selected=\"' + (dashTab === 'core' ? 'true' : 'false') + '\">Core</button>' +\n" +
            "          '<button type=\"button\" role=\"tab\" data-bb-tab=\"league\" class=\"' + (dashTab === 'league' ? 'active' : '') + '\" aria-selected=\"' + (dashTab === 'league' ? 'true' : 'false') + '\"><span class=\"bb-tab-dot' + (lcuConnected ? '' : ' off') + '\" aria-hidden=\"true\"></span>League</button>' +\n" +
            "          '<button type=\"button\" role=\"tab\" data-bb-tab=\"system\" class=\"' + (dashTab === 'system' ? 'active' : '') + '\" aria-selected=\"' + (dashTab === 'system' ? 'true' : 'false') + '\">System</button>' +\n" +
            "        '</div>' +\n" +
            "        tabBody +\n" +
            "      '</div>' +\n" +
            "      pinnedFoot;\n" +
            "    const newScroll = pop.querySelector('.bb-pop-scroll');\n" +
            "    if (newScroll && prevScrollTop > 0) newScroll.scrollTop = prevScrollTop;\n" +
            "    const tabBtns = Array.from(pop.querySelectorAll('[data-bb-tab]'));\n" +
            "    tabBtns.forEach((tb, idx) => {\n" +
            "      tb.onclick = () => { dashTab = tb.dataset.bbTab; renderDashboard(); };\n" +
            "      tb.onkeydown = (ev) => {\n" +
            "        if (ev.key !== 'ArrowLeft' && ev.key !== 'ArrowRight') return;\n" +
            "        ev.preventDefault();\n" +
            "        const next = tabBtns[(idx + (ev.key === 'ArrowRight' ? 1 : tabBtns.length - 1)) % tabBtns.length];\n" +
            "        if (next) { dashTab = next.dataset.bbTab; renderDashboard(); const f = pop.querySelector('[data-bb-tab=\"' + dashTab + '\"]'); if (f) f.focus(); }\n" +
            "      };\n" +
            "    });\n" +
            "    const onClick = (id, fn) => { const el = pop.querySelector('#' + id); if (el) el.onclick = fn; };\n" +
            "    onClick('bb-mode-full', () => { if (state.adOnly) setAdOnlyMode(false); });\n" +
            "    onClick('bb-mode-adonly', () => { if (!state.adOnly) openAdOnlyConfirm(); });\n" +
            "    onClick('bb-restore-extras', () => { if (state.adOnly) setAdOnlyMode(false); });\n" +
            "    onClick('bb-sw-filter', () => { state.paused = !state.paused; applyStyles(); renderAll(); sendAction('setPaused', state.paused); });\n" +
            "    onClick('bb-sw-mute', () => { if (state.adOnly) return; state.muted = !state.muted; applyMute(); renderAll(); sendAction('setMuted', state.muted); });\n" +
            "    onClick('bb-sw-lcu-focus', () => { if (state.adOnly) return; state.lcuAutoFocus = !state.lcuAutoFocus; renderAll(); sendAction('setLcuAutoFocus', state.lcuAutoFocus); });\n" +
            "    onClick('bb-sw-lcu-min', () => { if (state.adOnly) return; state.lcuMinimizeInGame = !state.lcuMinimizeInGame; renderAll(); sendAction('setLcuMinimizeInGame', state.lcuMinimizeInGame); });\n" +
            "    onClick('bb-sw-lcu-accept', () => { if (state.adOnly) return; state.lcuAutoAccept = !state.lcuAutoAccept; renderAll(); sendAction('setLcuAutoAccept', state.lcuAutoAccept); });\n" +
            "    onClick('bb-sw-lcu-automute', () => { if (state.adOnly) return; state.lcuAutoMuteInGame = !state.lcuAutoMuteInGame; applyMute(); renderAll(); sendAction('setLcuAutoMuteInGame', state.lcuAutoMuteInGame); });\n" +
            "    onClick('bb-sw-lcu-autohover', () => { if (state.adOnly) return; state.lcuAutoHover = !state.lcuAutoHover; renderAll(); sendAction('setLcuAutoHover', state.lcuAutoHover); });\n" +
            "    pop.querySelectorAll('[data-hover-chip]').forEach(b => {\n" +
            "      b.onclick = (ev) => { ev.stopPropagation(); openHoverSheet(b.dataset.hoverChip); };\n" +
            "    });\n" +
            "    onClick('bb-sw-lcu-requeue', () => { if (state.adOnly) return; state.lcuAutoRequeue = !state.lcuAutoRequeue; renderAll(); sendAction('setLcuAutoRequeue', state.lcuAutoRequeue); });\n" +
            "    onClick('bb-sw-live-hud', () => { if (state.adOnly) return; state.liveHudEnabled = !state.liveHudEnabled; renderAll(); sendAction('setLiveHudEnabled', state.liveHudEnabled); });\n" +
            "    onClick('bb-sw-live-pg', () => { if (state.adOnly) return; state.liveAutoPostGame = !state.liveAutoPostGame; renderAll(); sendAction('setLiveAutoPostGame', state.liveAutoPostGame); });\n" +
            "    onClick('bb-reload-css', () => { if (state.adOnly) return; sendAction('reloadCustomCss', ''); });\n" +
            "    onClick('bb-open-css', () => { if (state.adOnly) return; sendAction('openCustomCss', ''); });\n" +
            "    const ub = pop.querySelector('#bb-upd-btn');\n" +
            "    if (ub) ub.onclick = () => {\n" +
            "      const curU = state.update || {};\n" +
            "      if (curU.status === 'available') { state.update = { status: 'updating', version: curU.version }; renderAll(); sendAction('applyUpdate', ''); }\n" +
            "      else { state.update = { status: 'checking' }; renderAll(); sendAction('checkUpdate', ''); }\n" +
            "    };\n" +
            "  };\n" +
            "  const updateSwatchDot = () => {\n" +
            "    const dot = document.querySelector('#bb-theme-trigger .bb-swatch-dot');\n" +
            "    if (!dot) return;\n" +
            "    const l = state.league || {};\n" +
            "    const effId = state.effectiveTheme || (isRegionThemeActive() ? l.activeRegionTheme : state.theme) || state.theme;\n" +
            "    const active = THEMES.find(t => t.id === effId) || THEMES[1];\n" +
            "    let acc = active.accent;\n" +
            "    if (!isAccentSuppressed()) {\n" +
            "      const h = accentDraft ? accentDraft.hue : (typeof state.customAccentHue === 'number' ? state.customAccentHue : -1);\n" +
            "      const s = accentDraft ? accentDraft.sat : (typeof state.customAccentSat === 'number' ? state.customAccentSat : 100);\n" +
            "      if (h >= 0) acc = 'hsl(' + h + 'deg ' + s + '% 74%)';\n" +
            "    }\n" +
            "    dot.style.background = 'conic-gradient(' + acc + ' 0 180deg, ' + active.surface + ' 180deg 360deg)';\n" +
            "  };\n" +
            "  const renderThemePop = () => {\n" +
            "    let pop = document.getElementById('bb-theme-pop');\n" +
            "    if (!pop && document.body) {\n" +
            "      pop = document.createElement('div'); pop.id = 'bb-theme-pop'; pop.className = 'bb-popover';\n" +
            "      document.body.append(pop);\n" +
            "    }\n" +
            "    if (!pop || accentDraft) return;\n" +
            "    const l = state.league || {};\n" +
            "    const regionOn = !!state.autoRegionTheme;\n" +
            "    const regionActive = isRegionThemeActive();\n" +
            "    const regionWins = state.regionThemeWinsAccent !== false;\n" +
            "    const effId = state.effectiveTheme || (regionActive ? l.activeRegionTheme : state.theme) || state.theme;\n" +
            "    const effTheme = THEMES.find(t => t.id === effId) || THEMES[1];\n" +
            "    const hasCustom = typeof state.customAccentHue === 'number' && state.customAccentHue >= 0;\n" +
            "    const curHue = hasCustom ? state.customAccentHue : effTheme.hue;\n" +
            "    const curSat = hasCustom ? (typeof state.customAccentSat === 'number' ? state.customAccentSat : 100) : Math.max(25, effTheme.sat);\n" +
            "    const suppressed = isAccentSuppressed();\n" +
            "    const pillHsl = hasCustom ? (curHue + 'deg ' + curSat + '% 74%') : '';\n" +
            "    const pillStyle = pillHsl ? ('color:hsl(' + pillHsl + ') !important;background:hsla(' + pillHsl + ' / 0.14) !important;border-color:hsla(' + pillHsl + ' / 0.38) !important;') : '';\n" +
            "    const regionSub = regionOn && l.activeRegionLabel\n" +
            "      ? (l.activeChamp ? esc(l.activeChamp) + ' \u2192 ' + esc(l.activeRegionLabel) : 'Active: ' + esc(l.activeRegionLabel))\n" +
            "      : 'Switches theme in-game by champion lore';\n" +
            "    const cards = THEMES.map(t => {\n" +
            "      const sel = t.id === state.theme;\n" +
            "      const isEffOverride = regionActive && t.id === effId && !sel;\n" +
            "      const rightBadge = sel ? '<span class=\"bb-theme-check\">\u2713</span>' : (isEffOverride ? '<span class=\"bb-pop-badge\">Auto</span>' : (t.isNew ? '<span class=\"bb-new-tag\">New</span>' : ''));\n" +
            "      return '<button type=\"button\" class=\"bb-theme-card ' + (sel || isEffOverride ? 'selected' : '') + '\" data-bb-theme=\"' + t.id + '\">' +\n" +
            "        '<div class=\"bb-theme-bar\" style=\"background:' + (t.barBg || t.bg) + '\">' +\n" +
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
            "      '<div class=\"bb-inset bb-region-card\">' +\n" +
            "        '<div class=\"bb-region-top\">' +\n" +
            "          '<div>' +\n" +
            "            '<div class=\"bb-region-title\"><span>Auto-match champion region</span>' + (regionOn && l.activeRegionLabel ? '<span class=\"bb-pill\">Auto \u00B7 ' + esc(l.activeRegionLabel) + '</span>' : '') + '</div>' +\n" +
            "            '<div class=\"bb-region-sub\">' + regionSub + '</div>' +\n" +
            "          '</div>' +\n" +
            "          '<button type=\"button\" class=\"bb-switch ' + (regionOn ? 'on' : '') + '\" id=\"bb-sw-auto-region\" role=\"switch\" aria-checked=\"' + (regionOn ? 'true' : 'false') + '\" aria-label=\"Auto-match champion region\"></button>' +\n" +
            "        '</div>' +\n" +
            "        (regionOn ? '<div class=\"bb-seg\" style=\"margin-top:7px\" role=\"group\" aria-label=\"Accent priority when region theme is active\">' +\n" +
            "          '<button type=\"button\" class=\"' + (regionWins ? 'active' : '') + '\" data-reg-wins=\"true\">Region wins</button>' +\n" +
            "          '<button type=\"button\" class=\"' + (!regionWins ? 'active' : '') + '\" data-reg-wins=\"false\">Keep accent</button>' +\n" +
            "        '</div>' : '') +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-theme-grid\">' + cards + '</div>' +\n" +
            "      '<div class=\"bb-inset bb-accent-studio\">' +\n" +
            "        '<div class=\"bb-accent-head\">' +\n" +
            "          '<strong style=\"font-size:11.5px\">Accent Studio</strong>' +\n" +
            "          '<div class=\"bb-accent-head-r\">' +\n" +
            "            '<span class=\"bb-ver-pill bb-accent-preview-pill\" id=\"bb-accent-preview-pill\" style=\"' + pillStyle + '\" aria-hidden=\"true\"><span class=\"bb-ver-dot\"></span>BB v' + esc(state.version) + '</span>' +\n" +
            "            '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-accent-reset\"' + (!hasCustom ? ' disabled' : '') + '>Reset</button>' +\n" +
            "          '</div>' +\n" +
            "        '</div>' +\n" +
            "        '<div>' +\n" +
            "          '<div class=\"bb-slider-lbl\"><span class=\"bb-pop-muted\">Hue</span><span id=\"bb-accent-hue-val\">' + curHue + '\u00B0' + (!hasCustom ? ' \u00B7 theme' : '') + '</span></div>' +\n" +
            "          '<input type=\"range\" class=\"bb-hue-slider\" id=\"bb-accent-hue\" min=\"0\" max=\"359\" value=\"' + curHue + '\" aria-label=\"Custom accent hue\" />' +\n" +
            "        '</div>' +\n" +
            "        '<div>' +\n" +
            "          '<div class=\"bb-slider-lbl\"><span class=\"bb-pop-muted\">Saturation</span><span id=\"bb-accent-sat-val\">' + curSat + '%</span></div>' +\n" +
            "          '<input type=\"range\" class=\"bb-sat-slider\" id=\"bb-accent-sat\" min=\"25\" max=\"100\" value=\"' + curSat + '\" style=\"background:linear-gradient(90deg, hsl(' + curHue + 'deg 25% 58%), hsl(' + curHue + 'deg 100% 74%))\" aria-label=\"Custom accent saturation\" />' +\n" +
            "        '</div>' +\n" +
            "        (suppressed && hasCustom ? '<div class=\"bb-pop-muted\" style=\"font-size:10px\">Paused while active region theme wins</div>' : '') +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-pop-foot\">' +\n" +
            "        '<span class=\"bb-pop-muted\">custom.css \u00B7 watched</span>' +\n" +
            "        '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-edit-css\">Edit custom.css</button>' +\n" +
            "      '</div>';\n" +
            "    pop.querySelector('#bb-sw-auto-region').onclick = () => {\n" +
            "      state.autoRegionTheme = !state.autoRegionTheme;\n" +
            "      applyStyles(); updateSwatchDot(); renderThemePop();\n" +
            "      sendAction('setAutoRegionTheme', state.autoRegionTheme);\n" +
            "    };\n" +
            "    pop.querySelectorAll('[data-reg-wins]').forEach(btn => {\n" +
            "      btn.onclick = () => {\n" +
            "        state.regionThemeWinsAccent = btn.dataset.regWins === 'true';\n" +
            "        applyStyles(); updateSwatchDot(); renderThemePop();\n" +
            "        sendAction('setRegionThemeWinsAccent', state.regionThemeWinsAccent);\n" +
            "      };\n" +
            "    });\n" +
            "    pop.querySelectorAll('[data-bb-theme]').forEach(btn => {\n" +
            "      btn.onclick = () => { state.theme = btn.dataset.bbTheme; renderAll(); sendAction('setTheme', state.theme); };\n" +
            "    });\n" +
            "    const hueEl = pop.querySelector('#bb-accent-hue');\n" +
            "    const satEl = pop.querySelector('#bb-accent-sat');\n" +
            "    const hueValEl = pop.querySelector('#bb-accent-hue-val');\n" +
            "    const satValEl = pop.querySelector('#bb-accent-sat-val');\n" +
            "    const prevPill = pop.querySelector('#bb-accent-preview-pill');\n" +
            "    const resetBtn = pop.querySelector('#bb-accent-reset');\n" +
            "    const previewAccent = () => {\n" +
            "      const h = Math.max(0, Math.min(359, parseInt(hueEl.value, 10) || 0));\n" +
            "      const s = Math.max(25, Math.min(100, parseInt(satEl.value, 10) || 100));\n" +
            "      accentDraft = { hue: h, sat: s };\n" +
            "      if (hueValEl) hueValEl.textContent = h + '\u00B0';\n" +
            "      if (satValEl) satValEl.textContent = s + '%';\n" +
            "      if (satEl) satEl.style.background = 'linear-gradient(90deg, hsl(' + h + 'deg 25% 58%), hsl(' + h + 'deg 100% 74%))';\n" +
            "      if (prevPill) {\n" +
            "        const p = h + 'deg ' + s + '% 74%';\n" +
            "        prevPill.style.setProperty('color', 'hsl(' + p + ')', 'important');\n" +
            "        prevPill.style.setProperty('background', 'hsla(' + p + ' / 0.14)', 'important');\n" +
            "        prevPill.style.setProperty('border-color', 'hsla(' + p + ' / 0.38)', 'important');\n" +
            "      }\n" +
            "      if (resetBtn) resetBtn.disabled = false;\n" +
            "      setStyle('blitzblock-accent-style', state.adOnly ? '' : computeEffectiveAccentCss());\n" +
            "      updateSwatchDot();\n" +
            "    };\n" +
            "    const commitAccent = () => {\n" +
            "      const h = Math.max(0, Math.min(359, parseInt(hueEl.value, 10) || 0));\n" +
            "      const s = Math.max(25, Math.min(100, parseInt(satEl.value, 10) || 100));\n" +
            "      accentDraft = null;\n" +
            "      state.customAccentHue = h;\n" +
            "      state.customAccentSat = s;\n" +
            "      applyStyles();\n" +
            "      updateSwatchDot();\n" +
            "      sendAction('setCustomAccent', JSON.stringify({ hue: h, sat: s }));\n" +
            "    };\n" +
            "    if (hueEl) { hueEl.oninput = previewAccent; hueEl.onchange = commitAccent; }\n" +
            "    if (satEl) { satEl.oninput = previewAccent; satEl.onchange = commitAccent; }\n" +
            "    if (resetBtn) resetBtn.onclick = () => {\n" +
            "      accentDraft = null;\n" +
            "      state.customAccentHue = -1;\n" +
            "      state.customAccentSat = 100;\n" +
            "      applyStyles();\n" +
            "      updateSwatchDot();\n" +
            "      renderThemePop();\n" +
            "      sendAction('setCustomAccent', 'reset');\n" +
            "    };\n" +
            "    pop.querySelector('#bb-edit-css').onclick = () => sendAction('openCustomCss', '');\n" +
            "  };\n" +
            "  const clearAccentDraft = () => {\n" +
            "    if (!accentDraft) return;\n" +
            "    accentDraft = null;\n" +
            "    applyStyles();\n" +
            "    updateSwatchDot();\n" +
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
            "          const tp = document.getElementById('bb-theme-pop'); if (tp && tp.classList.contains('open')) { tp.classList.remove('open'); clearAccentDraft(); }\n" +
            "          hoverSheetOpen = false;\n" +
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
            "      clearAccentDraft();\n" +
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
            "          const dp = document.getElementById('bb-dashboard-pop'); if (dp) { hoverSheetOpen = false; dp.classList.remove('open'); }\n" +
            "          clearAccentDraft();\n" +
            "          renderThemePop();\n" +
            "          const tp = document.getElementById('bb-theme-pop');\n" +
            "          if (tp) { tp.classList.toggle('open'); if (tp.classList.contains('open')) positionPopover(tp, btn); }\n" +
            "        };\n" +
            "      }\n" +
            "      if (!btn.isConnected) slot.append(btn);\n" +
            "      updateSwatchDot();\n" +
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
            "    const skipSel = '#bb-health-wrap, #bb-dashboard-pop, #bb-theme-pop, #bb-ext-menu, #bb-live-hud, #bb-postgame-toast, #bb-cs-whisper, nav, aside, [role=\"tablist\"], [role=\"navigation\"]';\n" +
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
            "  const stopPgTimer = () => {\n" +
            "    if (pgTimerId) { clearInterval(pgTimerId); pgTimerId = null; }\n" +
            "  };\n" +
            "  const updatePgTimerDom = () => {\n" +
            "    const l = state.league || {};\n" +
            "    const bar = document.getElementById('bb-pg-bar-fill');\n" +
            "    const txt = document.getElementById('bb-pg-timer-txt');\n" +
            "    const pct = pgPinned ? 100 : Math.max(0, Math.min(100, Math.round((pgRemainingMs / 18000) * 100)));\n" +
            "    if (bar) bar.style.width = pct + '%';\n" +
            "    if (txt) {\n" +
            "      if (pgPinned) txt.textContent = 'Pinned open';\n" +
            "      else if (l.autoRequeueActive) txt.textContent = 'Waiting for requeue\u2026';\n" +
            "      else if (pgHovered || pgFocused) txt.textContent = 'Paused on hover (' + Math.ceil(pgRemainingMs / 1000) + 's)';\n" +
            "      else txt.textContent = 'Auto-fades in ' + Math.max(1, Math.ceil(pgRemainingMs / 1000)) + 's \u00B7 pauses on hover';\n" +
            "    }\n" +
            "  };\n" +
            "  const startPgTimer = () => {\n" +
            "    if (pgTimerId) return;\n" +
            "    pgLastTick = Date.now();\n" +
            "    pgTimerId = setInterval(() => {\n" +
            "      const now = Date.now();\n" +
            "      const dt = Math.min(500, Math.max(0, now - pgLastTick));\n" +
            "      pgLastTick = now;\n" +
            "      const l = state.league || {};\n" +
            "      if (!pgOpen || state.adOnly || !state.liveAutoPostGame || l.liveActive || l.lcuPhase === 'ChampSelect') {\n" +
            "        stopPgTimer();\n" +
            "        return;\n" +
            "      }\n" +
            "      if (!pgPinned && !pgHovered && !pgFocused && !l.autoRequeueActive) {\n" +
            "        pgRemainingMs = Math.max(0, pgRemainingMs - dt);\n" +
            "        if (pgRemainingMs <= 0) {\n" +
            "          pgOpen = false; pgDismissedInit = true; stopPgTimer();\n" +
            "          const t = document.getElementById('bb-postgame-toast');\n" +
            "          if (t) t.classList.remove('visible');\n" +
            "          return;\n" +
            "        }\n" +
            "      }\n" +
            "      updatePgTimerDom();\n" +
            "    }, 100);\n" +
            "  };\n" +
            "  const fmtObjTimer = (sec) => {\n" +
            "    const s = Math.max(0, Math.round(Number(sec) || 0));\n" +
            "    if (s === 0) return { text: 'Up', cls: 'up' };\n" +
            "    const m = Math.floor(s / 60);\n" +
            "    const rem = String(s % 60).padStart(2, '0');\n" +
            "    return { text: m + ':' + rem, cls: s < 60 ? 'soon' : '' };\n" +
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
            "      const cspmNum = Number(l.liveCsPerMin || 0);\n" +
            "      const cspm = cspmNum.toFixed(1);\n" +
            "      let csBadgeHtml = '<span class=\"bb-pop-muted\">/ 8.0</span>';\n" +
            "      if (l.liveHasLaneOpp) {\n" +
            "        const diff = Math.round(Number(l.liveLaneCsDiff || 0));\n" +
            "        const sign = diff > 0 ? '+' : '';\n" +
            "        const oppTxt = l.liveLaneOpp ? ' vs ' + esc(l.liveLaneOpp) : ' vs opp';\n" +
            "        const cls = diff > 0 ? 'good' : (diff < 0 ? 'bad' : 'muted');\n" +
            "        csBadgeHtml = '<span class=\"bb-pill ' + cls + '\" title=\"Lane CS diff\">' + sign + diff + oppTxt + '</span>';\n" +
            "      } else {\n" +
            "        if (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.ensureLoaded === 'function') window.__bbInsightsHelpers.ensureLoaded();\n" +
            "        const avgObj = (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.getPersonalCsAvg === 'function')\n" +
            "          ? window.__bbInsightsHelpers.getPersonalCsAvg(l.lcuSummoner, l.liveChampion) : null;\n" +
            "        if (avgObj && Number(avgObj.avg) > 0) {\n" +
            "          const delta = cspmNum - Number(avgObj.avg);\n" +
            "          const cls = delta >= 0 ? 'good' : (delta < -0.5 ? 'bad' : 'muted');\n" +
            "          csBadgeHtml = '<span class=\"bb-pill ' + cls + '\" title=\"vs your ' + Number(avgObj.avg).toFixed(1) + ' avg\">' + (delta >= 0 ? '+' : '') + delta.toFixed(1) + ' vs avg</span>';\n" +
            "        }\n" +
            "      }\n" +
            "      const modeUp = String(l.liveMode || '').toUpperCase();\n" +
            "      const hasTimers = modeUp === 'CLASSIC' && typeof l.liveDragonIn === 'number' && l.liveDragonIn >= 0;\n" +
            "      let band2Html = '';\n" +
            "      if (hasTimers) {\n" +
            "        const dT = fmtObjTimer(l.liveDragonIn);\n" +
            "        const pT = fmtObjTimer(typeof l.livePitIn === 'number' && l.livePitIn >= 0 ? l.livePitIn : 0);\n" +
            "        const dLbl = l.liveDragonLabel === 'Elder' ? 'Elder' : 'Dragon';\n" +
            "        const pLbl = esc(l.livePitName || 'Grubs');\n" +
            "        band2Html =\n" +
            "          '<div class=\"bb-live-timers\">' +\n" +
            "            '<div class=\"bb-live-timer ' + dT.cls + '\"><span class=\"bb-live-t-lbl\">' + dLbl + '</span><strong class=\"bb-live-t-val\">' + dT.text + '</strong></div>' +\n" +
            "            '<div class=\"bb-live-timer ' + pT.cls + '\"><span class=\"bb-live-t-lbl\">' + pLbl + '</span><strong class=\"bb-live-t-val\">' + pT.text + '</strong></div>' +\n" +
            "          '</div>';\n" +
            "      } else if (modeUp && modeUp !== 'CLASSIC') {\n" +
            "        band2Html = '<div class=\"bb-live-aram\"><span class=\"bb-pop-muted\">' + esc(modeUp) + ' Mode</span><span class=\"bb-pill muted\">SR Objectives N/A</span></div>';\n" +
            "      }\n" +
            "      const goldTxt = Number(l.liveGold || 0).toLocaleString();\n" +
            "      hud.innerHTML =\n" +
            "        '<div class=\"bb-live-head\">' +\n" +
            "          '<strong>Live \u00B7 ' + mins + ':' + secs + (l.liveChampion ? ' \u00B7 ' + esc(l.liveChampion) : '') + '</strong>' +\n" +
            "          '<button type=\"button\" class=\"bb-icon-btn\" id=\"bb-hud-hide\" aria-label=\"Hide HUD\" title=\"Hide HUD\">' + ICONS.x + '</button>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-live-row\"><span class=\"bb-pop-muted\">CS/min</span><span class=\"bb-live-cs-r\"><strong class=\"' + (cspmNum >= 7 ? 'bb-good' : '') + '\">' + cspm + '</strong>' + csBadgeHtml + '</span></div>' +\n" +
            "        '<div class=\"bb-live-row\"><span class=\"bb-pop-muted\">Current Gold</span><strong style=\"color:hsla(var(--primary-hsl, 266deg 100% 79%)/1)\">' + goldTxt + 'g</strong></div>' +\n" +
            "        '<div class=\"bb-live-row\"><span class=\"bb-pop-muted\">KDA \u00B7 CS</span><strong>' + (l.liveKills || 0) + '/' + (l.liveDeaths || 0) + '/' + (l.liveAssists || 0) + ' \u00B7 ' + (l.liveCs || 0) + '</strong></div>' +\n" +
            "        band2Html;\n" +
            "      hud.querySelector('#bb-hud-hide').onclick = () => { liveDismissed = true; renderLiveHud(); };\n" +
            "    }\n" +
            "    renderPostGameDebrief();\n" +
            "    renderChampSelectWhisper();\n" +
            "  };\n" +
            "  const renderPostGameDebrief = () => {\n" +
            "    if (!document.body) return;\n" +
            "    const l = state.league || {};\n" +
            "    let toast = document.getElementById('bb-postgame-toast');\n" +
            "    if (!toast) {\n" +
            "      toast = document.createElement('div');\n" +
            "      toast.id = 'bb-postgame-toast';\n" +
            "      toast.setAttribute('role', 'region');\n" +
            "      toast.setAttribute('aria-label', 'Post-game debrief');\n" +
            "      toast.addEventListener('mouseenter', () => { pgHovered = true; updatePgTimerDom(); });\n" +
            "      toast.addEventListener('mouseleave', () => { pgHovered = false; updatePgTimerDom(); });\n" +
            "      toast.addEventListener('focusin', () => { pgFocused = true; updatePgTimerDom(); });\n" +
            "      toast.addEventListener('focusout', () => { pgFocused = false; updatePgTimerDom(); });\n" +
            "      document.body.append(toast);\n" +
            "    }\n" +
            "    if (l.liveActive || l.lcuPhase === 'ChampSelect') {\n" +
            "      pgOpen = false; pgPinned = false; pgDismissedInit = false; stopPgTimer();\n" +
            "      toast.classList.remove('visible');\n" +
            "      return;\n" +
            "    }\n" +
            "    const seq = Number(l.postGameSeq || 0);\n" +
            "    const reqNow = !!l.autoRequeueActive;\n" +
            "    if (seq > lastPostGameSeq) {\n" +
            "      lastPostGameSeq = seq; pgOpen = true; pgPinned = false; pgRemainingMs = 18000; pgRenderedSig = '';\n" +
            "      if (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.ensureLoaded === 'function') window.__bbInsightsHelpers.ensureLoaded();\n" +
            "    } else if (reqNow && !prevAutoRequeue) {\n" +
            "      pgOpen = true; pgRemainingMs = 18000; pgRenderedSig = '';\n" +
            "    } else if (lastPostGameSeq === 0 && (l.postGameRecent || reqNow) && !pgDismissedInit && !pgOpen) {\n" +
            "      pgOpen = true; pgPinned = false; pgRemainingMs = 18000; pgRenderedSig = '';\n" +
            "      if (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.ensureLoaded === 'function') window.__bbInsightsHelpers.ensureLoaded();\n" +
            "    }\n" +
            "    prevAutoRequeue = reqNow;\n" +
            "    const showPg = Boolean(!state.adOnly && state.liveAutoPostGame && !l.liveActive && pgOpen);\n" +
            "    toast.classList.toggle('visible', showPg);\n" +
            "    if (!showPg) { stopPgTimer(); return; }\n" +
            "    startPgTimer();\n" +
            "    const debrief = l.postGameDebrief || null;\n" +
            "    const hasOutcome = Boolean(debrief && !debrief.fallback && typeof debrief.win === 'boolean');\n" +
            "    const isWin = hasOutcome && debrief.win;\n" +
            "    toast.classList.toggle('win', hasOutcome && isWin);\n" +
            "    toast.classList.toggle('loss', hasOutcome && !isWin);\n" +
            "    const leversRes = (debrief && window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.getDebriefLevers === 'function')\n" +
            "      ? window.__bbInsightsHelpers.getDebriefLevers(l.lcuSummoner, debrief) : null;\n" +
            "    const levers = (leversRes && Array.isArray(leversRes.levers)) ? leversRes.levers.slice(0, 2) : [];\n" +
            "    const encList = (debrief && window.__bbEncountersHelpers && typeof window.__bbEncountersHelpers.getMatchUpdates === 'function')\n" +
            "      ? (window.__bbEncountersHelpers.getMatchUpdates(l.lcuSummoner, debrief) || []) : [];\n" +
            "    const firstEnc = encList.length > 0 ? encList[0] : null;\n" +
            "    const sig = JSON.stringify([seq, !!pgPinned, !!l.autoRequeueActive, debrief && debrief.gameId, debrief && debrief.fallback, debrief && debrief.win, debrief && debrief.champ, debrief && debrief.kills, debrief && debrief.deaths, debrief && debrief.assists, levers.length, levers[0] && levers[0].deltaText, firstEnc && firstEnc.name, firstEnc && firstEnc.totalG]);\n" +
            "    if (sig === pgRenderedSig) { updatePgTimerDom(); return; }\n" +
            "    pgRenderedSig = sig;\n" +
            "    const outcomeLbl = hasOutcome ? (isWin ? 'VICTORY' : 'DEFEAT') : 'MATCH ENDED';\n" +
            "    const outcomeCls = hasOutcome ? (isWin ? 'bb-good' : 'bb-bad') : '';\n" +
            "    const dotCls = hasOutcome ? (isWin ? 'win' : 'loss') : '';\n" +
            "    const durM = debrief && debrief.duration ? Math.round(Number(debrief.duration) / 60) + 'm' : '';\n" +
            "    const metaStr = debrief && debrief.champ\n" +
            "      ? ' \u00B7 ' + esc(debrief.champ) + ' ' + (debrief.kills || 0) + '/' + (debrief.deaths || 0) + '/' + (debrief.assists || 0)\n" +
            "      : '';\n" +
            "    let row2Html = '';\n" +
            "    if (levers.length > 0) {\n" +
            "      row2Html = '<div class=\"bb-pg-levers\">' + levers.map(lv =>\n" +
            "        '<div class=\"bb-inset-deep bb-pg-lever\">' +\n" +
            "          '<span class=\"bb-pop-muted\">' + esc(lv.label) + '</span>' +\n" +
            "          '<span class=\"bb-pg-val\"><strong>' + esc(lv.current) + '</strong><span class=\"bb-pill ' + (lv.good ? 'good' : 'bad') + '\">' + esc(lv.deltaText) + '</span></span>' +\n" +
            "        '</div>'\n" +
            "      ).join('') + '</div>';\n" +
            "    } else if (debrief) {\n" +
            "      const csmTxt = debrief.csm ? Number(debrief.csm).toFixed(1) + '/m' : '';\n" +
            "      row2Html = '<div class=\"bb-pg-levers\">' +\n" +
            "        '<div class=\"bb-inset-deep bb-pg-lever\"><span class=\"bb-pop-muted\">Farm</span><strong>' + (debrief.cs || 0) + ' CS' + (csmTxt ? ' (' + csmTxt + ')' : '') + '</strong></div>' +\n" +
            "        '<div class=\"bb-inset-deep bb-pg-lever\"><span class=\"bb-pop-muted\">Vision \u00B7 KP</span><strong>' + (debrief.visionScore || 0) + ' vis \u00B7 ' + (debrief.kp || 0) + '% KP</strong></div>' +\n" +
            "      '</div>';\n" +
            "    } else {\n" +
            "      row2Html = '<div class=\"bb-inset-deep bb-pop-muted\">BlitzBlock focused for Post-Game</div>';\n" +
            "    }\n" +
            "    let row3Html = '';\n" +
            "    if (firstEnc) {\n" +
            "      const recStr = firstEnc.sameTeam\n" +
            "        ? 'With <strong class=\"bb-sky\">' + esc(firstEnc.name) + '</strong> \u00B7 now ' + (firstEnc.withW || 0) + 'W-' + (firstEnc.withL || 0) + 'L'\n" +
            "        : 'vs <strong class=\"bb-bad\">' + esc(firstEnc.name) + '</strong> \u00B7 now ' + (firstEnc.againstW || 0) + 'W-' + (firstEnc.againstL || 0) + 'L';\n" +
            "      row3Html = '<div class=\"bb-pg-enc\"><span>' + recStr + '</span></div>';\n" +
            "    }\n" +
            "    const requeueHtml = l.autoRequeueActive\n" +
            "      ? '<div class=\"bb-pg-requeue\"><span>Auto-requeueing\u2026</span><button type=\"button\" class=\"bb-upd-btn\" id=\"bb-pg-cancel-requeue\">Cancel requeue</button></div>'\n" +
            "      : '';\n" +
            "    const barCls = hasOutcome ? (isWin ? 'good' : 'bad') : '';\n" +
            "    toast.innerHTML =\n" +
            "      '<div class=\"bb-pg-head\">' +\n" +
            "        '<span class=\"bb-pg-title\"><span class=\"bb-pg-dot ' + dotCls + '\"></span><strong class=\"' + outcomeCls + '\">' + outcomeLbl + '</strong><span>' + metaStr + '</span>' + (durM ? '<span class=\"bb-pop-muted\">' + durM + '</span>' : '') + '</span>' +\n" +
            "        '<span class=\"bb-pg-actions\">' +\n" +
            "          '<button type=\"button\" class=\"bb-icon-btn' + (pgPinned ? ' active' : '') + '\" id=\"bb-pg-pin\" aria-pressed=\"' + (pgPinned ? 'true' : 'false') + '\" title=\"Pin debrief open\">' + ICONS.pin + (pgPinned ? 'Pinned' : '') + '</button>' +\n" +
            "          '<button type=\"button\" class=\"bb-icon-btn\" id=\"bb-pg-close\" aria-label=\"Close debrief\" title=\"Close debrief\">' + ICONS.x + '</button>' +\n" +
            "        '</span>' +\n" +
            "      '</div>' +\n" +
            "      row2Html + row3Html + requeueHtml +\n" +
            "      '<div class=\"bb-pg-timer\">' +\n" +
            "        '<div class=\"bb-track\"><div class=\"bb-fill ' + barCls + '\" id=\"bb-pg-bar-fill\" style=\"width:100%\"></div></div>' +\n" +
            "        '<div class=\"bb-pg-timer-meta\"><span id=\"bb-pg-timer-txt\"></span><span>Click pin to keep</span></div>' +\n" +
            "      '</div>';\n" +
            "    toast.querySelector('#bb-pg-pin').onclick = () => { pgPinned = !pgPinned; pgRenderedSig = ''; renderPostGameDebrief(); };\n" +
            "    toast.querySelector('#bb-pg-close').onclick = () => { pgOpen = false; pgPinned = false; pgDismissedInit = true; stopPgTimer(); toast.classList.remove('visible'); };\n" +
            "    const cr = toast.querySelector('#bb-pg-cancel-requeue');\n" +
            "    if (cr) cr.onclick = () => { sendAction('cancelAutoRequeue', ''); };\n" +
            "    updatePgTimerDom();\n" +
            "  };\n" +
            "  const renderChampSelectWhisper = () => {\n" +
            "    if (!document.body) return;\n" +
            "    const l = state.league || {};\n" +
            "    let el = document.getElementById('bb-cs-whisper');\n" +
            "    if (!el) {\n" +
            "      el = document.createElement('div');\n" +
            "      el.id = 'bb-cs-whisper';\n" +
            "      el.setAttribute('role', 'region');\n" +
            "      el.setAttribute('aria-label', 'Matchup Scout');\n" +
            "      document.body.append(el);\n" +
            "    }\n" +
            "    const inCs = !state.adOnly && l.lcuPhase === 'ChampSelect';\n" +
            "    if (!inCs) {\n" +
            "      csEnteredPhase = false; csWhisperCollapsed = false;\n" +
            "      el.classList.remove('visible');\n" +
            "      return;\n" +
            "    }\n" +
            "    if (!csEnteredPhase) {\n" +
            "      csEnteredPhase = true;\n" +
            "      if (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.ensureLoaded === 'function') window.__bbInsightsHelpers.ensureLoaded();\n" +
            "    }\n" +
            "    el.classList.add('visible');\n" +
            "    const rawEnemies = Array.isArray(l.csEnemies) ? l.csEnemies : [];\n" +
            "    const scout = (window.__bbInsightsHelpers && typeof window.__bbInsightsHelpers.getChampSelectScout === 'function')\n" +
            "      ? window.__bbInsightsHelpers.getChampSelectScout(l.lcuSummoner, l.csMyRole, rawEnemies, csScope) : null;\n" +
            "    const myRole = (scout && scout.myRole) || l.csMyRole || '';\n" +
            "    const rows = (scout && Array.isArray(scout.rows))\n" +
            "      ? scout.rows.slice(0, 5)\n" +
            "      : rawEnemies.slice(0, 5).map(e => ({ champ: e.champ || e.name || '', name: e.name || e.champ || '', locked: !!e.locked, games: 0, wins: 0, losses: 0, wr: 0, tag: 'New', counters: [] }));\n" +
            "    if (csWhisperCollapsed) {\n" +
            "      el.innerHTML =\n" +
            "        '<button type=\"button\" class=\"bb-cs-pill\" id=\"bb-cs-expand\" aria-expanded=\"false\">' +\n" +
            "          '<span>Matchup Scout</span>' +\n" +
            "          (myRole ? '<span class=\"bb-pop-badge\">' + esc(myRole) + '</span>' : '') +\n" +
            "          '<span class=\"bb-pop-muted\">' + rows.length + (rows.length === 1 ? ' foe' : ' foes') + '</span>' +\n" +
            "          ICONS.chevUp +\n" +
            "        '</button>';\n" +
            "      el.querySelector('#bb-cs-expand').onclick = () => { csWhisperCollapsed = false; renderChampSelectWhisper(); };\n" +
            "      return;\n" +
            "    }\n" +
            "    const tagCls = (t) => t === 'Nemesis' ? 'bad' : (t === 'Free LP' ? 'good' : (t === 'New' ? 'sky' : 'muted'));\n" +
            "    const cardsHtml = rows.length === 0\n" +
            "      ? '<div class=\"bb-inset-deep bb-pop-muted\">Waiting for enemy picks\u2026</div>'\n" +
            "      : '<div class=\"bb-cs-grid\">' + rows.map(r => {\n" +
            "          const recTxt = r.games > 0 ? (r.wins + 'W-' + r.losses + 'L \u00B7 ' + Math.round(Number(r.wr || 0)) + '%') : '0g \u00B7 First time';\n" +
            "          const topC = Array.isArray(r.counters) && r.counters.length > 0 ? r.counters[0] : null;\n" +
            "          const tryHtml = topC\n" +
            "            ? 'Try <strong>' + esc(topC.champ) + '</strong> \u00B7 <span class=\"' + (Number(topC.wr) >= 55 ? 'bb-good' : '') + '\">' + Math.round(Number(topC.wr || 0)) + '%</span>'\n" +
            "            : (csScope === 'direct' ? 'No 2g+ direct counter' : 'No role pool data yet');\n" +
            "          return '<div class=\"bb-cs-card\">' +\n" +
            "            '<div class=\"bb-cs-card-top\">' +\n" +
            "              '<span class=\"bb-cs-champ\" title=\"' + esc(r.name || r.champ) + (r.locked ? ' (Locked)' : ' (Hover)') + '\"><span class=\"bb-cs-dot' + (r.locked ? '' : ' hover') + '\"></span>' + esc(r.name || r.champ) + '</span>' +\n" +
            "              '<span class=\"bb-pill ' + tagCls(r.tag) + '\">' + esc(r.tag || 'New') + '</span>' +\n" +
            "            '</div>' +\n" +
            "            '<div class=\"bb-cs-rec\"><span>' + recTxt + '</span><span class=\"bb-pop-muted\">' + (r.locked ? 'Locked' : 'Hover') + '</span></div>' +\n" +
            "            '<div class=\"bb-cs-try\">' + tryHtml + '</div>' +\n" +
            "          '</div>';\n" +
            "        }).join('') + '</div>';\n" +
            "    el.innerHTML =\n" +
            "      '<div class=\"bb-cs-panel\">' +\n" +
            "        '<div class=\"bb-cs-head\">' +\n" +
            "          '<span class=\"bb-cs-head-l\"><strong>Matchup Scout</strong>' + (myRole ? '<span class=\"bb-pop-badge\">' + esc(myRole) + '</span>' : '') + '</span>' +\n" +
            "          '<span class=\"bb-cs-head-r\">' +\n" +
            "            '<div class=\"bb-seg\" role=\"group\" aria-label=\"Counter pool scope\">' +\n" +
            "              '<button type=\"button\" class=\"' + (csScope === 'direct' ? 'active' : '') + '\" data-cs-scope=\"direct\">Direct</button>' +\n" +
            "              '<button type=\"button\" class=\"' + (csScope === 'role' ? 'active' : '') + '\" data-cs-scope=\"role\">Role Pool</button>' +\n" +
            "            '</div>' +\n" +
            "            '<button type=\"button\" class=\"bb-icon-btn\" id=\"bb-cs-collapse\" aria-label=\"Collapse Matchup Scout\" title=\"Collapse\">' + ICONS.chevDown + '</button>' +\n" +
            "          '</span>' +\n" +
            "        '</div>' +\n" +
            "        cardsHtml +\n" +
            "      '</div>';\n" +
            "    el.querySelectorAll('[data-cs-scope]').forEach(b => {\n" +
            "      b.onclick = () => { csScope = b.dataset.csScope; renderChampSelectWhisper(); };\n" +
            "    });\n" +
            "    el.querySelector('#bb-cs-collapse').onclick = () => { csWhisperCollapsed = true; renderChampSelectWhisper(); };\n" +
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
            "    if (dp && dp.classList.contains('open') && !hoverSheetOpen) renderDashboard();\n" +
            "    const tp = document.getElementById('bb-theme-pop');\n" +
            "    if (tp && tp.classList.contains('open') && !accentDraft) renderThemePop();\n" +
            "  };\n" +
            "  document.addEventListener('click', (e) => {\n" +
            "    const dlg = document.getElementById('bb-adonly-modal');\n" +
            "    if (dlg && dlg.classList.contains('open') && dlg.contains(e.target)) return;\n" +
            "    if (hoverSheetOpen) {\n" +
            "      const shCard = document.querySelector('#bb-hover-sheet .bb-pop-sheet');\n" +
            "      if (!shCard || !shCard.contains(e.target)) { e.stopPropagation(); closeHoverSheet(true); }\n" +
            "      return;\n" +
            "    }\n" +
            "    const dp = document.getElementById('bb-dashboard-pop');\n" +
            "    const tp = document.getElementById('bb-theme-pop');\n" +
            "    const em = document.getElementById('bb-ext-menu');\n" +
            "    const igp = document.getElementById('bb-ig-enc-pop');\n" +
            "    if (dp && dp.classList.contains('open') && !dp.contains(e.target) && !e.target.closest('#bb-ver-pill')) { hoverSheetOpen = false; dp.classList.remove('open'); }\n" +
            "    if (tp && tp.classList.contains('open') && !tp.contains(e.target) && !e.target.closest('#bb-theme-trigger')) { tp.classList.remove('open'); clearAccentDraft(); }\n" +
            "    if (em && em.classList.contains('open') && !em.contains(e.target) && !e.target.closest('.bb-ext-caret')) em.classList.remove('open');\n" +
            "    if (igp && igp.classList.contains('open') && !igp.contains(e.target) && !e.target.closest('.bb-ig-enc')) igp.classList.remove('open');\n" +
            "    const hw = document.getElementById('bb-health-wrap');\n" +
            "    if (healthOpen && hw && !hw.contains(e.target)) { healthOpen = false; updateLobbyHealth(); }\n" +
            "  }, true);\n" +
            "  document.addEventListener('keydown', (e) => {\n" +
            "    if (e.key !== 'Escape') return;\n" +
            "    const dlg = document.getElementById('bb-adonly-modal');\n" +
            "    if (dlg && dlg.classList.contains('open')) { e.stopPropagation(); closeAdOnlyConfirm(true); return; }\n" +
            "    if (hoverSheetOpen) { e.stopPropagation(); closeHoverSheet(true); return; }\n" +
            "    let closedAny = false;\n" +
            "    const dp = document.getElementById('bb-dashboard-pop'); if (dp && dp.classList.contains('open')) { dp.classList.remove('open'); closedAny = true; }\n" +
            "    const tp = document.getElementById('bb-theme-pop'); if (tp && tp.classList.contains('open')) { tp.classList.remove('open'); clearAccentDraft(); closedAny = true; }\n" +
            "    const em = document.getElementById('bb-ext-menu'); if (em && em.classList.contains('open')) { em.classList.remove('open'); closedAny = true; }\n" +
            "    const igp = document.getElementById('bb-ig-enc-pop'); if (igp && igp.classList.contains('open')) { igp.classList.remove('open'); closedAny = true; }\n" +
            "    if (healthOpen) { healthOpen = false; updateLobbyHealth(); closedAny = true; }\n" +
            "    if (!closedAny && pgOpen) {\n" +
            "      pgOpen = false; pgPinned = false; pgDismissedInit = true; stopPgTimer();\n" +
            "      const t = document.getElementById('bb-postgame-toast'); if (t) t.classList.remove('visible');\n" +
            "    }\n" +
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
            "  let restoreScheduled = false;\n" +
            "  const scheduleRestore = () => { if (restoreScheduled) return; restoreScheduled = true; requestAnimationFrame(() => { restoreScheduled = false; restore(); }); };\n" +
            "  new MutationObserver(scheduleRestore).observe(document, { childList: true, subtree: true });\n" +
            "  restore();\n" +
            "})()";
    }
}
