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
            /* Hide fluff buttons: Change Language, Report Bugs, What's New, Articles, New Dawn */
            ".app-actions > .tooltip-trigger:has(> button.app-btn.square:not(.changelog-button)),\n" +
            ".app-actions > .tooltip-trigger:has(> button.changelog-button) > button.changelog-button,\n" +
            ".link-container:has(> a[href*=\"/articles\"]),\n" +
            ".link-container:has(> a[href*=\"/new-dawn\"]) { display: none !important; }\n" +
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
            "#bb-theme-pop { width: 288px; }\n" +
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
            ".bb-switch::after {\n" +
            "  content: \"\"; position: absolute; top: 2px; left: 2px; width: 13px; height: 13px; border-radius: 50%;\n" +
            "  background: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); transition: transform 140ms ease, background 140ms ease;\n" +
            "}\n" +
            ".bb-switch.on {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.2);\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-switch.on::after { transform: translateX(15px); background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-pop-foot {\n" +
            "  margin-top: 8px; padding-top: 8px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  display: flex; align-items: center; justify-content: space-between; font-size: 11px;\n" +
            "}\n" +
            ".bb-link-btn {\n" +
            "  background: none; border: 0; padding: 0; cursor: pointer;\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); font: 600 11px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-link-btn:hover { text-decoration: underline; }\n" +
            /* Theme Picker List with Tri-Dot Swatch */
            ".bb-theme-list { display: flex; flex-direction: column; gap: 6px; }\n" +
            ".bb-theme-row {\n" +
            "  display: flex; align-items: center; gap: 10px; width: 100%; padding: 7px 9px; border-radius: 9px;\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); cursor: pointer; text-align: left;\n" +
            "}\n" +
            ".bb-theme-row:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.8); }\n" +
            ".bb-theme-row.selected {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  box-shadow: inset 0 0 0 1px hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-tri-swatch { display: flex; align-items: center; padding-left: 5px; flex-shrink: 0; }\n" +
            ".bb-tri-swatch span {\n" +
            "  width: 16px; height: 16px; border-radius: 50%; margin-left: -5px;\n" +
            "  border: 2px solid rgba(255, 255, 255, 0.22);\n" +
            "}\n" +
            ".bb-theme-meta { flex: 1; min-width: 0; }\n" +
            ".bb-theme-name { font-size: 12px; font-weight: 700; display: flex; align-items: center; gap: 5px; }\n" +
            ".bb-theme-sub { font-size: 10px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-theme-check { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); font-weight: 700; font-size: 13px; }\n";
    }

    internal static string BuildStateJson(string version, int filterVersion, int blockedCount,
        BlitzBlockSettings settings, string filterCss, string customCss)
    {
        var map = new Dictionary<string, object>();
        map["version"] = (!String.IsNullOrEmpty(version) && Regex.IsMatch(version, @"^\d+\.\d+\.\d+$")) ? version : "1.4.0";
        map["filterVersion"] = filterVersion;
        map["blockedCount"] = blockedCount;
        map["theme"] = BlitzBlockSettings.NormalizeTheme(settings == null ? null : settings.Theme);
        map["paused"] = settings != null && settings.Paused;
        map["muted"] = settings != null && settings.Muted;
        map["filterCss"] = filterCss ?? "";
        map["themeCss"] = ThemeCss(settings == null ? null : settings.Theme);
        map["customCss"] = customCss ?? "";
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
            "    { id: 'blitz', name: 'Default Blitz', sub: 'Original Blitz dark', bg: '#0f1117', surface: '#1b1f2b', accent: '#f5003d' },\n" +
            "    { id: 'blitzblock', name: 'BlitzBlock', tag: 'Default', sub: 'Deep royal purple', bg: '#120e1e', surface: '#1f1833', accent: '#c296ff' },\n" +
            "    { id: 'dracula', name: 'Dracula', sub: 'Classic violet & pink', bg: '#21222c', surface: '#282a36', accent: '#ff79c6' },\n" +
            "    { id: 'emerald', name: 'Cyber Emerald', sub: 'Deep teal & mint', bg: '#091412', surface: '#122622', accent: '#34d399' },\n" +
            "    { id: 'oled', name: 'OLED Pitch Black', sub: 'True #000 contrast', bg: '#000000', surface: '#0e0e14', accent: '#38bdf8' }\n" +
            "  ];\n" +
            "  let state = INITIAL;\n" +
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
            "    setStyle('blitzblock-theme-style', state.themeCss || '');\n" +
            "    setStyle('blitzblock-custom-style', state.customCss || '');\n" +
            "    if (document.title !== 'BlitzBlock') document.title = 'BlitzBlock';\n" +
            "  };\n" +
            "  const applyMute = () => {\n" +
            "    document.querySelectorAll('video, audio').forEach(m => { if (m.muted !== state.muted) m.muted = state.muted; });\n" +
            "  };\n" +
            "  const OrigAudio = window.Audio;\n" +
            "  if (OrigAudio && !OrigAudio.__bbWrapped) {\n" +
            "    const Wrapped = function(...a) { const inst = new OrigAudio(...a); if (state.muted) inst.muted = true; return inst; };\n" +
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
            "  const renderDashboard = () => {\n" +
            "    let pop = document.getElementById('bb-dashboard-pop');\n" +
            "    if (!pop && document.body) {\n" +
            "      pop = document.createElement('div'); pop.id = 'bb-dashboard-pop'; pop.className = 'bb-popover';\n" +
            "      document.body.append(pop);\n" +
            "    }\n" +
            "    if (!pop) return;\n" +
            "    const blitzVer = readBlitzVersion();\n" +
            "    const metaVer = (blitzVer ? 'Blitz ' + blitzVer + ' \u00B7 ' : '') + 'filters v' + state.filterVersion;\n" +
            "    pop.innerHTML =\n" +
            "      '<div class=\"bb-pop-head\">' +\n" +
            "        '<span class=\"bb-pop-title\">\u26A1 BlitzBlock <span class=\"bb-pop-badge\">v' + state.version + '</span></span>' +\n" +
            "        '<span class=\"bb-pop-muted\">' + metaVer + '</span>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-stat-grid\">' +\n" +
            "        '<div class=\"bb-stat-box\"><div class=\"bb-stat-num\">' + state.blockedCount + '</div><div class=\"bb-stat-lbl\">Requests blocked</div></div>' +\n" +
            "        '<div class=\"bb-stat-box\"><div class=\"bb-stat-num\">' + countHiddenPromos() + '</div><div class=\"bb-stat-lbl\">Promos hidden</div></div>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-toggle-row\">' +\n" +
            "        '<div><div>Ad &amp; promo filter</div><small>' + (state.paused ? 'Paused for this session' : 'Network + CSS rules') + '</small></div>' +\n" +
            "        '<button type=\"button\" class=\"bb-switch ' + (!state.paused ? 'on' : '') + '\" id=\"bb-sw-filter\" aria-label=\"Toggle filter\"></button>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-toggle-row\">' +\n" +
            "        '<div><div>Mute Blitz audio</div><small>Silences stray video ads</small></div>' +\n" +
            "        '<button type=\"button\" class=\"bb-switch ' + (state.muted ? 'on' : '') + '\" id=\"bb-sw-mute\" aria-label=\"Toggle mute\"></button>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-pop-foot\">' +\n" +
            "        '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-open-css\">custom.css \u00B7 auto-reload</button>' +\n" +
            "        '<button type=\"button\" class=\"bb-link-btn\" id=\"bb-reload-css\">Reload CSS</button>' +\n" +
            "      '</div>';\n" +
            "    pop.querySelector('#bb-sw-filter').onclick = () => { state.paused = !state.paused; applyStyles(); renderAll(); sendAction('setPaused', state.paused); };\n" +
            "    pop.querySelector('#bb-sw-mute').onclick = () => { state.muted = !state.muted; applyMute(); renderAll(); sendAction('setMuted', state.muted); };\n" +
            "    pop.querySelector('#bb-reload-css').onclick = () => sendAction('reloadCustomCss', '');\n" +
            "    pop.querySelector('#bb-open-css').onclick = () => sendAction('openCustomCss', '');\n" +
            "  };\n" +
            "  const renderThemePop = () => {\n" +
            "    let pop = document.getElementById('bb-theme-pop');\n" +
            "    if (!pop && document.body) {\n" +
            "      pop = document.createElement('div'); pop.id = 'bb-theme-pop'; pop.className = 'bb-popover';\n" +
            "      document.body.append(pop);\n" +
            "    }\n" +
            "    if (!pop) return;\n" +
            "    const rows = THEMES.map(t => {\n" +
            "      const sel = t.id === state.theme;\n" +
            "      return '<button type=\"button\" class=\"bb-theme-row ' + (sel ? 'selected' : '') + '\" data-bb-theme=\"' + t.id + '\">' +\n" +
            "        '<span class=\"bb-tri-swatch\">' +\n" +
            "          '<span style=\"background:' + t.bg + '\"></span>' +\n" +
            "          '<span style=\"background:' + t.surface + '\"></span>' +\n" +
            "          '<span style=\"background:' + t.accent + '\"></span>' +\n" +
            "        '</span>' +\n" +
            "        '<span class=\"bb-theme-meta\">' +\n" +
            "          '<span class=\"bb-theme-name\">' + t.name + (t.tag ? '<span class=\"bb-pop-badge\">' + t.tag + '</span>' : '') + '</span>' +\n" +
            "          '<span class=\"bb-theme-sub\">' + t.sub + '</span>' +\n" +
            "        '</span>' +\n" +
            "        (sel ? '<span class=\"bb-theme-check\">\u2713</span>' : '') +\n" +
            "      '</button>';\n" +
            "    }).join('');\n" +
            "    pop.innerHTML =\n" +
            "      '<div class=\"bb-pop-head\">' +\n" +
            "        '<span class=\"bb-pop-title\">Themes <span class=\"bb-pop-badge\">Saved</span></span>' +\n" +
            "        '<span class=\"bb-pop-muted\">5 built-in</span>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-theme-list\">' + rows + '</div>' +\n" +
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
            "        pill.innerHTML = '<span class=\"bb-ver-dot\"></span><span class=\"bb-ver-txt\"></span>';\n" +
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
            "      if (vdot) vdot.classList.toggle('paused', !!state.paused);\n" +
            "      const wantTxt = 'BB v' + state.version;\n" +
            "      if (vtxt && vtxt.textContent !== wantTxt) vtxt.textContent = wantTxt;\n" +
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
            "  const renderAll = () => {\n" +
            "    ensureControls();\n" +
            "    const dp = document.getElementById('bb-dashboard-pop');\n" +
            "    if (dp && dp.classList.contains('open')) renderDashboard();\n" +
            "    const tp = document.getElementById('bb-theme-pop');\n" +
            "    if (tp && tp.classList.contains('open')) renderThemePop();\n" +
            "  };\n" +
            "  document.addEventListener('click', (e) => {\n" +
            "    const dp = document.getElementById('bb-dashboard-pop');\n" +
            "    const tp = document.getElementById('bb-theme-pop');\n" +
            "    if (dp && dp.classList.contains('open') && !dp.contains(e.target) && !e.target.closest('#bb-ver-pill')) dp.classList.remove('open');\n" +
            "    if (tp && tp.classList.contains('open') && !tp.contains(e.target) && !e.target.closest('#bb-theme-trigger')) tp.classList.remove('open');\n" +
            "  }, true);\n" +
            "  document.addEventListener('keydown', (e) => {\n" +
            "    if (e.key !== 'Escape') return;\n" +
            "    const dp = document.getElementById('bb-dashboard-pop'); if (dp) dp.classList.remove('open');\n" +
            "    const tp = document.getElementById('bb-theme-pop'); if (tp) tp.classList.remove('open');\n" +
            "  }, true);\n" +
            "  window.__blitzBlockSync = (next) => {\n" +
            "    state = Object.assign({}, state, next);\n" +
            "    applyStyles();\n" +
            "    applyMute();\n" +
            "    renderAll();\n" +
            "  };\n" +
            "  const restore = () => { applyStyles(); applyMute(); ensureControls(); };\n" +
            "  new MutationObserver(restore).observe(document, { childList: true, subtree: true });\n" +
            "  restore();\n" +
            "})()";
    }
}
