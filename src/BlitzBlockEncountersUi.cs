internal static class BlitzBlockEncountersUi
{
    internal static string Css()
    {
        return
            /* Profile Encounters tab (injected after LP History): 1C Split Master-Detail + 2C Hero Banner + 3C Role Bar + 4B 2-Col All-in-One + 5A 2+ & Scan Bar */
            ".bb-enc-hidden { display: none !important; }\n" +
            "#bb-enc-panel {\n" +
            "  margin-top: 14px; color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 12.5px/1.45 \"Segoe UI\", Inter, system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "}\n" +
            "#bb-enc-panel * { box-sizing: border-box; }\n" +
            "#bb-enc-tab-btn:focus-visible, #bb-ins-tab-btn:focus-visible {\n" +
            "  outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: -2px; border-radius: 6px;\n" +
            "}\n" +
            ".bb-tab-inner {\n" +
            "  display: inline-flex; align-items: center; gap: 5px;\n" +
            "  line-height: 1; white-space: nowrap; vertical-align: middle;\n" +
            "}\n" +
            ".bb-tab-lbl { line-height: 1.2; }\n" +
            ".bb-tab-split {\n" +
            "  display: inline-flex; align-items: center; overflow: hidden;\n" +
            "  height: 17px; border-radius: 5px; flex-shrink: 0;\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.35);\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  transition: border-color 120ms ease;\n" +
            "}\n" +
            ".page-tab.current .bb-tab-split { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.65); }\n" +
            ".bb-tab-mark {\n" +
            "  display: inline-flex; align-items: center; justify-content: center; gap: 2px;\n" +
            "  height: 100%; padding: 0 4.5px 0 3px; flex-shrink: 0; user-select: none;\n" +
            "  font: 800 8.5px/1 \"Segoe UI\", system-ui, sans-serif;\n" +
            "  letter-spacing: 0.05em; text-transform: uppercase;\n" +
            "  background: linear-gradient(135deg, hsla(var(--primary-hsl, 266deg 100% 79%) / 0.24), hsla(var(--primary-hsl, 266deg 100% 79%) / 0.08));\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-tab-mark svg { width: 8px; height: 8px; display: block; flex-shrink: 0; }\n" +
            ".bb-tab-count {\n" +
            "  display: inline-flex; align-items: center; justify-content: center;\n" +
            "  height: 100%; min-width: 19px; padding: 0 5.5px; flex-shrink: 0;\n" +
            "  border-left: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1);\n" +
            "  font: 700 10px/1 \"Segoe UI\", system-ui, sans-serif;\n" +
            "  font-variant-numeric: tabular-nums;\n" +
            "  transition: background 120ms ease, border-color 120ms ease, color 120ms ease;\n" +
            "}\n" +
            ".page-tab:hover .bb-tab-count { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".page-tab.current .bb-tab-count {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  border-left-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.45);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            /* 5A: Live Scan Progress Bar */
            ".bb-enc-scan {\n" +
            "  display: flex; align-items: center; gap: 10px; padding: 8px 12px; margin-bottom: 12px;\n" +
            "  border-radius: 9px; background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); font-size: 11.5px;\n" +
            "}\n" +
            ".bb-enc-track { flex: 1; height: 5px; border-radius: 999px; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); overflow: hidden; }\n" +
            ".bb-enc-fill { height: 100%; border-radius: 999px; background: linear-gradient(90deg, hsla(var(--primary-hsl, 266deg 100% 79%) / 1), #38bdf8); transition: width 160ms ease; }\n" +
            /* 2C: Top Duo Hero Banner + 2 Stat Tiles */
            ".bb-enc-hero {\n" +
            "  display: grid; grid-template-columns: 1.6fr 1fr 1fr; gap: 10px; margin-bottom: 12px;\n" +
            "}\n" +
            "@media (max-width: 900px) { .bb-enc-hero { grid-template-columns: 1fr; } }\n" +
            ".bb-enc-hero-duo {\n" +
            "  background: linear-gradient(135deg, hsla(var(--primary-hsl, 266deg 100% 79%) / 0.15), hsla(var(--shade7-hsl, 256deg 36% 12%) / 1));\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.3);\n" +
            "  border-radius: 11px; padding: 12px 14px; display: flex; align-items: center; gap: 12px; min-width: 0;\n" +
            "}\n" +
            ".bb-enc-hero-ava { width: 42px; height: 42px; border-radius: 50%; object-fit: cover; border: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); flex-shrink: 0; background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 1); }\n" +
            ".bb-enc-kpi {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 11px; padding: 11px 13px; min-width: 0;\n" +
            "}\n" +
            ".bb-enc-kpi-lbl { font-size: 10px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-enc-kpi-val { font-size: 17px; font-weight: 800; margin-top: 3px; display: flex; align-items: baseline; gap: 6px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }\n" +
            ".bb-enc-kpi-sub { font-size: 11px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); margin-top: 2px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }\n" +
            /* Toolbar */
            ".bb-enc-bar { display: flex; align-items: center; justify-content: space-between; gap: 8px; flex-wrap: wrap; margin-bottom: 10px; }\n" +
            ".bb-enc-grp { display: flex; align-items: center; gap: 5px; flex-wrap: wrap; }\n" +
            ".bb-enc-sep { width: 1px; height: 16px; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); margin: 0 2px; }\n" +
            ".bb-enc-chip {\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1);\n" +
            "  border-radius: 999px; padding: 4px 10px; font: 600 11px/1.2 \"Segoe UI\", sans-serif; cursor: pointer;\n" +
            "}\n" +
            ".bb-enc-chip:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.85); color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-enc-chip.active {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-enc-input, .bb-enc-select {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border-radius: 8px; padding: 5px 9px; font: 600 11.5px \"Segoe UI\", sans-serif;\n" +
            "}\n" +
            ".bb-enc-input { width: 175px; font-weight: 400; }\n" +
            ".bb-enc-input:focus, .bb-enc-select:focus { outline: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            /* 1C: Split Master-Detail */
            ".bb-enc-split {\n" +
            "  display: grid; grid-template-columns: 300px minmax(0, 1fr); gap: 12px; align-items: start;\n" +
            "}\n" +
            "@media (max-width: 900px) { .bb-enc-split { grid-template-columns: 1fr; } }\n" +
            ".bb-enc-list {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 12px; overflow: hidden; max-height: 680px; overflow-y: auto;\n" +
            "}\n" +
            ".bb-enc-list::-webkit-scrollbar { width: 6px; }\n" +
            ".bb-enc-list::-webkit-scrollbar-track { background: transparent; }\n" +
            ".bb-enc-list::-webkit-scrollbar-thumb { background: hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9); border-radius: 999px; }\n" +
            ".bb-enc-litem {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px;\n" +
            "  padding: 9px 11px; border-bottom: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  cursor: pointer; transition: background 110ms ease;\n" +
            "}\n" +
            ".bb-enc-litem:last-child { border-bottom: 0; }\n" +
            ".bb-enc-litem:hover { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.07); }\n" +
            ".bb-enc-litem.active {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14);\n" +
            "  border-left: 3px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  padding-left: 8px;\n" +
            "}\n" +
            ".bb-enc-detail-card {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 12px; padding: 14px; position: sticky; top: 12px; min-width: 0;\n" +
            "}\n" +
            ".bb-enc-dhead {\n" +
            "  display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; flex-wrap: wrap;\n" +
            "  padding-bottom: 12px; margin-bottom: 12px;\n" +
            "  border-bottom: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-enc-player { display: flex; align-items: center; gap: 9px; min-width: 0; }\n" +
            ".bb-enc-ava { width: 32px; height: 32px; border-radius: 50%; object-fit: cover; flex-shrink: 0; background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 1); border: 1px solid hsla(var(--shade4-hsl, 258deg 22% 32%) / 1); }\n" +
            ".bb-enc-ava.lg { width: 42px; height: 42px; border-width: 2px; border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.7); }\n" +
            ".bb-enc-plink { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); font-weight: 700; text-decoration: none; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; display: block; }\n" +
            ".bb-enc-plink:hover { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); text-decoration: underline; }\n" +
            ".bb-enc-muted { font-size: 10.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-enc-good { color: #4ade80; } .bb-enc-bad { color: #fb7185; } .bb-enc-mid { color: #38bdf8; }\n" +
            ".bb-enc-rel-row { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 8px; margin-bottom: 12px; }\n" +
            "@media (max-width: 600px) { .bb-enc-rel-row { grid-template-columns: 1fr; } }\n" +
            ".bb-enc-rel-box {\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 9px; padding: 8px 10px;\n" +
            "}\n" +
            ".bb-enc-rel-line { display: flex; align-items: center; justify-content: space-between; gap: 6px; font-size: 11.5px; }\n" +
            ".bb-enc-tag { font-size: 9px; font-weight: 800; padding: 1px 5px; border-radius: 4px; text-transform: uppercase; letter-spacing: 0.03em; }\n" +
            ".bb-enc-tag.with { background: rgba(56, 189, 248, 0.16); color: #38bdf8; }\n" +
            ".bb-enc-tag.vs { background: rgba(251, 113, 133, 0.16); color: #fb7185; }\n" +
            ".bb-enc-wrbar { height: 5px; width: 100%; border-radius: 999px; background: rgba(251, 113, 133, 0.24); overflow: hidden; margin-top: 5px; }\n" +
            ".bb-enc-wrbar > i { display: block; height: 100%; border-radius: 999px; background: #4ade80; }\n" +
            ".bb-enc-wrbar.bad > i { background: #fb7185; } .bb-enc-wrbar.mid > i { background: #38bdf8; }\n" +
            /* 3C: Proportional Role Bar + Queue Pills */
            ".bb-enc-rolebar { display: flex; height: 7px; width: 150px; max-width: 100%; border-radius: 999px; overflow: hidden; background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 1); gap: 1px; margin-bottom: 4px; }\n" +
            ".bb-enc-pills { display: flex; align-items: center; gap: 4px; flex-wrap: wrap; }\n" +
            ".bb-enc-qpill {\n" +
            "  padding: 1px 6px; border-radius: 4px; font-size: 9.5px; font-weight: 600;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "}\n" +
            /* 4B: 2-Column All-in-One Detail */
            ".bb-enc-2col { display: grid; grid-template-columns: 1fr 1.15fr; gap: 12px; }\n" +
            "@media (max-width: 760px) { .bb-enc-2col { grid-template-columns: 1fr; } }\n" +
            ".bb-enc-sec-lbl { font-size: 10px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); margin: 0 0 6px; }\n" +
            ".bb-enc-sublist { display: flex; flex-direction: column; gap: 6px; }\n" +
            ".bb-enc-subrow {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; flex-wrap: wrap;\n" +
            "  padding: 6px 9px; border-radius: 8px; font-size: 11.5px;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "}\n" +
            ".bb-enc-subrow.win { border-left: 3px solid #4ade80; } .bb-enc-subrow.loss { border-left: 3px solid #fb7185; }\n" +
            ".bb-enc-cico { width: 19px; height: 19px; border-radius: 50%; object-fit: cover; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); flex-shrink: 0; }\n" +
            ".bb-enc-foot {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; flex-wrap: wrap;\n" +
            "  margin-top: 10px; padding: 8px 12px; border-radius: 9px;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); font-size: 11px;\n" +
            "}\n" +
            /* In-Game / Match Player Card Encounter Strip + Stylized Detail Popover */
            ".bb-ig-enc {\n" +
            "  display: flex !important; align-items: center !important; justify-content: space-between !important;\n" +
            "  gap: 5px 8px !important; flex-wrap: wrap !important; width: 100% !important; max-width: 100% !important;\n" +
            "  margin-top: 5px !important; padding: 4px 7px !important; border-radius: 7px !important;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 0.92) !important;\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1) !important;\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1) !important;\n" +
            "  font: 600 10.5px/1.3 \"Segoe UI\", Inter, system-ui, sans-serif !important; font-variant-numeric: tabular-nums !important;\n" +
            "  cursor: pointer !important; text-align: left !important; box-sizing: border-box !important;\n" +
            "  transition: border-color 120ms ease, background 120ms ease;\n" +
            "}\n" +
            ".bb-ig-enc:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.9) !important; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.09) !important; }\n" +
            ".bb-ig-enc-l, .bb-ig-enc-r { display: inline-flex; align-items: center; gap: 4px; flex-wrap: wrap; min-width: 0; }\n" +
            ".bb-ig-enc-r { color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); font-size: 10px; font-weight: 600; margin-left: auto; }\n" +
            ".bb-enc-res { font-size: 9px; font-weight: 800; padding: 1px 4px; border-radius: 4px; line-height: 1.2; }\n" +
            ".bb-enc-res.w { background: rgba(74, 222, 128, 0.16); color: #4ade80; }\n" +
            ".bb-enc-res.l { background: rgba(251, 113, 133, 0.16); color: #fb7185; }\n" +
            "#bb-ig-enc-pop {\n" +
            "  width: 370px; max-width: calc(100vw - 20px); max-height: calc(100vh - 28px); overflow-y: auto;\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.45);\n" +
            "  font-variant-numeric: tabular-nums;\n" +
            "}\n" +
            "#bb-ig-enc-pop::-webkit-scrollbar { width: 5px; }\n" +
            "#bb-ig-enc-pop::-webkit-scrollbar-thumb { background: hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9); border-radius: 999px; }\n" +
            ".bb-ig-last {\n" +
            "  background: linear-gradient(135deg, hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14), hsla(var(--shade8-hsl, 256deg 38% 9%) / 1));\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.3);\n" +
            "  border-radius: 9px; padding: 8px 10px; margin-bottom: 10px;\n" +
            "}\n" +
            "@media (max-width: 640px) {\n" +
            "  .bb-ig-enc { padding: 4px 6px !important; font-size: 10px !important; }\n" +
            "  .bb-ig-enc-r { margin-left: 0; }\n" +
            "}\n" +
            "@media (prefers-reduced-motion: reduce) { .bb-enc-fill, .bb-enc-litem, .bb-ig-enc, .bb-tab-split, .bb-tab-count { transition: none !important; } }\n";
    }

    internal static string Script()
    {
        return
            "  // --- Profile Encounters Tab (1C Split Master-Detail · 2C Hero Banner · 3C Role Bar · 4B 2-Col All-in-One · 5A 2+ & Scan Bar) ---\n" +
            "  const ENC_CDN_CHAMP = (c) => 'https://blitz-cdn.blitz.gg/blitz/lol/champion/' + encodeURIComponent(c === 'FiddleSticks' ? 'Fiddlesticks' : (c || 'Unknown')) + '.webp';\n" +
            "  const ENC_CDN_ICON = (id) => 'https://blitz-cdn.blitz.gg/blitz/lol/profileicon/' + (id || 29) + '.webp';\n" +
            "  const ENC_ROLE_COL = { TOP: '#fb7185', JGL: '#4ade80', MID: '#38bdf8', ADC: '#fbbf24', SUP: '#c084fc', ARAM: '#94a3b8', ARENA: '#f97316', FILL: '#64748b' };\n" +
            "  const encQueueName = (qId, mode) => {\n" +
            "    const m = { 420: 'Ranked Solo', 440: 'Ranked Flex', 450: 'ARAM', 400: 'Normal Draft', 430: 'Quickplay', 490: 'Quickplay', 1700: 'Arena', 1900: 'URF', 900: 'ARURF', 700: 'Clash', 720: 'ARAM Clash', 480: 'Swiftplay' };\n" +
            "    if (m[qId]) return m[qId];\n" +
            "    if (mode === 'ARAM') return 'ARAM';\n" +
            "    if (mode === 'CHERRY') return 'Arena';\n" +
            "    return 'Other';\n" +
            "  };\n" +
            "  const encNormRole = (pos, qName) => {\n" +
            "    const p = String(pos || '').toUpperCase();\n" +
            "    if (p === 'TOP') return 'TOP';\n" +
            "    if (p === 'JUNGLE') return 'JGL';\n" +
            "    if (p === 'MIDDLE' || p === 'MID') return 'MID';\n" +
            "    if (p === 'BOTTOM' || p === 'BOT') return 'ADC';\n" +
            "    if (p === 'UTILITY' || p === 'SUPPORT') return 'SUP';\n" +
            "    return qName === 'ARAM' ? 'ARAM' : (qName === 'Arena' ? 'ARENA' : 'FILL');\n" +
            "  };\n" +
            "  const encTimeAgo = (ts) => {\n" +
            "    if (!ts) return '';\n" +
            "    const s = Math.max(0, Math.floor((Date.now() - ts) / 1000));\n" +
            "    if (s < 3600) return Math.max(1, Math.floor(s / 60)) + 'm ago';\n" +
            "    if (s < 86400) return Math.floor(s / 3600) + 'h ago';\n" +
            "    if (s < 86400 * 14) return Math.floor(s / 86400) + 'd ago';\n" +
            "    return Math.floor(s / (86400 * 7)) + 'w ago';\n" +
            "  };\n" +
            "  const encRawMatchCache = Object.create(null);\n" +
            "  const encCacheRaw = (id, raw) => {\n" +
            "    if (!encRawMatchCache[id]) { const ks = Object.keys(encRawMatchCache); if (ks.length >= 100) delete encRawMatchCache[ks[0]]; }\n" +
            "    encRawMatchCache[id] = raw;\n" +
            "  };\n" +
            "  const encStore = Object.create(null);\n" +
            "  const encUi = { active: false, profileKey: '', rel: 'all', queue: 'ALL', minGames: 2, search: '', sort: 'games', selectedId: '', lastPath: '' };\n" +
            "  if (typeof window.fetch === 'function' && !window.fetch.__bbEncWrapped) {\n" +
            "    const origFetch = window.fetch.bind(window);\n" +
            "    const wrappedFetch = function(input, init) {\n" +
            "      const url = typeof input === 'string' ? input : (input && input.url ? input.url : '');\n" +
            "      const p = origFetch(input, init);\n" +
            "      const mm = url && url.match(/lol\\.v2\\.iesdev\\.com\\/lol\\/match\\/([^/?#]+)/i);\n" +
            "      if (mm) {\n" +
            "        p.then(res => { if (res && res.ok) res.clone().json().then(j => { if (j && j.info) encCacheRaw(mm[1], j); }).catch(() => {}); }).catch(() => {});\n" +
            "      }\n" +
            "      return p;\n" +
            "    };\n" +
            "    wrappedFetch.__bbEncWrapped = true;\n" +
            "    window.fetch = wrappedFetch;\n" +
            "  }\n" +
            "  const encExtractRecord = (matchId, raw, profName, profTag) => {\n" +
            "    const info = raw && raw.info;\n" +
            "    if (!info || !Array.isArray(info.participants) || !info.participants.length) return null;\n" +
            "    const wantN = String(profName || '').toLowerCase();\n" +
            "    const wantT = String(profTag || '').toLowerCase();\n" +
            "    let me = info.participants.find(p => String(p.riotIdGameName || '').toLowerCase() === wantN && String(p.riotIdTagline || '').toLowerCase() === wantT);\n" +
            "    if (!me) me = info.participants.find(p => String(p.riotIdGameName || p.summonerName || '').toLowerCase() === wantN);\n" +
            "    if (!me) return null;\n" +
            "    const qId = Number(info.queueId || 0);\n" +
            "    const qName = encQueueName(qId, info.gameMode);\n" +
            "    const dur = Number(info.gameDuration || 0);\n" +
            "    const remake = dur < 240 || Boolean(me.gameEndedInEarlySurrender);\n" +
            "    const teamKills = Object.create(null);\n" +
            "    for (const p of info.participants) teamKills[p.teamId] = (teamKills[p.teamId] || 0) + Number(p.kills || 0);\n" +
            "    const toP = (p, rel) => {\n" +
            "      const k = Number(p.kills || 0), d = Number(p.deaths || 0), a = Number(p.assists || 0);\n" +
            "      const tk = Math.max(1, teamKills[p.teamId] || 1);\n" +
            "      return {\n" +
            "        id: String(p.puuid || (p.riotIdGameName + '#' + p.riotIdTagline)).slice(0, 80),\n" +
            "        n: String(p.riotIdGameName || p.summonerName || 'Unknown'),\n" +
            "        tag: String(p.riotIdTagline || ''),\n" +
            "        ic: Number(p.profileIcon || 29),\n" +
            "        rel,\n" +
            "        c: String(p.championName || 'Unknown'),\n" +
            "        r: encNormRole(p.teamPosition || p.individualPosition, qName),\n" +
            "        w: Boolean(p.win),\n" +
            "        k, d, a,\n" +
            "        cs: Number(p.totalMinionsKilled || 0) + Number(p.neutralMinionsKilled || 0),\n" +
            "        dmg: Number(p.totalDamageDealtToChampions || 0),\n" +
            "        kp: Math.min(100, Math.round(((k + a) / tk) * 100))\n" +
            "      };\n" +
            "    };\n" +
            "    const isArena = qId === 1700 && Number(me.playerSubteamId || 0) > 0;\n" +
            "    const others = [];\n" +
            "    for (const p of info.participants) {\n" +
            "      if (p === me || (me.puuid && p.puuid === me.puuid)) continue;\n" +
            "      const same = isArena ? (p.playerSubteamId === me.playerSubteamId) : (p.teamId === me.teamId);\n" +
            "      others.push(toP(p, same ? 'with' : 'vs'));\n" +
            "    }\n" +
            "    return { id: matchId, t: Number(info.gameCreation || 0), d: dur, q: qId, m: String(info.gameMode || ''), rm: remake, me: toP(me, 'me'), p: others };\n" +
            "  };\n" +
            "  const encGetBucket = (key) => {\n" +
            "    if (!encStore[key]) encStore[key] = { matches: Object.create(null), loadedLocal: false, localReady: false, scanned: false, scanning: false, done: 0, total: 0, err: '' };\n" +
            "    return encStore[key];\n" +
            "  };\n" +
            "  const bbScanProfileMatches = async (prof, b, extractFn, saveAction, onUpdate, force, needsBackfillFn) => {\n" +
            "    const key = prof.encKey;\n" +
            "    if (b.scanning || (b.scanned && !force)) return;\n" +
            "    b.scanning = true; b.err = ''; b.done = 0; b.total = 0;\n" +
            "    onUpdate();\n" +
            "    try {\n" +
            "      const listUrl = 'https://lol.v2.iesdev.com/lol/match_list/' + encodeURIComponent(prof.rawReg) + '/' + encodeURIComponent(prof.name) + '/' + encodeURIComponent(prof.tag);\n" +
            "      const lr = await fetch(listUrl);\n" +
            "      if (!lr.ok) throw new Error('Match list HTTP ' + lr.status);\n" +
            "      const lj = await lr.json();\n" +
            "      const ids = Array.isArray(lj) ? lj : Object.keys(lj || {});\n" +
            "      const missing = ids.filter(id => !b.matches[id] || (typeof needsBackfillFn === 'function' && needsBackfillFn(b.matches[id])));\n" +
            "      b.total = missing.length;\n" +
            "      const newlyParsed = Object.create(null);\n" +
            "      let newCount = 0;\n" +
            "      const CONC = 6;\n" +
            "      let cursor = 0;\n" +
            "      const worker = async () => {\n" +
            "        while (cursor < missing.length) {\n" +
            "          const id = missing[cursor++];\n" +
            "          try {\n" +
            "            let raw = encRawMatchCache[id];\n" +
            "            if (!raw) {\n" +
            "              const mr = await fetch('https://lol.v2.iesdev.com/lol/match/' + encodeURIComponent(id));\n" +
            "              if (mr.ok) { raw = await mr.json(); encCacheRaw(id, raw); }\n" +
            "            }\n" +
            "            if (raw) {\n" +
            "              const rec = extractFn(id, raw, prof.name, prof.tag);\n" +
            "              if (rec) {\n" +
            "                const prev = b.matches[id];\n" +
            "                const merged = prev ? Object.assign({}, prev) : Object.create(null);\n" +
            "                for (const fk of Object.keys(rec)) { if (merged[fk] === undefined || merged[fk] === null) merged[fk] = rec[fk]; }\n" +
            "                b.matches[id] = merged; newlyParsed[id] = merged; newCount++;\n" +
            "              }\n" +
            "            }\n" +
            "          } catch {}\n" +
            "          b.done++;\n" +
            "          if (b.done % 6 === 0 || b.done === b.total) onUpdate();\n" +
            "        }\n" +
            "      };\n" +
            "      await Promise.all(Array.from({ length: Math.min(CONC, Math.max(1, missing.length)) }, worker));\n" +
            "      b.scanned = true;\n" +
            "      if (newCount > 0) sendAction(saveAction, JSON.stringify({ profileKey: key, matches: newlyParsed }));\n" +
            "    } catch (e) {\n" +
            "      b.err = (e && e.message) ? e.message : 'Scan failed';\n" +
            "    } finally {\n" +
            "      b.scanning = false;\n" +
            "      onUpdate();\n" +
            "    }\n" +
            "  };\n" +
            "  const bbToggleProfileTab = (active, btnId, panelId) => {\n" +
            "    const nav = document.querySelector('nav.page-tabs');\n" +
            "    const btn = document.getElementById(btnId);\n" +
            "    if (nav && nav.parentElement) {\n" +
            "      Array.from(nav.parentElement.children).forEach(ch => {\n" +
            "        if (ch === nav || ch.id === 'bb-enc-panel' || ch.id === 'bb-ins-panel' || ch.compareDocumentPosition(nav) & Node.DOCUMENT_POSITION_FOLLOWING) return;\n" +
            "        ch.classList.toggle('bb-enc-hidden', active);\n" +
            "      });\n" +
            "      nav.querySelectorAll('a.page-tab, button.page-tab').forEach(t => {\n" +
            "        if (t.id === 'bb-enc-tab-btn' || t.id === 'bb-ins-tab-btn') return;\n" +
            "        if (active) { if (t.classList.contains('current')) { t.dataset.bbWasCur = '1'; t.classList.remove('current'); } }\n" +
            "        else if (t.dataset.bbWasCur === '1') { t.classList.add('current'); delete t.dataset.bbWasCur; }\n" +
            "      });\n" +
            "    }\n" +
            "    if (btn) btn.classList.toggle('current', active);\n" +
            "    const panel = document.getElementById(panelId);\n" +
            "    if (!active && panel) panel.remove();\n" +
            "  };\n" +
            "  const bbTabHtml = (label, countId) =>\n" +
            "    '<span class=\"bb-tab-inner\"><span class=\"bb-tab-lbl\">' + label + '</span>' +\n" +
            "      '<span class=\"bb-tab-split\">' +\n" +
            "        '<span class=\"bb-tab-mark\" aria-hidden=\"true\"><svg viewBox=\"0 0 16 16\" fill=\"currentColor\" aria-hidden=\"true\"><path d=\"M9.5 1L3 9h4.3L6.5 15 13 7H8.7L9.5 1z\"/></svg>BB</span>' +\n" +
            "        '<span class=\"bb-tab-count\" id=\"' + countId + '\" style=\"display:none\"></span>' +\n" +
            "      '</span>' +\n" +
            "    '</span>';\n" +
            "  const bbUpdateTabBadge = (btnId, countId, cnt, suffix, baseTitle, unit) => {\n" +
            "    const badge = document.getElementById(countId);\n" +
            "    const btn = document.getElementById(btnId);\n" +
            "    if (!badge && !btn) return;\n" +
            "    const has = typeof cnt === 'number';\n" +
            "    if (badge) {\n" +
            "      const disp = has ? 'inline-flex' : 'none';\n" +
            "      if (has) { const txt = cnt + suffix; if (badge.textContent !== txt) badge.textContent = txt; }\n" +
            "      if (badge.style.display !== disp) badge.style.display = disp;\n" +
            "    }\n" +
            "    if (btn) {\n" +
            "      const tip = has ? (baseTitle + ' \u00B7 ' + cnt + ' ' + unit) : baseTitle;\n" +
            "      if (btn.title !== tip) { btn.title = tip; btn.setAttribute('aria-label', tip); }\n" +
            "    }\n" +
            "  };\n" +
            "  const encDefaultCount = (b) => {\n" +
            "    if (!b || !b.matches) return null;\n" +
            "    const vals = Object.values(b.matches);\n" +
            "    if (vals.length === 0 && !b.scanned) return null;\n" +
            "    if (b._defCntLen === vals.length && typeof b._defCntVal === 'number') return b._defCntVal;\n" +
            "    const seen = Object.create(null);\n" +
            "    let cnt = 0;\n" +
            "    for (const m of vals) {\n" +
            "      if (!m || !m.me || !Array.isArray(m.p) || m.rm) continue;\n" +
            "      for (const p of m.p) {\n" +
            "        const pid = p.id || (p.n + '#' + p.tag).toLowerCase();\n" +
            "        const n = (seen[pid] || 0) + 1;\n" +
            "        seen[pid] = n;\n" +
            "        if (n === 2) cnt++;\n" +
            "      }\n" +
            "    }\n" +
            "    b._defCntLen = vals.length;\n" +
            "    b._defCntVal = cnt;\n" +
            "    return cnt;\n" +
            "  };\n" +
            "  const updateEncountersTabBadge = (prof) => bbUpdateTabBadge('bb-enc-tab-btn', 'bb-enc-tab-count', encDefaultCount(prof ? encStore[prof.encKey] : null), 'p', 'BlitzBlock Encounters', 'recurring players');\n" +
            "  const encStartScan = (prof, force) => bbScanProfileMatches(prof, encGetBucket(prof.encKey), encExtractRecord, 'saveEncounters', () => { const cur = parseProfilePath(location.pathname || ''); if (cur && cur.encKey === prof.encKey) updateEncountersTabBadge(cur); if (encUi.active && encUi.profileKey === prof.encKey) renderEncountersPanel(prof); }, force);\n" +
            "  const encAggregate = (matchesMap, queueFilter) => {\n" +
            "    const players = Object.create(null);\n" +
            "    const queueSet = Object.create(null);\n" +
            "    let totalMatches = 0, remakes = 0;\n" +
            "    const all = Object.values(matchesMap || {}).sort((a, b) => (b.t || 0) - (a.t || 0));\n" +
            "    for (const m of all) {\n" +
            "      if (!m || !m.me || !Array.isArray(m.p)) continue;\n" +
            "      const qName = encQueueName(m.q, m.m);\n" +
            "      queueSet[qName] = (queueSet[qName] || 0) + 1;\n" +
            "      if (queueFilter !== 'ALL' && qName !== queueFilter) continue;\n" +
            "      totalMatches++;\n" +
            "      if (m.rm) { remakes++; continue; }\n" +
            "      const mins = Math.max(1, (m.d || 1) / 60);\n" +
            "      const myWin = Boolean(m.me.w);\n" +
            "      for (const p of m.p) {\n" +
            "        const pid = p.id || (p.n + '#' + p.tag).toLowerCase();\n" +
            "        let row = players[pid];\n" +
            "        if (!row) {\n" +
            "          row = players[pid] = {\n" +
            "            id: pid, n: p.n, tag: p.tag, ic: p.ic, lastTs: m.t || 0,\n" +
            "            total: 0, wG: 0, wW: 0, vG: 0, vW: 0,\n" +
            "            k: 0, d: 0, a: 0, csM: 0, dmg: 0, kp: 0,\n" +
            "            roles: Object.create(null), queues: Object.create(null),\n" +
            "            champs: Object.create(null), combos: Object.create(null), matches: []\n" +
            "          };\n" +
            "        }\n" +
            "        if ((m.t || 0) > row.lastTs) { row.lastTs = m.t; row.n = p.n; row.tag = p.tag; row.ic = p.ic; }\n" +
            "        row.total++;\n" +
            "        if (p.rel === 'with') { row.wG++; if (myWin) row.wW++; }\n" +
            "        else { row.vG++; if (myWin) row.vW++; }\n" +
            "        row.k += p.k; row.d += p.d; row.a += p.a;\n" +
            "        row.csM += (p.cs / mins); row.dmg += p.dmg; row.kp += p.kp;\n" +
            "        row.roles[p.r] = (row.roles[p.r] || 0) + 1;\n" +
            "        row.queues[qName] = (row.queues[qName] || 0) + 1;\n" +
            "        let ch = row.champs[p.c];\n" +
            "        if (!ch) ch = row.champs[p.c] = { c: p.c, g: 0, w: 0, wG: 0, vG: 0, k: 0, d: 0, a: 0, csM: 0, dmg: 0 };\n" +
            "        ch.g++; if (myWin) ch.w++; if (p.rel === 'with') ch.wG++; else ch.vG++;\n" +
            "        ch.k += p.k; ch.d += p.d; ch.a += p.a; ch.csM += (p.cs / mins); ch.dmg += p.dmg;\n" +
            "        const cbKey = p.rel + '|' + m.me.c + '|' + p.c;\n" +
            "        let cb = row.combos[cbKey];\n" +
            "        if (!cb) cb = row.combos[cbKey] = { rel: p.rel, me: m.me.c, them: p.c, g: 0, w: 0 };\n" +
            "        cb.g++; if (myWin) cb.w++;\n" +
            "        row.matches.push({ id: m.id, t: m.t, d: m.d, q: qName, rel: p.rel, myWin, meC: m.me.c, meR: m.me.r, c: p.c, r: p.r, k: p.k, de: p.d, a: p.a });\n" +
            "      }\n" +
            "    }\n" +
            "    const list = Object.values(players).map(r => {\n" +
            "      const g = Math.max(1, r.total);\n" +
            "      return Object.assign(r, {\n" +
            "        kdaRatio: (r.k + r.a) / Math.max(1, r.d),\n" +
            "        kdaTxt: (r.k / g).toFixed(1) + '/' + (r.d / g).toFixed(1) + '/' + (r.a / g).toFixed(1),\n" +
            "        avgCsm: (r.csM / g).toFixed(1),\n" +
            "        avgDmg: Math.round(r.dmg / g),\n" +
            "        avgKp: Math.round(r.kp / g),\n" +
            "        roleArr: Object.entries(r.roles).sort((a, b) => b[1] - a[1]),\n" +
            "        queueArr: Object.entries(r.queues).sort((a, b) => b[1] - a[1]),\n" +
            "        champArr: Object.values(r.champs).sort((a, b) => b.g - a.g || b.w - a.w),\n" +
            "        comboArr: Object.values(r.combos).sort((a, b) => b.g - a.g || b.w - a.w)\n" +
            "      });\n" +
            "    });\n" +
            "    return { list, queues: Object.entries(queueSet).sort((a, b) => b[1] - a[1]).map(x => x[0]), totalMatches, remakes };\n" +
            "  };\n" +
            "  const renderEncountersPanel = (prof) => {\n" +
            "    const nav = document.querySelector('nav.page-tabs');\n" +
            "    if (!nav || !nav.parentElement) return;\n" +
            "    let panel = document.getElementById('bb-enc-panel');\n" +
            "    if (!panel) { panel = document.createElement('section'); panel.id = 'bb-enc-panel'; nav.insertAdjacentElement('afterend', panel); }\n" +
            "    const b = encGetBucket(prof.encKey);\n" +
            "    const agg = encAggregate(b.matches, encUi.queue);\n" +
            "    const filtered = agg.list.filter(r => {\n" +
            "      if (encUi.rel === 'with' && r.wG === 0) return false;\n" +
            "      if (encUi.rel === 'vs' && r.vG === 0) return false;\n" +
            "      if (encUi.rel === 'both' && (r.wG === 0 || r.vG === 0)) return false;\n" +
            "      const relG = encUi.rel === 'with' ? r.wG : (encUi.rel === 'vs' ? r.vG : r.total);\n" +
            "      if (relG < encUi.minGames) return false;\n" +
            "      if (encUi.search && !(r.n + '#' + r.tag).toLowerCase().includes(encUi.search.toLowerCase())) return false;\n" +
            "      return true;\n" +
            "    }).sort((a, x) => {\n" +
            "      if (encUi.sort === 'wrWith') return (x.wG ? x.wW / x.wG : -1) - (a.wG ? a.wW / a.wG : -1) || x.wG - a.wG;\n" +
            "      if (encUi.sort === 'vs') return x.vG - a.vG || x.total - a.total;\n" +
            "      if (encUi.sort === 'kda') return x.kdaRatio - a.kdaRatio;\n" +
            "      if (encUi.sort === 'recent') return x.lastTs - a.lastTs;\n" +
            "      return x.total - a.total || x.wG - a.wG;\n" +
            "    });\n" +
            "    updateEncountersTabBadge(prof);\n" +
            "    const wrP = (w, g) => g ? Math.round((w / g) * 100) : 0;\n" +
            "    const wrC = (p) => p >= 55 ? 'bb-enc-good' : (p < 45 ? 'bb-enc-bad' : 'bb-enc-mid');\n" +
            "    const barC = (p) => p >= 55 ? '' : (p < 45 ? 'bad' : 'mid');\n" +
            "    const topDuo = agg.list.filter(r => r.wG >= 2).sort((a, x) => x.wG - a.wG || (x.wW / x.wG) - (a.wW / a.wG))[0] || filtered[0] || null;\n" +
            "    let recWithW = 0, recWithG = 0, recVsW = 0, recVsG = 0;\n" +
            "    for (const r of agg.list) { if (r.wG >= 2) { recWithW += r.wW; recWithG += r.wG; } if (r.vG >= 2) { recVsW += r.vW; recVsG += r.vG; } }\n" +
            "    const pctScan = b.total > 0 ? Math.min(100, Math.round((b.done / b.total) * 100)) : 100;\n" +
            "    const scanHtml = b.scanning ? ('<div class=\"bb-enc-scan\"><span>Scanning profile matches <strong>' + b.done + ' / ' + (b.total || '?') + '</strong>\u2026</span><div class=\"bb-enc-track\"><div class=\"bb-enc-fill\" style=\"width:' + pctScan + '%\"></div></div><span class=\"bb-enc-muted\">Saving locally</span></div>') : (b.err ? '<div class=\"bb-enc-scan\"><span class=\"bb-enc-bad\">Scan warning: ' + esc(b.err) + '</span></div>' : '');\n" +
            "    const storedTotal = Object.keys(b.matches).length;\n" +
            "    /* 2C: Top Duo Hero Banner + 2 Stat Tiles */\n" +
            "    const heroHtml =\n" +
            "      '<div class=\"bb-enc-hero\">' +\n" +
            "        '<div class=\"bb-enc-hero-duo\">' +\n" +
            "          (topDuo ? ('<img class=\"bb-enc-hero-ava\" src=\"' + ENC_CDN_ICON(topDuo.ic) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><div style=\"min-width:0\"><div class=\"bb-enc-kpi-lbl\">' + (topDuo.wG >= 2 ? 'Top Duo Partner' : 'Most Seen Player') + '</div><div style=\"font-size:15px;font-weight:800;white-space:nowrap;overflow:hidden;text-overflow:ellipsis\">' + esc(topDuo.n) + (topDuo.tag ? ' <span class=\"bb-enc-muted\">#' + esc(topDuo.tag) + '</span>' : '') + '</div><div class=\"bb-enc-muted\">' + (topDuo.wG ? '<strong class=\"' + wrC(wrP(topDuo.wW, topDuo.wG)) + '\">' + wrP(topDuo.wW, topDuo.wG) + '% WR</strong> \u00B7 ' + topDuo.wW + 'W-' + (topDuo.wG - topDuo.wW) + 'L with' : '') + (topDuo.wG && topDuo.vG ? ' \u00B7 ' : '') + (topDuo.vG ? topDuo.vW + 'W-' + (topDuo.vG - topDuo.vW) + 'L vs' : '') + ' \u00B7 ' + topDuo.kdaRatio.toFixed(2) + ' KDA</div></div>') : '<div class=\"bb-enc-muted\">Scanning profile for top duo partner\u2026</div>') +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-enc-kpi\"><div class=\"bb-enc-kpi-lbl\">With vs Against WR</div><div class=\"bb-enc-kpi-val\">' +\n" +
            "          (recWithG ? '<span class=\"' + wrC(wrP(recWithW, recWithG)) + '\">' + wrP(recWithW, recWithG) + '%</span>' : '<span class=\"bb-enc-muted\">\u2014</span>') +\n" +
            "          '<span class=\"bb-enc-muted\" style=\"font-size:11.5px\">with \u00B7</span>' +\n" +
            "          (recVsG ? '<span class=\"' + wrC(wrP(recVsW, recVsG)) + '\">' + wrP(recVsW, recVsG) + '%</span>' : '<span class=\"bb-enc-muted\">\u2014</span>') +\n" +
            "        '</div><div class=\"bb-enc-kpi-sub\">' + recWithG + 'g with \u00B7 ' + recVsG + 'g vs recurring</div></div>' +\n" +
            "        '<div class=\"bb-enc-kpi\"><div class=\"bb-enc-kpi-lbl\">Recurring Players</div><div class=\"bb-enc-kpi-val\">' + filtered.length + ' <span class=\"bb-enc-muted\" style=\"font-size:12px\">shown</span></div><div class=\"bb-enc-kpi-sub\">' + agg.totalMatches + ' matches' + (agg.remakes ? ' (' + agg.remakes + ' remakes excl.)' : '') + '</div></div>' +\n" +
            "      '</div>';\n" +
            "    const relBtns = [['all', 'All'], ['with', 'With (Teammates)'], ['vs', 'Against (Enemies)'], ['both', 'Both']].map(x => '<button type=\"button\" class=\"bb-enc-chip ' + (encUi.rel === x[0] ? 'active' : '') + '\" data-enc-rel=\"' + x[0] + '\">' + x[1] + '</button>').join('');\n" +
            "    const qBtns = ['ALL'].concat(agg.queues).map(q => '<button type=\"button\" class=\"bb-enc-chip ' + (encUi.queue === q ? 'active' : '') + '\" data-enc-q=\"' + esc(q) + '\">' + (q === 'ALL' ? 'All Queues' : esc(q)) + '</button>').join('');\n" +
            "    const minBtns = [2, 3, 5, 1].map(n => '<button type=\"button\" class=\"bb-enc-chip ' + (encUi.minGames === n ? 'active' : '') + '\" data-enc-min=\"' + n + '\">' + (n === 1 ? 'All (1+)' : n + '+g') + '</button>').join('');\n" +
            "    /* 1C: Split Master-Detail + 3C Proportional Role Bar + 4B 2-Column All-in-One */\n" +
            "    let mainHtml = '';\n" +
            "    if (!filtered.length) {\n" +
            "      mainHtml = '<div class=\"bb-enc-kpi bb-enc-muted\" style=\"padding:26px;text-align:center\">' + (b.scanning ? 'Loading matches\u2026' : 'No players match these filters yet. Try \"All (1+)\" or a different queue.') + '</div>';\n" +
            "    } else {\n" +
            "      const sel = filtered.find(x => x.id === encUi.selectedId) || filtered[0];\n" +
            "      encUi.selectedId = sel.id;\n" +
            "      const listItems = filtered.slice(0, 150).map(r => {\n" +
            "        const primaryW = r.wG ? r.wW : r.vW;\n" +
            "        const primaryG = r.wG ? r.wG : r.vG;\n" +
            "        const p = wrP(primaryW, primaryG);\n" +
            "        const relMeta = (r.wG ? '<span class=\"bb-enc-tag with\">' + r.wG + ' with</span>' : '') + (r.vG ? ' <span class=\"bb-enc-tag vs\">' + r.vG + ' vs</span>' : '');\n" +
            "        return '<div class=\"bb-enc-litem ' + (r.id === sel.id ? 'active' : '') + '\" data-enc-sel=\"' + esc(r.id) + '\">' +\n" +
            "          '<div class=\"bb-enc-player\"><img class=\"bb-enc-ava\" src=\"' + ENC_CDN_ICON(r.ic) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><div style=\"min-width:0\"><div style=\"font-weight:700;white-space:nowrap;overflow:hidden;text-overflow:ellipsis\">' + esc(r.n) + '</div><div class=\"bb-enc-muted\">' + r.total + 'g \u00B7 ' + esc((r.roleArr[0] && r.roleArr[0][0]) || '') + ' ' + relMeta + '</div></div></div>' +\n" +
            "          '<div style=\"text-align:right;flex-shrink:0\"><strong class=\"' + wrC(p) + '\">' + p + '%</strong><div class=\"bb-enc-muted\">' + (r.wG ? r.wW + 'W-' + (r.wG - r.wW) + 'L' : r.vW + 'W-' + (r.vG - r.vW) + 'L') + '</div></div>' +\n" +
            "        '</div>';\n" +
            "      }).join('');\n" +
            "      const href = '/lol/profile/' + encodeURIComponent(prof.rawReg.toLowerCase()) + '/' + encodeURIComponent(sel.n + '-' + (sel.tag || prof.rawReg));\n" +
            "      const roleSegs = sel.roleArr.map(x => '<span title=\"' + esc(x[0]) + ': ' + x[1] + 'g\" style=\"flex:' + x[1] + ';background:' + (ENC_ROLE_COL[x[0]] || '#94a3b8') + '\"></span>').join('');\n" +
            "      const roleTxt = sel.roleArr.map(x => esc(x[0]) + ' ' + x[1]).join(' \u00B7 ');\n" +
            "      const qsHtml = sel.queueArr.map(x => '<span class=\"bb-enc-qpill\">' + esc(x[0]) + ' ' + x[1] + '</span>').join('');\n" +
            "      const withCard = '<div class=\"bb-enc-rel-box\"><div class=\"bb-enc-rel-line\"><span><span class=\"bb-enc-tag with\">WITH</span> Teammate</span>' + (sel.wG ? '<strong class=\"' + wrC(wrP(sel.wW, sel.wG)) + '\">' + wrP(sel.wW, sel.wG) + '% (' + sel.wW + 'W-' + (sel.wG - sel.wW) + 'L)</strong>' : '<span class=\"bb-enc-muted\">0 games</span>') + '</div>' + (sel.wG ? '<div class=\"bb-enc-wrbar ' + barC(wrP(sel.wW, sel.wG)) + '\"><i style=\"width:' + wrP(sel.wW, sel.wG) + '%\"></i></div>' : '') + '</div>';\n" +
            "      const vsCard = '<div class=\"bb-enc-rel-box\"><div class=\"bb-enc-rel-line\"><span><span class=\"bb-enc-tag vs\">AGAINST</span> Enemy</span>' + (sel.vG ? '<strong class=\"' + wrC(wrP(sel.vW, sel.vG)) + '\">' + wrP(sel.vW, sel.vG) + '% (' + sel.vW + 'W-' + (sel.vG - sel.vW) + 'L)</strong>' : '<span class=\"bb-enc-muted\">0 games</span>') + '</div>' + (sel.vG ? '<div class=\"bb-enc-wrbar ' + barC(wrP(sel.vW, sel.vG)) + '\"><i style=\"width:' + wrP(sel.vW, sel.vG) + '%\"></i></div>' : '') + '</div>';\n" +
            "      const champsHtml = '<div class=\"bb-enc-sublist\">' + sel.champArr.slice(0, 8).map(ch => {\n" +
            "        const p = wrP(ch.w, ch.g), g = Math.max(1, ch.g);\n" +
            "        return '<div class=\"bb-enc-subrow\"><div style=\"display:flex;align-items:center;gap:7px\"><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(ch.c) + '\" alt=\"' + esc(ch.c) + '\" onerror=\"this.style.visibility=\\'hidden\\'\" /><div><strong>' + esc(ch.c) + '</strong><div class=\"bb-enc-muted\">' + ch.g + 'g (' + (ch.wG ? ch.wG + ' with' : '') + (ch.wG && ch.vG ? ' \u00B7 ' : '') + (ch.vG ? ch.vG + ' vs' : '') + ') \u00B7 ' + (ch.csM / g).toFixed(1) + ' CS/m \u00B7 ' + (ch.dmg / g / 1000).toFixed(1) + 'k</div></div></div><div style=\"text-align:right\"><strong class=\"' + wrC(p) + '\">' + p + '%</strong> <span class=\"bb-enc-muted\">(' + ch.w + 'W-' + (ch.g - ch.w) + 'L)</span><div class=\"bb-enc-muted\">' + (ch.k / g).toFixed(1) + '/' + (ch.d / g).toFixed(1) + '/' + (ch.a / g).toFixed(1) + '</div></div></div>';\n" +
            "      }).join('') + '</div>';\n" +
            "      const combosHtml = '<div class=\"bb-enc-sublist\">' + sel.comboArr.slice(0, 6).map(cb => {\n" +
            "        const p = wrP(cb.w, cb.g);\n" +
            "        return '<div class=\"bb-enc-subrow\"><div style=\"display:flex;align-items:center;gap:5px\"><span class=\"bb-enc-tag ' + cb.rel + '\">' + (cb.rel === 'with' ? 'WITH' : 'VS') + '</span><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(cb.me) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><span>' + esc(cb.me) + '</span><span class=\"bb-enc-muted\">' + (cb.rel === 'with' ? '+' : 'vs') + '</span><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(cb.them) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><strong>' + esc(cb.them) + '</strong></div><div><strong class=\"' + wrC(p) + '\">' + p + '%</strong> <span class=\"bb-enc-muted\">' + cb.w + 'W-' + (cb.g - cb.w) + 'L</span></div></div>';\n" +
            "      }).join('') + '</div>';\n" +
            "      const matchesHtml = '<div class=\"bb-enc-sublist\">' + sel.matches.slice(0, 20).map(m => '<div class=\"bb-enc-subrow ' + (m.myWin ? 'win' : 'loss') + '\"><div style=\"display:flex;align-items:center;gap:5px;flex-wrap:wrap\"><strong class=\"' + (m.myWin ? 'bb-enc-good' : 'bb-enc-bad') + '\" style=\"width:13px\">' + (m.myWin ? 'W' : 'L') + '</strong><span class=\"bb-enc-tag ' + m.rel + '\">' + (m.rel === 'with' ? 'WITH' : 'VS') + '</span><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(m.meC) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><span class=\"bb-enc-muted\">' + (m.rel === 'with' ? '+' : 'vs') + '</span><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(m.c) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><strong>' + esc(m.c) + '</strong><span class=\"bb-enc-qpill\">' + esc(m.r) + '</span><span class=\"bb-enc-qpill\">' + esc(m.q) + '</span></div><div style=\"text-align:right\"><strong>' + m.k + '/' + m.de + '/' + m.a + '</strong> <span class=\"bb-enc-muted\">\u00B7 ' + Math.round((m.d || 0) / 60) + 'm \u00B7 ' + encTimeAgo(m.t) + '</span></div></div>').join('') + '</div>';\n" +
            "      mainHtml =\n" +
            "        '<div class=\"bb-enc-split\">' +\n" +
            "          '<div class=\"bb-enc-list\">' + listItems + '</div>' +\n" +
            "          '<div class=\"bb-enc-detail-card\">' +\n" +
            "            '<div class=\"bb-enc-dhead\">' +\n" +
            "              '<div class=\"bb-enc-player\"><img class=\"bb-enc-ava lg\" src=\"' + ENC_CDN_ICON(sel.ic) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><div style=\"min-width:0\"><a class=\"bb-enc-plink\" style=\"font-size:15px\" href=\"' + href + '\">' + esc(sel.n) + (sel.tag ? ' <span class=\"bb-enc-muted\">#' + esc(sel.tag) + '</span>' : '') + '</a><div class=\"bb-enc-muted\">Last seen ' + encTimeAgo(sel.lastTs) + ' \u00B7 ' + sel.kdaTxt + ' (' + sel.kdaRatio.toFixed(2) + ' KDA) \u00B7 ' + sel.avgCsm + ' CS/m \u00B7 ' + sel.avgKp + '% KP</div></div></div>' +\n" +
            "              '<div style=\"min-width:150px\"><div class=\"bb-enc-rolebar\">' + roleSegs + '</div><div class=\"bb-enc-muted\" style=\"margin-bottom:4px\">' + roleTxt + '</div><div class=\"bb-enc-pills\">' + qsHtml + '</div></div>' +\n" +
            "            '</div>' +\n" +
            "            '<div class=\"bb-enc-rel-row\">' + withCard + vsCard + '</div>' +\n" +
            "            '<div class=\"bb-enc-2col\">' +\n" +
            "              '<div><div class=\"bb-enc-sec-lbl\">Their Champions (' + sel.champArr.length + ')</div>' + champsHtml + '<div class=\"bb-enc-sec-lbl\" style=\"margin-top:12px\">Combos &amp; Matchups (' + sel.comboArr.length + ')</div>' + combosHtml + '</div>' +\n" +
            "              '<div><div class=\"bb-enc-sec-lbl\">Recent Shared Matches (' + sel.matches.length + ')</div>' + matchesHtml + '</div>' +\n" +
            "            '</div>' +\n" +
            "          '</div>' +\n" +
            "        '</div>';\n" +
            "    }\n" +
            "    panel.innerHTML = scanHtml + heroHtml +\n" +
            "      '<div class=\"bb-enc-bar\"><div class=\"bb-enc-grp\">' + relBtns + '<span class=\"bb-enc-sep\"></span>' + minBtns + '</div><div class=\"bb-enc-grp\"><input class=\"bb-enc-input\" id=\"bb-enc-search\" type=\"search\" placeholder=\"Filter player...\" value=\"' + esc(encUi.search) + '\" /><select class=\"bb-enc-select\" id=\"bb-enc-sort\" aria-label=\"Sort encounters\"><option value=\"games\"' + (encUi.sort === 'games' ? ' selected' : '') + '>Most Games</option><option value=\"wrWith\"' + (encUi.sort === 'wrWith' ? ' selected' : '') + '>Highest WR With</option><option value=\"vs\"' + (encUi.sort === 'vs' ? ' selected' : '') + '>Most Faced (Vs)</option><option value=\"kda\"' + (encUi.sort === 'kda' ? ' selected' : '') + '>Highest KDA</option><option value=\"recent\"' + (encUi.sort === 'recent' ? ' selected' : '') + '>Most Recent</option></select></div></div>' +\n" +
            "      '<div class=\"bb-enc-bar\"><div class=\"bb-enc-grp\">' + qBtns + '</div></div>' +\n" +
            "      mainHtml +\n" +
            "      '<div class=\"bb-enc-foot\"><span class=\"bb-enc-muted\">Local history (encounters.json): <strong>' + storedTotal + '</strong> matches saved for this profile</span><div class=\"bb-enc-grp\"><button type=\"button\" class=\"bb-link-btn\" id=\"bb-enc-rescan\">Rescan Blitz</button><span class=\"bb-enc-muted\">\u00B7</span><button type=\"button\" class=\"bb-link-btn\" id=\"bb-enc-openfile\">Open local file</button></div></div>';\n" +
            "    panel.querySelectorAll('[data-enc-rel]').forEach(btn => { btn.onclick = () => { encUi.rel = btn.dataset.encRel; renderEncountersPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-enc-q]').forEach(btn => { btn.onclick = () => { encUi.queue = btn.dataset.encQ; renderEncountersPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-enc-min]').forEach(btn => { btn.onclick = () => { encUi.minGames = Number(btn.dataset.encMin); renderEncountersPanel(prof); }; });\n" +
            "    const si = panel.querySelector('#bb-enc-search');\n" +
            "    if (si) { si.oninput = (e) => { encUi.search = e.target.value; renderEncountersPanel(prof); const el = document.getElementById('bb-enc-search'); if (el) { el.focus(); el.setSelectionRange(el.value.length, el.value.length); } }; }\n" +
            "    const ss = panel.querySelector('#bb-enc-sort');\n" +
            "    if (ss) ss.onchange = (e) => { encUi.sort = e.target.value; renderEncountersPanel(prof); };\n" +
            "    panel.querySelectorAll('[data-enc-sel]').forEach(el => { el.onclick = () => { encUi.selectedId = el.dataset.encSel; renderEncountersPanel(prof); }; });\n" +
            "    const rs = panel.querySelector('#bb-enc-rescan');\n" +
            "    if (rs) rs.onclick = () => encStartScan(prof, true);\n" +
            "    const of = panel.querySelector('#bb-enc-openfile');\n" +
            "    if (of) of.onclick = () => sendAction('openEncountersFile', '');\n" +
            "  };\n" +
            "  const setEncountersActive = (active, prof) => {\n" +
            "    if (active && typeof insUi !== 'undefined' && insUi.active && typeof setInsightsActive === 'function') setInsightsActive(false, null);\n" +
            "    encUi.active = active;\n" +
            "    bbToggleProfileTab(active, 'bb-enc-tab-btn', 'bb-enc-panel');\n" +
            "    if (!active) return;\n" +
            "    if (prof) {\n" +
            "      encUi.profileKey = prof.encKey;\n" +
            "      const b = encGetBucket(prof.encKey);\n" +
            "      renderEncountersPanel(prof);\n" +
            "      if (!b.loadedLocal) { b.loadedLocal = true; sendAction('loadEncounters', prof.encKey); }\n" +
            "      else if (b.localReady) encStartScan(prof, false);\n" +
            "    }\n" +
            "  };\n" +
            "  window.__blitzBlockEncounters = (payload) => {\n" +
            "    if (!payload || !payload.profileKey) return;\n" +
            "    const b = encGetBucket(payload.profileKey);\n" +
            "    const m = payload.matches || {};\n" +
            "    for (const k of Object.keys(m)) { if (!b.matches[k]) b.matches[k] = m[k]; }\n" +
            "    b.localReady = true;\n" +
            "    b._defCntLen = -1;\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (prof && prof.encKey === payload.profileKey) {\n" +
            "      updateEncountersTabBadge(prof);\n" +
            "      if (encUi.active) {\n" +
            "        renderEncountersPanel(prof);\n" +
            "        if (!b.scanned) encStartScan(prof, false);\n" +
            "      }\n" +
            "    }\n" +
            "  };\n" +
            "  window.__blitzBlockEncountersSaved = (profileKey) => {\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (prof && prof.encKey === profileKey) {\n" +
            "      updateEncountersTabBadge(prof);\n" +
            "      if (encUi.active) renderEncountersPanel(prof);\n" +
            "    }\n" +
            "  };\n" +
            "  const ensureEncountersTab = () => {\n" +
            "    if (state.adOnly) {\n" +
            "      if (encUi.active) setEncountersActive(false, null);\n" +
            "      const ex = document.getElementById('bb-enc-tab-li'); if (ex) ex.remove();\n" +
            "      const p = document.getElementById('bb-enc-panel'); if (p) p.remove();\n" +
            "      return;\n" +
            "    }\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (location.pathname !== encUi.lastPath) {\n" +
            "      encUi.lastPath = location.pathname;\n" +
            "      if (encUi.active) setEncountersActive(false, null);\n" +
            "      encUi.selectedId = '';\n" +
            "    }\n" +
            "    if (!prof) { const ex = document.getElementById('bb-enc-tab-li'); if (ex) ex.remove(); const p = document.getElementById('bb-enc-panel'); if (p) p.remove(); return; }\n" +
            "    const nav = document.querySelector('nav.page-tabs');\n" +
            "    const ul = nav && nav.querySelector('ul');\n" +
            "    if (!ul) return;\n" +
            "    let li = document.getElementById('bb-enc-tab-li');\n" +
            "    if (!li) {\n" +
            "      const sampleLi = ul.querySelector('li');\n" +
            "      const sampleTab = ul.querySelector('a.page-tab, button.page-tab');\n" +
            "      li = document.createElement('li'); li.id = 'bb-enc-tab-li';\n" +
            "      if (sampleLi) li.className = sampleLi.className;\n" +
            "      const btn = document.createElement('button'); btn.type = 'button'; btn.id = 'bb-enc-tab-btn';\n" +
            "      btn.className = sampleTab ? sampleTab.className.replace(/\\bcurrent\\b/g, '').trim() : 'type-form--tab page-tab';\n" +
            "      btn.innerHTML = bbTabHtml('Encounters', 'bb-enc-tab-count');\n" +
            "      btn.onclick = (e) => {\n" +
            "        e.preventDefault(); e.stopPropagation();\n" +
            "        const cur = parseProfilePath(location.pathname || '');\n" +
            "        if (cur) setEncountersActive(true, cur);\n" +
            "      };\n" +
            "      li.append(btn);\n" +
            "      ul.append(li);\n" +
            "    } else if (!li.isConnected) { ul.append(li); }\n" +
            "    if (!ul.dataset.bbEncHooked) {\n" +
            "      ul.dataset.bbEncHooked = '1';\n" +
            "      ul.addEventListener('click', (e) => {\n" +
            "        if (encUi.active && e.target.closest('a.page-tab, button.page-tab') && !e.target.closest('#bb-enc-tab-btn')) setEncountersActive(false, null);\n" +
            "      }, true);\n" +
            "    }\n" +
            "    const b = encGetBucket(prof.encKey);\n" +
            "    if (!b.loadedLocal) { b.loadedLocal = true; sendAction('loadEncounters', prof.encKey); }\n" +
            "    updateEncountersTabBadge(prof);\n" +
            "    if (encUi.active && !document.getElementById('bb-enc-panel')) setEncountersActive(true, prof);\n" +
            "  };\n" +
            "  // --- In-Game / Match Player Card Encounter Badges + Stylized Popover ---\n" +
            "  let encAllLoaded = false;\n" +
            "  const encIndexCache = Object.create(null); // profileKey -> { byFull, byName, matchCount }\n" +
            "  window.__blitzBlockAllEncounters = (payload) => {\n" +
            "    encAllLoaded = true;\n" +
            "    const profs = (payload && payload.profiles) || {};\n" +
            "    for (const key of Object.keys(profs)) {\n" +
            "      const b = encGetBucket(key);\n" +
            "      const m = profs[key] || {};\n" +
            "      for (const id of Object.keys(m)) { if (!b.matches[id]) b.matches[id] = m[id]; }\n" +
            "      b.loadedLocal = true;\n" +
            "      b.localReady = true;\n" +
            "      b._defCntLen = -1;\n" +
            "      delete encIndexCache[key];\n" +
            "    }\n" +
            "    const curProf = parseProfilePath(location.pathname || '');\n" +
            "    if (curProf) updateEncountersTabBadge(curProf);\n" +
            "    enhanceInGameEncounters();\n" +
            "    if (typeof renderPostGameDebrief === 'function') renderPostGameDebrief();\n" +
            "  };\n" +
            "  const encGetIndex = (key) => {\n" +
            "    const b = encStore[key];\n" +
            "    if (!b) return null;\n" +
            "    const cnt = Object.keys(b.matches).length;\n" +
            "    if (encIndexCache[key] && encIndexCache[key].matchCount === cnt) return encIndexCache[key];\n" +
            "    const agg = encAggregate(b.matches, 'ALL');\n" +
            "    const byFull = Object.create(null), byName = Object.create(null);\n" +
            "    for (const r of agg.list) {\n" +
            "      const fk = (r.n + '#' + r.tag).toLowerCase();\n" +
            "      const nk = r.n.toLowerCase();\n" +
            "      byFull[fk] = r;\n" +
            "      if (!byName[nk] || r.total > byName[nk].total) byName[nk] = r;\n" +
            "    }\n" +
            "    return (encIndexCache[key] = { byFull, byName, matchCount: cnt });\n" +
            "  };\n" +
            "  const openInGameEncounterPop = (anchor, r, rawReg) => {\n" +
            "    let pop = document.getElementById('bb-ig-enc-pop');\n" +
            "    if (!pop && document.body) { pop = document.createElement('div'); pop.id = 'bb-ig-enc-pop'; pop.className = 'bb-popover'; document.body.append(pop); }\n" +
            "    if (!pop) return;\n" +
            "    if (pop.classList.contains('open') && pop.dataset.bbPopId === r.id) { pop.classList.remove('open'); return; }\n" +
            "    pop.dataset.bbPopId = r.id;\n" +
            "    const wrP = (w, g) => g ? Math.round((w / g) * 100) : 0;\n" +
            "    const wrC = (p) => p >= 55 ? 'bb-enc-good' : (p < 45 ? 'bb-enc-bad' : 'bb-enc-mid');\n" +
            "    const barC = (p) => p >= 55 ? '' : (p < 45 ? 'bad' : 'mid');\n" +
            "    const lg = r.matches[0];\n" +
            "    const href = '/lol/profile/' + encodeURIComponent((rawReg || 'euw1').toLowerCase()) + '/' + encodeURIComponent(r.n + '-' + (r.tag || rawReg || 'EUW'));\n" +
            "    const withBox = '<div class=\"bb-enc-rel-box\"><div class=\"bb-enc-rel-line\"><span class=\"bb-enc-tag with\">WITH</span>' + (r.wG ? '<strong class=\"' + wrC(wrP(r.wW, r.wG)) + '\">' + wrP(r.wW, r.wG) + '% (' + r.wW + 'W-' + (r.wG - r.wW) + 'L)</strong>' : '<span class=\"bb-enc-muted\">0g</span>') + '</div>' + (r.wG ? '<div class=\"bb-enc-wrbar ' + barC(wrP(r.wW, r.wG)) + '\"><i style=\"width:' + wrP(r.wW, r.wG) + '%\"></i></div>' : '') + '</div>';\n" +
            "    const vsBox = '<div class=\"bb-enc-rel-box\"><div class=\"bb-enc-rel-line\"><span class=\"bb-enc-tag vs\">AGAINST</span>' + (r.vG ? '<strong class=\"' + wrC(wrP(r.vW, r.vG)) + '\">' + wrP(r.vW, r.vG) + '% (' + r.vW + 'W-' + (r.vG - r.vW) + 'L)</strong>' : '<span class=\"bb-enc-muted\">0g</span>') + '</div>' + (r.vG ? '<div class=\"bb-enc-wrbar ' + barC(wrP(r.vW, r.vG)) + '\"><i style=\"width:' + wrP(r.vW, r.vG) + '%\"></i></div>' : '') + '</div>';\n" +
            "    const lastHtml = lg ? ('<div class=\"bb-ig-last\"><div style=\"display:flex;justify-content:space-between;align-items:center;margin-bottom:6px;font-size:10px;font-weight:700;text-transform:uppercase;color:hsla(var(--shade2-hsl)/1)\"><span>Last Seen \u00B7 ' + encTimeAgo(lg.t) + '</span><span><span class=\"bb-enc-tag ' + lg.rel + '\">' + (lg.rel === 'with' ? 'WITH' : 'AGAINST') + '</span> <span class=\"bb-enc-res ' + (lg.myWin ? 'w' : 'l') + '\">' + (lg.myWin ? 'WIN' : 'LOSS') + '</span></span></div><div style=\"display:flex;align-items:center;justify-content:space-between;gap:8px;flex-wrap:wrap\"><div style=\"display:flex;align-items:center;gap:5px\"><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(lg.meC) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><span>' + esc(lg.meC) + '</span><span class=\"bb-enc-muted\">' + (lg.rel === 'with' ? '+' : 'vs') + '</span><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(lg.c) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><strong>' + esc(lg.c) + '</strong></div><div style=\"font-size:11px\"><strong>' + lg.k + '/' + lg.de + '/' + lg.a + '</strong> <span class=\"bb-enc-muted\">\u00B7 ' + esc(lg.q) + ' \u00B7 ' + Math.round((lg.d || 0) / 60) + 'm</span></div></div></div>') : '';\n" +
            "    const champsHtml = r.champArr.slice(0, 3).map(ch => '<div class=\"bb-enc-subrow\"><div style=\"display:flex;align-items:center;gap:6px\"><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(ch.c) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><strong>' + esc(ch.c) + '</strong></div><div><strong class=\"' + wrC(wrP(ch.w, ch.g)) + '\">' + wrP(ch.w, ch.g) + '%</strong> <span class=\"bb-enc-muted\">' + ch.w + 'W-' + (ch.g - ch.w) + 'L (' + ch.g + 'g)</span></div></div>').join('');\n" +
            "    const recentHtml = r.matches.slice(0, 4).map(m => '<div class=\"bb-enc-subrow ' + (m.myWin ? 'win' : 'loss') + '\"><div style=\"display:flex;align-items:center;gap:5px\"><strong class=\"' + (m.myWin ? 'bb-enc-good' : 'bb-enc-bad') + '\" style=\"width:12px\">' + (m.myWin ? 'W' : 'L') + '</strong><span class=\"bb-enc-tag ' + m.rel + '\">' + (m.rel === 'with' ? 'W' : 'VS') + '</span><img class=\"bb-enc-cico\" src=\"' + ENC_CDN_CHAMP(m.c) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><span class=\"bb-enc-qpill\">' + esc(m.q) + '</span></div><div><strong>' + m.k + '/' + m.de + '/' + m.a + '</strong> <span class=\"bb-enc-muted\">\u00B7 ' + encTimeAgo(m.t) + '</span></div></div>').join('');\n" +
            "    pop.innerHTML =\n" +
            "      '<div class=\"bb-pop-head\"><div class=\"bb-enc-player\"><img class=\"bb-enc-ava\" src=\"' + ENC_CDN_ICON(r.ic) + '\" alt=\"\" onerror=\"this.style.visibility=\\'hidden\\'\" /><div><strong>' + esc(r.n) + '</strong>' + (r.tag ? ' <span class=\"bb-enc-muted\">#' + esc(r.tag) + '</span>' : '') + '<div class=\"bb-enc-muted\">' + r.total + ' encounters \u00B7 ' + r.kdaRatio.toFixed(2) + ' KDA</div></div></div><button type=\"button\" class=\"bb-link-btn\" id=\"bb-ig-pop-close\" aria-label=\"Close\">\u2715</button></div>' +\n" +
            "      '<div class=\"bb-enc-rel-row\">' + withBox + vsBox + '</div>' +\n" +
            "      lastHtml +\n" +
            "      '<div class=\"bb-enc-sec-lbl\">Their Top Champions</div><div class=\"bb-enc-sublist\" style=\"margin-bottom:9px\">' + champsHtml + '</div>' +\n" +
            "      '<div class=\"bb-enc-sec-lbl\">Recent Matches</div><div class=\"bb-enc-sublist\">' + recentHtml + '</div>' +\n" +
            "      '<div class=\"bb-pop-foot\"><span class=\"bb-enc-muted\">From encounters.json</span><a class=\"bb-link-btn\" href=\"' + href + '\" id=\"bb-ig-pop-prof\">Open Profile \u2197</a></div>';\n" +
            "    pop.querySelector('#bb-ig-pop-close').onclick = () => pop.classList.remove('open');\n" +
            "    const pf = pop.querySelector('#bb-ig-pop-prof');\n" +
            "    if (pf) pf.onclick = () => pop.classList.remove('open');\n" +
            "    pop.classList.add('open');\n" +
            "    positionPopover(pop, anchor);\n" +
            "  };\n" +
            "  const enhanceInGameEncounters = () => {\n" +
            "    if (state.adOnly) {\n" +
            "      document.querySelectorAll('.bb-ig-enc').forEach(el => el.remove());\n" +
            "      const igp = document.getElementById('bb-ig-enc-pop'); if (igp) igp.classList.remove('open');\n" +
            "      return;\n" +
            "    }\n" +
            "    const path = location.pathname || '';\n" +
            "    if (/^\\/lol\\/profile\\//i.test(path)) return;\n" +
            "    if (!encAllLoaded) { encAllLoaded = true; sendAction('loadAllEncounters', ''); return; }\n" +
            "    const links = Array.from(document.querySelectorAll('a[href*=\"/lol/profile/\"]'));\n" +
            "    if (links.length < 2) return;\n" +
            "    const entries = [];\n" +
            "    const seenCard = new Set();\n" +
            "    for (const a of links) {\n" +
            "      if (a.closest('nav, aside, #bb-ig-enc-pop, #bb-health-wrap, #bb-dashboard-pop')) continue;\n" +
            "      const info = parseProfilePath(a.getAttribute('href') || '');\n" +
            "      if (!info || info.subPath) continue;\n" +
            "      const card = findPlayerCard(a);\n" +
            "      if (!card || seenCard.has(card)) continue;\n" +
            "      seenCard.add(card);\n" +
            "      entries.push({ a, info, card });\n" +
            "    }\n" +
            "    if (entries.length < 2) return;\n" +
            "    // Identify which stored profile in encounters.json belongs to the user in this match\n" +
            "    let myKey = '';\n" +
            "    for (const e of entries) { if (encStore[e.info.encKey] && Object.keys(encStore[e.info.encKey].matches).length > 0) { myKey = e.info.encKey; break; } }\n" +
            "    if (!myKey) {\n" +
            "      let bestCnt = 0;\n" +
            "      for (const k of Object.keys(encStore)) { const c = Object.keys(encStore[k].matches).length; if (c > bestCnt) { bestCnt = c; myKey = k; } }\n" +
            "    }\n" +
            "    if (!myKey) return;\n" +
            "    // Background-refresh user's own profile once per session so encounters.json stays fresh\n" +
            "    const selfEntry = entries.find(e => e.info.encKey === myKey);\n" +
            "    if (selfEntry && encStore[myKey] && !encStore[myKey].scanned && !encStore[myKey].scanning) encStartScan(selfEntry.info, false);\n" +
            "    const idx = encGetIndex(myKey);\n" +
            "    if (!idx) return;\n" +
            "    const wrP = (w, g) => g ? Math.round((w / g) * 100) : 0;\n" +
            "    const wrC = (p) => p >= 55 ? 'bb-enc-good' : (p < 45 ? 'bb-enc-bad' : 'bb-enc-mid');\n" +
            "    for (const e of entries) {\n" +
            "      if (e.info.encKey === myKey) continue;\n" +
            "      const fullKey = (e.info.name + '#' + e.info.tag).toLowerCase();\n" +
            "      const r = idx.byFull[fullKey] || idx.byName[e.info.name.toLowerCase()];\n" +
            "      const existing = e.card.querySelector('.bb-ig-enc');\n" +
            "      if (!r || !r.total) { if (existing) existing.remove(); continue; }\n" +
            "      const sig = r.id + ':' + r.total + ':' + r.lastTs;\n" +
            "      if (existing && existing.dataset.bbEncSig === sig) continue;\n" +
            "      const lg = r.matches[0];\n" +
            "      const withTxt = r.wG ? ('<span class=\"bb-enc-tag with\">W</span><strong class=\"' + wrC(wrP(r.wW, r.wG)) + '\">' + wrP(r.wW, r.wG) + '%</strong><span class=\"bb-enc-muted\">(' + r.wW + '-' + (r.wG - r.wW) + ')</span>') : '';\n" +
            "      const vsTxt = r.vG ? ('<span class=\"bb-enc-tag vs\">VS</span><strong class=\"' + wrC(wrP(r.vW, r.vG)) + '\">' + wrP(r.vW, r.vG) + '%</strong><span class=\"bb-enc-muted\">(' + r.vW + '-' + (r.vG - r.vW) + ')</span>') : '';\n" +
            "      const lastTxt = lg ? ('<span>' + encTimeAgo(lg.t) + '</span><span class=\"bb-enc-tag ' + lg.rel + '\">' + (lg.rel === 'with' ? 'With' : 'Vs') + '</span><span class=\"bb-enc-res ' + (lg.myWin ? 'w' : 'l') + '\">' + (lg.myWin ? 'W' : 'L') + '</span>') : '';\n" +
            "      const btn = existing || document.createElement('button');\n" +
            "      btn.type = 'button'; btn.className = 'bb-ig-enc'; btn.dataset.bbEncSig = sig;\n" +
            "      btn.innerHTML = '<span class=\"bb-ig-enc-l\">' + withTxt + vsTxt + '</span><span class=\"bb-ig-enc-r\">' + lastTxt + ' <span>\u25BE</span></span>';\n" +
            "      btn.onclick = (ev) => { ev.preventDefault(); ev.stopPropagation(); openInGameEncounterPop(btn, r, e.info.rawReg); };\n" +
            "      if (!existing) e.card.append(btn);\n" +
            "    }\n" +
            "  };\n" +
            "  window.__bbEncountersHelpers = {\n" +
            "    getTopDuo: (profileKey) => {\n" +
            "      const k = String(profileKey || '').toLowerCase();\n" +
            "      if (!k) return null;\n" +
            "      const b = encGetBucket(k);\n" +
            "      if (Object.keys(b.matches).length === 0) {\n" +
            "        if (!b.loadedLocal) { b.loadedLocal = true; sendAction('loadEncounters', k); }\n" +
            "        return null;\n" +
            "      }\n" +
            "      const agg = encAggregate(b.matches, 'ALL');\n" +
            "      const top = agg.list.filter(r => r.wG >= 2).sort((a, x) => x.wG - a.wG || (x.wW / x.wG) - (a.wW / a.wG))[0] || null;\n" +
            "      if (!top) return null;\n" +
            "      return {\n" +
            "        name: top.n, tag: top.tag || '', games: top.wG, wins: top.wW, losses: top.wG - top.wW,\n" +
            "        wr: Math.round((top.wW / top.wG) * 100), champs: top.champArr.slice(0, 3).map(c => c.c)\n" +
            "      };\n" +
            "    },\n" +
            "    getMatchUpdates: (summonerHint, debrief) => {\n" +
            "      if (!debrief || !Array.isArray(debrief.participants) || !debrief.participants.length) return [];\n" +
            "      const norm = (s) => String(s || '').toLowerCase().replace(/\\s+/g, '');\n" +
            "      const hint = norm(summonerHint);\n" +
            "      const keys = Object.keys(encStore);\n" +
            "      let myKey = '', bestCnt = 0;\n" +
            "      if (hint) {\n" +
            "        for (const k of keys) {\n" +
            "          const c = Object.keys(encStore[k].matches).length;\n" +
            "          if (!c) continue;\n" +
            "          const tail = norm(k.includes('/') ? k.slice(k.indexOf('/') + 1) : k);\n" +
            "          if (tail === hint && c > bestCnt) { bestCnt = c; myKey = k; }\n" +
            "        }\n" +
            "        if (!myKey) {\n" +
            "          const hn = hint.split('#')[0];\n" +
            "          for (const k of keys) {\n" +
            "            const c = Object.keys(encStore[k].matches).length;\n" +
            "            if (!c) continue;\n" +
            "            const tail = norm(k.includes('/') ? k.slice(k.indexOf('/') + 1) : k);\n" +
            "            if (tail.split('#')[0] === hn && c > bestCnt) { bestCnt = c; myKey = k; }\n" +
            "          }\n" +
            "        }\n" +
            "      }\n" +
            "      if (!myKey) {\n" +
            "        for (const k of keys) {\n" +
            "          const c = Object.keys(encStore[k].matches).length;\n" +
            "          if (c > bestCnt) { bestCnt = c; myKey = k; }\n" +
            "        }\n" +
            "      }\n" +
            "      if (!myKey) {\n" +
            "        if (!encAllLoaded) { encAllLoaded = true; sendAction('loadAllEncounters', ''); }\n" +
            "        return [];\n" +
            "      }\n" +
            "      const b = encStore[myKey];\n" +
            "      const idx = encGetIndex(myKey);\n" +
            "      if (!idx) return [];\n" +
            "      const myTail = norm(myKey.includes('/') ? myKey.slice(myKey.indexOf('/') + 1) : myKey);\n" +
            "      const myName = myTail.split('#')[0];\n" +
            "      const gid = debrief.gameId != null ? String(debrief.gameId).trim() : '';\n" +
            "      let alreadyStored = false;\n" +
            "      if (gid) {\n" +
            "        const suf = '_' + gid;\n" +
            "        for (const mk of Object.keys(b.matches)) {\n" +
            "          if (mk === gid || mk.endsWith(suf)) { alreadyStored = true; break; }\n" +
            "        }\n" +
            "      }\n" +
            "      const canIncrement = !alreadyStored && !debrief.fallback && typeof debrief.win === 'boolean';\n" +
            "      const win = debrief.win === true;\n" +
            "      const out = [];\n" +
            "      const seen = Object.create(null);\n" +
            "      for (const p of debrief.participants) {\n" +
            "        if (!p) continue;\n" +
            "        const pName = String(p.name || '').trim();\n" +
            "        const pTag = String(p.tag || '').trim();\n" +
            "        if (!pName) continue;\n" +
            "        const pNorm = norm(pTag ? (pName + '#' + pTag) : pName);\n" +
            "        if (pNorm === myTail || (hint && pNorm === hint) || (!pTag && pNorm === myName)) continue;\n" +
            "        const fk = (pName + '#' + pTag).toLowerCase();\n" +
            "        const nk = pName.toLowerCase();\n" +
            "        const rec = (pTag && idx.byFull[fk]) || idx.byName[nk] || null;\n" +
            "        const dk = rec ? (rec.n + '#' + rec.tag).toLowerCase() : fk;\n" +
            "        if (seen[dk]) continue;\n" +
            "        seen[dk] = true;\n" +
            "        let withW = rec ? rec.wW : 0;\n" +
            "        let withL = rec ? (rec.wG - rec.wW) : 0;\n" +
            "        let againstW = rec ? rec.vW : 0;\n" +
            "        let againstL = rec ? (rec.vG - rec.vW) : 0;\n" +
            "        const same = Boolean(p.sameTeam);\n" +
            "        if (canIncrement) {\n" +
            "          if (same) { if (win) withW++; else withL++; }\n" +
            "          else { if (win) againstW++; else againstL++; }\n" +
            "        }\n" +
            "        const totalG = withW + withL + againstW + againstL;\n" +
            "        if (totalG >= 2) {\n" +
            "          out.push({\n" +
            "            name: (rec && rec.n) || pName, tag: (rec && rec.tag) || pTag,\n" +
            "            sameTeam: same, withW, withL, againstW, againstL, totalG\n" +
            "          });\n" +
            "        }\n" +
            "      }\n" +
            "      return out.sort((a, x) => x.totalG - a.totalG || (x.withW + x.withL) - (a.withW + a.withL)).slice(0, 3);\n" +
            "    }\n" +
            "  };\n";
    }
}
