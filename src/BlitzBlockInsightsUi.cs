internal static class BlitzBlockInsightsUi
{
    internal static string Css()
    {
        return
            /* Profile Insights tab (1C Hero Side Split + 2A Win/Loss Levers + 3A Role Strip & Top-10 Table + 4A Split Matchups + 5B Session Ladder + 6A Recent Form & Time + Playstyle Radar/Econ) */
            "#bb-ins-panel {\n" +
            "  margin-top: 14px; display: flex; flex-direction: column; gap: 12px;\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 12.5px/1.45 \"Segoe UI\", Inter, system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "}\n" +
            "#bb-ins-panel * { box-sizing: border-box; }\n" +
            "#bb-ins-panel button:focus-visible, #bb-ins-panel select:focus-visible, #bb-ins-panel tr.clickable:focus-visible {\n" +
            "  outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: 2px;\n" +
            "}\n" +
            ".bb-ins-subnav {\n" +
            "  display: inline-flex; align-items: center; gap: 4px; padding: 3px; align-self: flex-start; flex-wrap: wrap;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); border-radius: 9px;\n" +
            "}\n" +
            ".bb-ins-subnav button {\n" +
            "  border: 0; background: transparent; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "  padding: 5px 11px; border-radius: 6px; font: 600 11.5px \"Segoe UI\", sans-serif; cursor: pointer;\n" +
            "  display: inline-flex; align-items: center; gap: 6px; transition: background 110ms ease, color 110ms ease;\n" +
            "}\n" +
            ".bb-ins-subnav button:hover { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-ins-subnav button.active {\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-ins-hero { display: grid; grid-template-columns: 1.7fr 1fr 1fr 1fr; gap: 10px; }\n" +
            "@media (max-width: 960px) { .bb-ins-hero { grid-template-columns: 1fr 1fr; } .bb-ins-hero-banner { grid-column: 1 / -1; } }\n" +
            "@media (max-width: 600px) { .bb-ins-hero { grid-template-columns: 1fr; } }\n" +
            ".bb-ins-hero-banner {\n" +
            "  background: linear-gradient(135deg, hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14), hsla(var(--shade7-hsl, 256deg 36% 12%) / 1));\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.32);\n" +
            "  border-radius: 11px; padding: 12px 14px; display: flex; flex-direction: column; justify-content: center; gap: 4px; min-width: 0;\n" +
            "}\n" +
            ".bb-ins-card {\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 11px; padding: 12px 14px; min-width: 0;\n" +
            "}\n" +
            ".bb-ins-inset {\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  border-radius: 9px; padding: 9px 11px; min-width: 0;\n" +
            "}\n" +
            ".bb-ins-sec {\n" +
            "  font-size: 10px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em;\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); margin: 0 0 8px;\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; flex-wrap: wrap;\n" +
            "}\n" +
            ".bb-ins-accent { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-enc-amber { color: #f59e0b; }\n" +
            ".bb-ins-2col { display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); gap: 12px; align-items: start; }\n" +
            ".bb-ins-2col-wide { display: grid; grid-template-columns: 1.08fr 1.28fr; gap: 12px; align-items: start; }\n" +
            "@media (max-width: 900px) { .bb-ins-2col, .bb-ins-2col-wide { grid-template-columns: 1fr; } }\n" +
            ".bb-ins-obj-grid { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 8px; }\n" +
            "@media (max-width: 680px) { .bb-ins-obj-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }\n" +
            ".bb-ins-vchart {\n" +
            "  display: grid; grid-template-columns: repeat(4, 1fr); gap: 10px; align-items: end;\n" +
            "  height: 158px; padding: 14px 6px 4px; position: relative;\n" +
            "}\n" +
            ".bb-ins-vline {\n" +
            "  position: absolute; left: 0; right: 0; bottom: 52%;\n" +
            "  border-top: 1px dashed hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9); pointer-events: none;\n" +
            "}\n" +
            ".bb-ins-vline span { position: absolute; right: 2px; top: -15px; font-size: 9.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-ins-vcol { display: flex; flex-direction: column; align-items: center; height: 100%; justify-content: flex-end; gap: 4px; }\n" +
            ".bb-ins-vbar-wrap { width: 100%; max-width: 44px; flex: 1; display: flex; align-items: flex-end; }\n" +
            ".bb-ins-vbar { width: 100%; border-radius: 6px 6px 2px 2px; background: linear-gradient(180deg, #4ade80, rgba(74, 222, 128, 0.32)); min-height: 6px; }\n" +
            ".bb-ins-vbar.bad { background: linear-gradient(180deg, #fb7185, rgba(251, 113, 133, 0.32)); }\n" +
            ".bb-ins-vbar.mid { background: linear-gradient(180deg, #38bdf8, rgba(56, 189, 248, 0.32)); }\n" +
            ".bb-ins-vbar.empty { background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.65); min-height: 4px; }\n" +
            ".bb-ins-track { height: 6px; width: 100%; border-radius: 999px; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.75); overflow: hidden; margin-top: 5px; }\n" +
            ".bb-ins-fill { height: 100%; border-radius: 999px; background: #4ade80; }\n" +
            ".bb-ins-fill.bad { background: #fb7185; } .bb-ins-fill.mid { background: #38bdf8; }\n" +
            ".bb-ins-fill.accent { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-ins-pill {\n" +
            "  display: inline-flex; align-items: center; gap: 4px; padding: 2px 7px; border-radius: 5px;\n" +
            "  font-size: 10px; font-weight: 700;\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            ".bb-ins-pill.good { background: rgba(74, 222, 128, 0.15); color: #4ade80; }\n" +
            ".bb-ins-pill.bad { background: rgba(251, 113, 133, 0.15); color: #fb7185; }\n" +
            ".bb-ins-pill.mid { background: rgba(56, 189, 248, 0.15); color: #38bdf8; }\n" +
            ".bb-ins-pill.amber { background: rgba(245, 158, 11, 0.16); color: #f59e0b; }\n" +
            ".bb-ins-foot-row { display: flex; justify-content: space-between; gap: 8px; flex-wrap: wrap; margin-top: 10px; padding-top: 8px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.7); font-size: 11px; }\n" +
            ".bb-btn-sec {\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  border-radius: 7px; padding: 4px 9px; font: 600 11px \"Segoe UI\", sans-serif; cursor: pointer;\n" +
            "  display: inline-flex; align-items: center; gap: 4px;\n" +
            "  transition: border-color 110ms ease, background 110ms ease;\n" +
            "}\n" +
            ".bb-btn-sec:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.85); }\n" +
            ".bb-btn-sec.active {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16);\n" +
            "  color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "}\n" +
            /* Champion Portrait with Monogram Fallback */
            ".bb-champ-ava {\n" +
            "  position: relative; width: 26px; height: 26px; border-radius: 7px; overflow: hidden; flex-shrink: 0;\n" +
            "  display: inline-grid; place-items: center;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.9);\n" +
            "  color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1);\n" +
            "  font: 800 10px/1 \"Segoe UI\", sans-serif; letter-spacing: 0.02em;\n" +
            "}\n" +
            ".bb-champ-ava::before { content: attr(data-mono); }\n" +
            ".bb-champ-ava img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; display: block; }\n" +
            ".bb-champ-ava.sm { width: 20px; height: 20px; border-radius: 5px; font-size: 8.5px; }\n" +
            /* 1C: Hero Ribbon Side Split */
            ".bb-hero-split-btns { display: grid; grid-template-columns: 1fr 1fr; gap: 6px; margin-top: 5px; }\n" +
            ".bb-hero-split-btn {\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border-radius: 7px; padding: 4px 6px; cursor: pointer; text-align: left; color: inherit;\n" +
            "  transition: border-color 110ms ease, background 110ms ease;\n" +
            "}\n" +
            ".bb-hero-split-btn:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.75); }\n" +
            ".bb-hero-split-btn.blue.active { border-color: #38bdf8; background: rgba(56, 189, 248, 0.14); }\n" +
            ".bb-hero-split-btn.red.active { border-color: #fb7185; background: rgba(251, 113, 133, 0.14); }\n" +
            /* 2A: Win vs Loss Levers */
            ".bb-lever-row {\n" +
            "  display: grid; grid-template-columns: 140px minmax(0, 1fr) 74px; gap: 10px; align-items: center;\n" +
            "  padding: 7px 0; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.55);\n" +
            "}\n" +
            ".bb-lever-row:first-child { border-top: 0; padding-top: 0; }\n" +
            "@media (max-width: 600px) { .bb-lever-row { grid-template-columns: 1fr auto; gap: 6px; } .bb-lever-bars { grid-column: 1 / -1; } }\n" +
            ".bb-lever-bars { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; align-items: center; }\n" +
            ".bb-lever-side { display: flex; flex-direction: column; gap: 3px; }\n" +
            ".bb-lever-side-lbl { display: flex; justify-content: space-between; font-size: 10.5px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-lever-side-lbl strong:not(.bb-enc-good):not(.bb-enc-bad) { color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-delta-pill {\n" +
            "  display: inline-flex; align-items: center; justify-content: center; gap: 3px;\n" +
            "  padding: 2px 7px; border-radius: 6px; font-size: 11px; font-weight: 800; white-space: nowrap;\n" +
            "}\n" +
            ".bb-delta-pill.pos { background: rgba(74, 222, 128, 0.14); color: #4ade80; }\n" +
            ".bb-delta-pill.neg { background: rgba(251, 113, 133, 0.14); color: #fb7185; }\n" +
            ".bb-delta-pill.neu { background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.8); color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); }\n" +
            /* 3A: Role Breakdown & Top 10 Champions Table */
            ".bb-role-bar {\n" +
            "  display: flex; height: 9px; width: 100%; border-radius: 999px; overflow: hidden;\n" +
            "  gap: 2px; background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1); margin-bottom: 10px;\n" +
            "}\n" +
            ".bb-role-grid { display: grid; grid-template-columns: repeat(6, minmax(0, 1fr)); gap: 6px; }\n" +
            "@media (max-width: 900px) { .bb-role-grid { grid-template-columns: repeat(3, minmax(0, 1fr)); } }\n" +
            "@media (max-width: 600px) { .bb-role-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }\n" +
            ".bb-role-tile {\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border-radius: 8px; padding: 7px 8px; cursor: pointer; text-align: left; color: inherit;\n" +
            "  transition: border-color 110ms ease, background 110ms ease;\n" +
            "}\n" +
            ".bb-role-tile:hover { border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.75); }\n" +
            ".bb-role-tile.active {\n" +
            "  border-color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1);\n" +
            "  background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.14);\n" +
            "}\n" +
            ".bb-tbl-wrap { width: 100%; overflow-x: auto; }\n" +
            ".bb-tbl { width: 100%; border-collapse: collapse; font-size: 11.5px; font-variant-numeric: tabular-nums; }\n" +
            ".bb-tbl th {\n" +
            "  text-align: left; font-size: 10px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em;\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); padding: 6px 8px;\n" +
            "  border-bottom: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.9); white-space: nowrap;\n" +
            "}\n" +
            ".bb-tbl td {\n" +
            "  padding: 7px 8px; border-bottom: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.55);\n" +
            "  vertical-align: middle; white-space: nowrap;\n" +
            "}\n" +
            ".bb-tbl tr:last-child td { border-bottom: 0; }\n" +
            ".bb-tbl tr.clickable { cursor: pointer; transition: background 110ms ease; }\n" +
            ".bb-tbl tr.clickable:hover { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.06); }\n" +
            ".bb-tbl tr.expanded { background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.09); }\n" +
            ".bb-tbl .num { text-align: right; }\n" +
            ".bb-champ-expand { background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 0.96); padding: 9px 11px !important; }\n" +
            ".bb-mu-inline-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(170px, 1fr)); gap: 7px; margin-top: 6px; }\n" +
            ".bb-mu-inline-item {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 7px; padding: 6px 8px; border-radius: 7px;\n" +
            "  background: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.85);\n" +
            "}\n" +
            /* 4A: Split Free LP vs Nemesis Matchups */
            ".bb-backfill-bar {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; flex-wrap: wrap;\n" +
            "  padding: 7px 10px; border-radius: 8px; margin-bottom: 10px;\n" +
            "  background: rgba(245, 158, 11, 0.1); border: 1px solid rgba(245, 158, 11, 0.34);\n" +
            "  font-size: 11px; color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "}\n" +
            ".bb-backfill-bar.complete {\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border-color: hsla(var(--shade5-hsl, 258deg 28% 22%) / 1);\n" +
            "  color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1);\n" +
            "}\n" +
            ".bb-mu-row {\n" +
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px; padding: 7px 9px; border-radius: 8px;\n" +
            "  background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1);\n" +
            "  border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.9);\n" +
            "}\n" +
            ".bb-mu-row.best { border-left: 3px solid #4ade80; }\n" +
            ".bb-mu-row.worst { border-left: 3px solid #fb7185; }\n" +
            /* 5B: Horizontal Session Ladder */
            ".bb-ladder-row { display: grid; grid-template-columns: 74px minmax(0, 1fr) minmax(132px, auto); gap: 10px; align-items: center; padding: 6px 0; }\n" +
            "@media (max-width: 600px) { .bb-ladder-row { grid-template-columns: 64px minmax(0, 1fr) minmax(114px, auto); gap: 7px; } }\n" +
            /* 6A: Recent 20 Form Ribbon */
            ".bb-form-ribbon { display: grid; grid-template-columns: repeat(20, minmax(0, 1fr)); gap: 3px; }\n" +
            "@media (max-width: 600px) { .bb-form-ribbon { grid-template-columns: repeat(10, minmax(0, 1fr)); } }\n" +
            ".bb-form-pip {\n" +
            "  border: 0; border-radius: 5px; height: 24px; cursor: pointer;\n" +
            "  font: 800 10px/1 \"Segoe UI\", sans-serif; display: grid; place-items: center;\n" +
            "  transition: transform 100ms ease, filter 100ms ease;\n" +
            "}\n" +
            ".bb-form-pip.w { background: rgba(74, 222, 128, 0.2); color: #4ade80; border: 1px solid rgba(74, 222, 128, 0.45); }\n" +
            ".bb-form-pip.l { background: rgba(251, 113, 133, 0.18); color: #fb7185; border: 1px solid rgba(251, 113, 133, 0.42); }\n" +
            ".bb-form-pip.active, .bb-form-pip:hover { transform: translateY(-1px); filter: brightness(1.18); }\n" +
            /* Playstyle Tab: Radar, Popover, Pings & Telemetry */
            ".bb-ins-dna-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px 16px; }\n" +
            "@media (max-width: 720px) { .bb-ins-dna-grid { grid-template-columns: 1fr; } }\n" +
            ".bb-ins-met { display: flex; flex-direction: column; gap: 4px; padding: 8px 10px; border-radius: 9px; background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1); border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); }\n" +
            ".bb-ins-met-head { display: flex; align-items: baseline; justify-content: space-between; gap: 8px; flex-wrap: wrap; }\n" +
            ".bb-ins-ping-row { display: grid; grid-template-columns: 118px minmax(0, 1fr) 52px; gap: 8px; align-items: center; padding: 5px 0; }\n" +
            ".bb-ins-radar-wrap { position: relative; width: 100%; display: flex; flex-direction: column; align-items: center; padding: 2px 0 4px; }\n" +
            ".bb-ins-radar-svg { width: 100%; max-width: 360px; height: auto; display: block; overflow: visible; }\n" +
            ".bb-ins-rspoke { stroke: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.55); stroke-width: 1; transition: stroke 140ms ease, stroke-width 140ms ease; }\n" +
            ".bb-ins-rspoke.active { stroke: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.72); stroke-width: 1.5; }\n" +
            ".bb-ins-rnode { cursor: pointer; outline: none; }\n" +
            ".bb-ins-rnode-halo { fill: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.24); opacity: 0; transform-box: fill-box; transform-origin: center; transform: scale(0.6); transition: opacity 140ms ease, transform 160ms cubic-bezier(0.16, 1, 0.3, 1); }\n" +
            ".bb-ins-rnode.active .bb-ins-rnode-halo, .bb-ins-rnode:focus-visible .bb-ins-rnode-halo { opacity: 1; transform: scale(1); }\n" +
            ".bb-ins-rnode-dot { fill: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); stroke: hsla(var(--shade7-hsl, 256deg 36% 12%) / 1); stroke-width: 2; transition: fill 140ms ease, stroke 140ms ease; }\n" +
            ".bb-ins-rnode.na .bb-ins-rnode-dot { fill: hsla(var(--shade2-hsl, 260deg 16% 62%) / 0.85); }\n" +
            ".bb-ins-rnode:focus-visible .bb-ins-rnode-dot { stroke: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); stroke-width: 2.5; }\n" +
            ".bb-ins-rlabel { cursor: pointer; outline: none; }\n" +
            ".bb-ins-rlabel:focus-visible { outline: 2px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 1); outline-offset: 3px; }\n" +
            ".bb-ins-rlabel-name { font: 700 9.5px \"Segoe UI\", Inter, system-ui, sans-serif; letter-spacing: 0.06em; text-transform: uppercase; fill: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); transition: fill 140ms ease; }\n" +
            ".bb-ins-rlabel-num { font: 800 13.5px \"Segoe UI\", Inter, system-ui, sans-serif; font-variant-numeric: tabular-nums; fill: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); transition: fill 140ms ease; }\n" +
            ".bb-ins-rlabel-num.hi { fill: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-ins-rlabel-num.na { fill: hsla(var(--shade2-hsl, 260deg 16% 62%) / 0.85); font-size: 11.5px; font-weight: 700; }\n" +
            ".bb-ins-rlabel-den { font: 600 9.5px \"Segoe UI\", Inter, system-ui, sans-serif; fill: hsla(var(--shade2-hsl, 260deg 16% 62%) / 0.72); }\n" +
            ".bb-ins-rlabel.active .bb-ins-rlabel-name, .bb-ins-rlabel:focus-visible .bb-ins-rlabel-name { fill: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); }\n" +
            ".bb-ins-rlabel.active .bb-ins-rlabel-num, .bb-ins-rlabel:focus-visible .bb-ins-rlabel-num { fill: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            "#bb-ins-rpop {\n" +
            "  position: fixed; z-index: 2147483640; width: 244px; max-width: calc(100vw - 20px); pointer-events: none;\n" +
            "  background: hsla(var(--shade6-hsl, 256deg 35% 15%) / 0.99); backdrop-filter: blur(8px);\n" +
            "  border: 1px solid hsla(var(--primary-hsl, 266deg 100% 79%) / 0.36);\n" +
            "  border-radius: 10px; padding: 10px 12px; box-shadow: 0 14px 36px rgba(0, 0, 0, 0.72);\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 12px/1.4 \"Segoe UI\", Inter, system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "  opacity: 0; visibility: hidden; transform: translateY(4px);\n" +
            "  transition: opacity 130ms ease, transform 140ms cubic-bezier(0.16, 1, 0.3, 1), visibility 130ms ease;\n" +
            "}\n" +
            "#bb-ins-rpop.open { opacity: 1; visibility: visible; transform: translateY(0); }\n" +
            ".bb-ins-rpop-head { display: flex; align-items: center; justify-content: space-between; gap: 8px; }\n" +
            ".bb-ins-rpop-title { display: flex; align-items: center; gap: 6px; font-size: 12px; font-weight: 700; min-width: 0; }\n" +
            ".bb-ins-rpop-tier { font-size: 9.5px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em; padding: 1px 6px; border-radius: 999px; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16); color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-ins-rpop-tier.good { background: rgba(74, 222, 128, 0.16); color: #4ade80; }\n" +
            ".bb-ins-rpop-tier.mid { background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.85); color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 1); }\n" +
            ".bb-ins-rpop-tier.low { background: rgba(251, 113, 133, 0.16); color: #fb7185; }\n" +
            ".bb-ins-rpop-score { font-size: 15px; font-weight: 800; color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); white-space: nowrap; }\n" +
            ".bb-ins-rpop-score span { font-size: 10px; font-weight: 600; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 0.85); }\n" +
            ".bb-ins-rpop-bar { height: 3px; width: 100%; border-radius: 999px; background: hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.85); overflow: hidden; margin: 7px 0 8px; }\n" +
            ".bb-ins-rpop-bar > i { display: block; height: 100%; border-radius: 999px; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-ins-rpop-rows { display: flex; flex-direction: column; }\n" +
            ".bb-ins-rpop-row { display: flex; align-items: baseline; justify-content: space-between; gap: 10px; padding: 4px 0; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.55); font-size: 11px; }\n" +
            ".bb-ins-rpop-row:first-child { border-top: 0; padding-top: 0; }\n" +
            ".bb-ins-rpop-k { color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); }\n" +
            ".bb-ins-rpop-v { font-weight: 700; color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1); text-align: right; }\n" +
            ".bb-ins-rpop-sub { font-weight: 500; font-size: 10px; color: hsla(var(--shade2-hsl, 260deg 16% 62%) / 1); margin-left: 4px; }\n" +
            ".bb-ins-rpop-note { margin-top: 7px; padding-top: 6px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.65); font-size: 10.5px; color: hsla(var(--shade1-hsl, 260deg 20% 74%) / 0.92); line-height: 1.35; }\n" +
            "@media (prefers-reduced-motion: reduce) {\n" +
            "  .bb-ins-subnav button, .bb-btn-sec, .bb-hero-split-btn, .bb-role-tile, .bb-form-pip, .bb-tbl tr.clickable,\n" +
            "  .bb-ins-rspoke, .bb-ins-rnode-halo, .bb-ins-rnode-dot, .bb-ins-rlabel-name, .bb-ins-rlabel-num, #bb-ins-rpop { transition: none !important; }\n" +
            "  .bb-form-pip:hover, .bb-form-pip.active { transform: none !important; }\n" +
            "}\n";
    }

    internal static string Script()
    {
        return
            "  // --- Profile Insights Tab (1C · 2A · 3A · 4A · 5B · 6A + Playstyle Radar/Econ) ---\n" +
            "  const insStore = Object.create(null);\n" +
            "  const insUi = { active: false, profileKey: '', sub: 'win', queue: 'ALL', side: 'ALL', win: 'ALL', role: 'ALL', champ: 'ALL', champSort: 'games', expandedChamp: '', selectedFormIdx: 0, lastPath: '' };\n" +
            "  const insGetBucket = (key) => {\n" +
            "    if (!insStore[key]) insStore[key] = { matches: Object.create(null), loadedLocal: false, localReady: false, scanned: false, scanning: false, done: 0, total: 0, err: '' };\n" +
            "    return insStore[key];\n" +
            "  };\n" +
            "  const insChampAva = (c, sz) => {\n" +
            "    const mono = esc(String(c || '?').replace(/[^A-Za-z0-9]/g, '').slice(0, 2).toUpperCase() || '?');\n" +
            "    return '<span class=\"bb-champ-ava' + (sz ? ' ' + sz : '') + '\" data-mono=\"' + mono + '\"><img src=\"' + ENC_CDN_CHAMP(c) + '\" alt=\"\" onerror=\"this.remove()\" /></span>';\n" +
            "  };\n" +
            "  const insNeedsBackfill = (m) => Boolean(m && !m.rm && (m.cs == null || m.gpm == null || m.opp == null || m.fd == null));\n" +
            "  const insExtractRecord = (matchId, raw, profName, profTag) => {\n" +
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
            "    const durMin = Math.max(1, dur / 60);\n" +
            "    const remake = dur < 240 || Boolean(me.gameEndedInEarlySurrender);\n" +
            "    let teamKills = 0, teamDmg = 0;\n" +
            "    for (const p of info.participants) {\n" +
            "      if (p.teamId === me.teamId) {\n" +
            "        teamKills += Number(p.kills || 0);\n" +
            "        teamDmg += Number(p.totalDamageDealtToChampions || 0);\n" +
            "      }\n" +
            "    }\n" +
            "    const k = Number(me.kills || 0), de = Number(me.deaths || 0), a = Number(me.assists || 0);\n" +
            "    const myTeam = Array.isArray(info.teams) ? info.teams.find(t => t && t.teamId === me.teamId) : null;\n" +
            "    const objs = (myTeam && myTeam.objectives) || {};\n" +
            "    const ch = (me && me.challenges) || {};\n" +
            "    const tdpRaw = typeof ch.teamDamagePercentage === 'number' ? (ch.teamDamagePercentage * 100) : ((Number(me.totalDamageDealtToChampions || 0) / Math.max(1, teamDmg)) * 100);\n" +
            "    const myRole = encNormRole(me.teamPosition || me.individualPosition, qName);\n" +
            "    let opp = '';\n" +
            "    if (myRole === 'TOP' || myRole === 'JGL' || myRole === 'MID' || myRole === 'ADC' || myRole === 'SUP') {\n" +
            "      const enemy = info.participants.find(p => p.teamId !== me.teamId && encNormRole(p.teamPosition || p.individualPosition, qName) === myRole);\n" +
            "      if (enemy) opp = String(enemy.championName || '');\n" +
            "    }\n" +
            "    const rec = {\n" +
            "      id: matchId, t: Number(info.gameCreation || 0), d: dur, q: qId, m: String(info.gameMode || ''), rm: remake,\n" +
            "      c: String(me.championName || 'Unknown'), r: myRole,\n" +
            "      w: Boolean(me.win), k, de, a, kp: Math.min(100, Math.round(((k + a) / Math.max(1, teamKills)) * 100)),\n" +
            "      side: me.teamId === 100 ? 'B' : (me.teamId === 200 ? 'R' : ''),\n" +
            "      cs: Math.round(((Number(me.totalMinionsKilled || 0) + Number(me.neutralMinionsKilled || 0)) / durMin) * 10) / 10,\n" +
            "      gpm: Math.round(Number(me.goldEarned || 0) / durMin),\n" +
            "      opp,\n" +
            "      fd: Boolean(objs.dragon && objs.dragon.first),\n" +
            "      ff: Boolean(me.gameEndedInSurrender),\n" +
            "      fb: Boolean((objs.champion && objs.champion.first) || me.firstBloodKill || me.firstBloodAssist),\n" +
            "      ft: Boolean((objs.tower && objs.tower.first) || me.firstTowerKill),\n" +
            "      bar: Number((objs.baron && objs.baron.kills) || 0),\n" +
            "      drg: Number((objs.dragon && objs.dragon.kills) || 0),\n" +
            "      grb: Number((objs.horde && objs.horde.kills) || 0),\n" +
            "      cb: Boolean(me.win && (ch.hadOpenNexus || Number(ch.maxGoldDeficit || 0) >= 3000)),\n" +
            "      sk: Number(ch.soloKills || 0),\n" +
            "      sd: Number(ch.skillshotsDodged || 0),\n" +
            "      tdp: Math.min(100, Math.round(tdpRaw * 10) / 10),\n" +
            "      cw: Number(me.visionWardsBoughtInGame || ch.controlWardsPlaced || 0),\n" +
            "      wk: Number(me.wardsKilled || 0),\n" +
            "      vs: Number(me.visionScore || 0),\n" +
            "      sc: Number(me.summoner1Casts || 0) + Number(me.summoner2Casts || 0),\n" +
            "      ok: Number(ch.outnumberedKills || 0),\n" +
            "      hp1: Number(ch.survivedSingleDigitHpCount || 0),\n" +
            "      pm: Number(me.enemyMissingPings || 0),\n" +
            "      po: Number(me.onMyWayPings || 0),\n" +
            "      pa: Number(me.assistMePings || 0),\n" +
            "      pd: Number(me.dangerPings || 0) + Number(me.retreatPings || 0),\n" +
            "      pp: Number(me.pushPings || 0) + Number(me.enemyVisionPings || 0) + Number(me.needVisionPings || 0) + Number(me.visionClearedPings || 0)\n" +
            "    };\n" +
            "    if (typeof ch.maxCsAdvantageOnLaneOpponent === 'number' && isFinite(ch.maxCsAdvantageOnLaneOpponent)) {\n" +
            "      rec.csd = Math.round(ch.maxCsAdvantageOnLaneOpponent);\n" +
            "    }\n" +
            "    return rec;\n" +
            "  };\n" +
            "  const insDefaultCount = (b) => {\n" +
            "    if (!b || !b.matches) return null;\n" +
            "    const vals = Object.values(b.matches);\n" +
            "    if (vals.length === 0 && !b.scanned) return null;\n" +
            "    if (b._defCntLen === vals.length && typeof b._defCntVal === 'number') return b._defCntVal;\n" +
            "    let cnt = 0;\n" +
            "    for (const m of vals) { if (m && !m.rm) cnt++; }\n" +
            "    b._defCntLen = vals.length;\n" +
            "    b._defCntVal = cnt;\n" +
            "    return cnt;\n" +
            "  };\n" +
            "  const updateInsightsTabBadge = (prof) => bbUpdateTabBadge('bb-ins-tab-btn', 'bb-ins-tab-count', insDefaultCount(prof ? insStore[prof.encKey] : null), 'g', 'BlitzBlock Insights', 'tracked matches');\n" +
            "  const insStartScan = (prof, force) => bbScanProfileMatches(prof, insGetBucket(prof.encKey), insExtractRecord, 'saveInsights', () => { const cur = parseProfilePath(location.pathname || ''); if (cur && cur.encKey === prof.encKey) updateInsightsTabBadge(cur); if (insUi.active && insUi.profileKey === prof.encKey) renderInsightsPanel(prof); }, force, insNeedsBackfill);\n" +
            "  const insAggregate = (matchesMap) => {\n" +
            "    const all = Object.values(matchesMap || {}).filter(m => m && !m.rm).sort((a, b) => (b.t || 0) - (a.t || 0));\n" +
            "    const qCounts = Object.create(null), rCounts = Object.create(null), cCounts = Object.create(null);\n" +
            "    for (const m of all) {\n" +
            "      const qn = encQueueName(m.q, m.m);\n" +
            "      qCounts[qn] = (qCounts[qn] || 0) + 1;\n" +
            "      const rl = m.r || 'FILL';\n" +
            "      rCounts[rl] = (rCounts[rl] || 0) + 1;\n" +
            "      const cn = m.c || 'Unknown';\n" +
            "      cCounts[cn] = (cCounts[cn] || 0) + 1;\n" +
            "    }\n" +
            "    const queues = Object.entries(qCounts).sort((a, b) => b[1] - a[1]).map(x => x[0]);\n" +
            "    const roles = Object.entries(rCounts).sort((a, b) => b[1] - a[1]);\n" +
            "    const champs = Object.entries(cCounts).sort((a, b) => b[1] - a[1]);\n" +
            "    const applyWin = (arr) => insUi.win === '20' ? arr.slice(0, 20) : (insUi.win === '50' ? arr.slice(0, 50) : arr);\n" +
            "    const winBase = applyWin(all.filter(m => {\n" +
            "      if (insUi.queue !== 'ALL' && encQueueName(m.q, m.m) !== insUi.queue) return false;\n" +
            "      if (insUi.champ !== 'ALL' && (m.c || 'Unknown') !== insUi.champ) return false;\n" +
            "      return true;\n" +
            "    }));\n" +
            "    const sideBase = insUi.role === 'ALL' ? winBase : winBase.filter(m => (m.r || 'FILL') === insUi.role);\n" +
            "    const sideSplit = { blue: { w: 0, g: 0 }, red: { w: 0, g: 0 } };\n" +
            "    for (const m of sideBase) {\n" +
            "      if (m.side === 'B') { sideSplit.blue.g++; if (m.w) sideSplit.blue.w++; }\n" +
            "      else if (m.side === 'R') { sideSplit.red.g++; if (m.w) sideSplit.red.w++; }\n" +
            "    }\n" +
            "    const roleBase = insUi.side === 'ALL' ? winBase : winBase.filter(m => m.side === insUi.side);\n" +
            "    const roleMap = Object.create(null);\n" +
            "    for (const m of roleBase) {\n" +
            "      const rl = m.r || 'FILL';\n" +
            "      if (!roleMap[rl]) roleMap[rl] = { id: rl, g: 0, w: 0, k: 0, d: 0, a: 0 };\n" +
            "      const o = roleMap[rl];\n" +
            "      o.g++; if (m.w) o.w++;\n" +
            "      o.k += Number(m.k || 0); o.d += Number(m.de || 0); o.a += Number(m.a || 0);\n" +
            "    }\n" +
            "    const roleStats = Object.values(roleMap).map(o => Object.assign(o, { kda: ((o.k + o.a) / Math.max(1, o.d)).toFixed(2) })).sort((a, b) => b.g - a.g || b.w - a.w);\n" +
            "    const list = insUi.side === 'ALL' ? sideBase : sideBase.filter(m => m.side === insUi.side);\n" +
            "    const total = list.length;\n" +
            "    let wins = 0, durSum = 0, insN = 0, insWins = 0, insLosses = 0, srN = 0, covCount = 0, fdCov = 0;\n" +
            "    const durs = [\n" +
            "      { label: '<20m', w: 0, g: 0 },\n" +
            "      { label: '20\u201330m', w: 0, g: 0 },\n" +
            "      { label: '30\u201340m', w: 0, g: 0 },\n" +
            "      { label: '40m+', w: 0, g: 0 }\n" +
            "    ];\n" +
            "    const objs = {\n" +
            "      bar: { name: 'Baron Taken', w: 0, g: 0 },\n" +
            "      drg: { name: 'Dragon Soul', w: 0, g: 0 },\n" +
            "      ft: { name: 'First Tower', w: 0, g: 0 },\n" +
            "      fb: { name: 'First Blood', w: 0, g: 0 },\n" +
            "      grb: { name: 'Voidgrubs (4+)', w: 0, g: 0 },\n" +
            "      fd: { name: 'First Dragon', w: 0, g: 0 }\n" +
            "    };\n" +
            "    let teamFf = 0, enemyFf = 0, comebacks = 0;\n" +
            "    const tel = {\n" +
            "      sk: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      sd: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      tdp: { sum: 0, wSum: 0, lSum: 0, best: 0, bestC: '' },\n" +
            "      cs: { sum: 0, wSum: 0, lSum: 0, n: 0, wN: 0, lN: 0, best: 0, bestC: '' },\n" +
            "      gpm: { sum: 0, wSum: 0, lSum: 0, n: 0, wN: 0, lN: 0, best: 0, bestC: '' },\n" +
            "      cw: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      wk: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      sc: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      vs: { sum: 0, wSum: 0, lSum: 0 }, srCw: 0, srWk: 0, srVs: 0, srVsW: 0, srVsL: 0, srW: 0, srL: 0,\n" +
            "      dSum: 0, dWSum: 0, dLSum: 0, kSum: 0, aSum: 0, zeroD: 0, kpSum: 0, kpWSum: 0, kpLSum: 0, durWSum: 0, durLSum: 0,\n" +
            "      ok: 0, hp1: 0, pm: 0, po: 0, pa: 0, pd: 0, pp: 0\n" +
            "    };\n" +
            "    const champMap = Object.create(null);\n" +
            "    const oppMap = Object.create(null);\n" +
            "    const tod = [\n" +
            "      { lbl: 'Morning', hrs: '06\u201312', w: 0, g: 0 },\n" +
            "      { lbl: 'Afternoon', hrs: '12\u201318', w: 0, g: 0 },\n" +
            "      { lbl: 'Evening', hrs: '18\u201324', w: 0, g: 0 },\n" +
            "      { lbl: 'Late Night', hrs: '00\u201306', w: 0, g: 0 }\n" +
            "    ];\n" +
            "    const wk = { wd: { w: 0, g: 0 }, we: { w: 0, g: 0 } };\n" +
            "    for (const m of list) {\n" +
            "      const w = Boolean(m.w);\n" +
            "      const qn = encQueueName(m.q, m.m);\n" +
            "      const isSr = qn !== 'ARAM' && qn !== 'Arena';\n" +
            "      if (w) wins++;\n" +
            "      const dm = (m.d || 0) / 60;\n" +
            "      durSum += dm;\n" +
            "      if (w) tel.durWSum += dm; else tel.durLSum += dm;\n" +
            "      const di = dm < 20 ? 0 : (dm < 30 ? 1 : (dm < 40 ? 2 : 3));\n" +
            "      durs[di].g++; if (w) durs[di].w++;\n" +
            "      const mK = Number(m.k || 0), mDe = Number(m.de || 0), mA = Number(m.a || 0), mKp = Number(m.kp || 0), mVs = Number(m.vs || 0);\n" +
            "      tel.dSum += mDe; tel.kSum += mK; tel.aSum += mA; tel.kpSum += mKp;\n" +
            "      if (w) { tel.dWSum += mDe; tel.kpWSum += mKp; tel.vs.wSum += mVs; } else { tel.dLSum += mDe; tel.kpLSum += mKp; tel.vs.lSum += mVs; }\n" +
            "      if (mDe === 0) tel.zeroD++;\n" +
            "      insN++;\n" +
            "      if (m.cs != null && m.gpm != null && m.opp != null && m.fd != null) covCount++;\n" +
            "      if (m.fd != null) fdCov++;\n" +
            "      if (isSr) { srN++; tel.srCw += Number(m.cw || 0); tel.srWk += Number(m.wk || 0); tel.srVs += mVs; if (w) { tel.srW++; tel.srVsW += mVs; } else { tel.srL++; tel.srVsL += mVs; } }\n" +
            "      if (w) insWins++; else insLosses++;\n" +
            "      if (m.ft) { objs.ft.g++; if (w) objs.ft.w++; }\n" +
            "      if (Number(m.bar || 0) > 0) { objs.bar.g++; if (w) objs.bar.w++; }\n" +
            "      if (Number(m.drg || 0) >= 4) { objs.drg.g++; if (w) objs.drg.w++; }\n" +
            "      if (m.fb) { objs.fb.g++; if (w) objs.fb.w++; }\n" +
            "      if (Number(m.grb || 0) >= 4) { objs.grb.g++; if (w) objs.grb.w++; }\n" +
            "      if (m.fd === true) { objs.fd.g++; if (w) objs.fd.w++; }\n" +
            "      if (m.ff) { if (w) enemyFf++; else teamFf++; }\n" +
            "      if (m.cb) comebacks++;\n" +
            "      const addTel = (k, v) => {\n" +
            "        const n = Number(v || 0);\n" +
            "        tel[k].sum += n; if (w) tel[k].wSum += n; else tel[k].lSum += n;\n" +
            "        if (n > tel[k].best) { tel[k].best = n; if (k === 'tdp') tel[k].bestC = m.c || ''; }\n" +
            "      };\n" +
            "      addTel('sk', m.sk); addTel('sd', m.sd); addTel('tdp', m.tdp); addTel('cw', m.cw); addTel('wk', m.wk); addTel('sc', m.sc);\n" +
            "      if (typeof m.cs === 'number' && isFinite(m.cs)) {\n" +
            "        tel.cs.sum += m.cs; tel.cs.n++; if (w) { tel.cs.wSum += m.cs; tel.cs.wN++; } else { tel.cs.lSum += m.cs; tel.cs.lN++; }\n" +
            "        if (m.cs > tel.cs.best) { tel.cs.best = m.cs; tel.cs.bestC = m.c || ''; }\n" +
            "      }\n" +
            "      if (typeof m.gpm === 'number' && isFinite(m.gpm)) {\n" +
            "        tel.gpm.sum += m.gpm; tel.gpm.n++; if (w) { tel.gpm.wSum += m.gpm; tel.gpm.wN++; } else { tel.gpm.lSum += m.gpm; tel.gpm.lN++; }\n" +
            "        if (m.gpm > tel.gpm.best) { tel.gpm.best = m.gpm; tel.gpm.bestC = m.c || ''; }\n" +
            "      }\n" +
            "      tel.vs.sum += mVs;\n" +
            "      tel.ok += Number(m.ok || 0); tel.hp1 += Number(m.hp1 || 0);\n" +
            "      tel.pm += Number(m.pm || 0); tel.po += Number(m.po || 0); tel.pa += Number(m.pa || 0); tel.pd += Number(m.pd || 0); tel.pp += Number(m.pp || 0);\n" +
            "      const cn = m.c || 'Unknown', rl = m.r || 'FILL';\n" +
            "      if (!champMap[cn]) champMap[cn] = { name: cn, g: 0, w: 0, k: 0, d: 0, a: 0, dmgSum: 0, csSum: 0, csN: 0, roleCounts: Object.create(null), musMap: Object.create(null) };\n" +
            "      const co = champMap[cn];\n" +
            "      co.g++; if (w) co.w++; co.k += mK; co.d += mDe; co.a += mA; co.dmgSum += Number(m.tdp || 0);\n" +
            "      co.roleCounts[rl] = (co.roleCounts[rl] || 0) + 1;\n" +
            "      if (typeof m.cs === 'number' && isFinite(m.cs)) { co.csSum += m.cs; co.csN++; }\n" +
            "      if (typeof m.opp === 'string' && m.opp.length > 0) {\n" +
            "        const op = m.opp;\n" +
            "        if (!co.musMap[op]) co.musMap[op] = { opp: op, g: 0, w: 0, k: 0, d: 0, a: 0 };\n" +
            "        const cmu = co.musMap[op];\n" +
            "        cmu.g++; if (w) cmu.w++; cmu.k += mK; cmu.d += mDe; cmu.a += mA;\n" +
            "        if (!oppMap[op]) oppMap[op] = { opp: op, g: 0, w: 0, k: 0, d: 0, a: 0, csSum: 0, csN: 0, csdSum: 0, csdN: 0, roleCounts: Object.create(null) };\n" +
            "        const oo = oppMap[op];\n" +
            "        oo.g++; if (w) oo.w++; oo.k += mK; oo.d += mDe; oo.a += mA;\n" +
            "        oo.roleCounts[rl] = (oo.roleCounts[rl] || 0) + 1;\n" +
            "        if (typeof m.cs === 'number' && isFinite(m.cs)) { oo.csSum += m.cs; oo.csN++; }\n" +
            "        if (typeof m.csd === 'number' && isFinite(m.csd)) { oo.csdSum += m.csd; oo.csdN++; }\n" +
            "      }\n" +
            "      if (m.t) {\n" +
            "        const dt = new Date(m.t);\n" +
            "        const hr = dt.getHours();\n" +
            "        const ti = hr >= 6 && hr < 12 ? 0 : (hr >= 12 && hr < 18 ? 1 : (hr >= 18 ? 2 : 3));\n" +
            "        tod[ti].g++; if (w) tod[ti].w++;\n" +
            "        const dy = dt.getDay();\n" +
            "        const wb = (dy >= 1 && dy <= 5) ? wk.wd : wk.we;\n" +
            "        wb.g++; if (w) wb.w++;\n" +
            "      }\n" +
            "    }\n" +
            "    const topRole = (rc) => { let best = 'FILL', max = -1; for (const k of Object.keys(rc)) { if (rc[k] > max) { max = rc[k]; best = k; } } return best; };\n" +
            "    let champList = Object.values(champMap).map(c => ({\n" +
            "      name: c.name, role: topRole(c.roleCounts), g: c.g, w: c.w, k: c.k / c.g, d: c.d / c.g, a: c.a / c.g,\n" +
            "      kdaNum: (c.k + c.a) / Math.max(1, c.d),\n" +
            "      dmg: c.dmgSum / c.g, csm: c.csN ? (c.csSum / c.csN) : null, csN: c.csN,\n" +
            "      mus: Object.values(c.musMap).map(x => ({ opp: x.opp, g: x.g, w: x.w, kda: ((x.k + x.a) / Math.max(1, x.d)).toFixed(1) })).sort((a, b) => b.g - a.g || (b.w / b.g) - (a.w / a.g)).slice(0, 6)\n" +
            "    }));\n" +
            "    let champFallback = false;\n" +
            "    if (insUi.champSort === 'wr') {\n" +
            "      const qual = champList.filter(c => c.g >= 3);\n" +
            "      if (qual.length >= 3) champList = qual.sort((a, b) => (b.w / b.g) - (a.w / a.g) || b.g - a.g);\n" +
            "      else { champFallback = champList.length > 0; champList = champList.sort((a, b) => (b.w / b.g) - (a.w / a.g) || b.g - a.g); }\n" +
            "    } else if (insUi.champSort === 'kda') {\n" +
            "      champList = champList.sort((a, b) => b.kdaNum - a.kdaNum || b.g - a.g);\n" +
            "    } else {\n" +
            "      champList = champList.sort((a, b) => b.g - a.g || (b.w / b.g) - (a.w / a.g));\n" +
            "    }\n" +
            "    const topChamps = champList.slice(0, 10);\n" +
            "    const allMus = Object.values(oppMap).map(o => ({\n" +
            "      opp: o.opp, role: topRole(o.roleCounts), g: o.g, w: o.w,\n" +
            "      kda: ((o.k + o.a) / Math.max(1, o.d)).toFixed(2),\n" +
            "      csm: o.csN ? (o.csSum / o.csN).toFixed(1) : null,\n" +
            "      csd: o.csdN ? Math.round(o.csdSum / o.csdN) : null\n" +
            "    }));\n" +
            "    const qualMus = allMus.filter(o => o.g >= 3);\n" +
            "    const muFallback = qualMus.length < 3 && allMus.length > 0;\n" +
            "    const muPool = muFallback ? allMus : qualMus;\n" +
            "    const muBest = muPool.filter(o => (o.w / o.g) >= 0.5).sort((a, b) => (b.w / b.g) - (a.w / a.g) || b.g - a.g).slice(0, 5);\n" +
            "    const muWorst = muPool.filter(o => (o.w / o.g) < 0.5).sort((a, b) => (a.w / a.g) - (b.w / b.g) || b.g - a.g).slice(0, 5);\n" +
            "    const chrono = list.slice().sort((a, b) => (a.t || 0) - (b.t || 0));\n" +
            "    const sess = [\n" +
            "      { lbl: 'Game 1', w: 0, g: 0 }, { lbl: 'Game 2', w: 0, g: 0 },\n" +
            "      { lbl: 'Game 3', w: 0, g: 0 }, { lbl: 'Game 4+', w: 0, g: 0 }\n" +
            "    ];\n" +
            "    const afterWin = { w: 0, g: 0 }, afterLoss = { w: 0, g: 0 };\n" +
            "    let pos = 0, bestWin = 0, worstLoss = 0, runW = 0, runL = 0;\n" +
            "    for (let i = 0; i < chrono.length; i++) {\n" +
            "      const cur = chrono[i];\n" +
            "      if (i === 0) { pos = 1; } else {\n" +
            "        const prev = chrono[i - 1];\n" +
            "        const prevEnd = (prev.t || 0) + (prev.d || 0) * 1000;\n" +
            "        if (prev.t && cur.t && (cur.t - prevEnd) <= 3600000) pos++; else pos = 1;\n" +
            "        if (prev.w) { afterWin.g++; if (cur.w) afterWin.w++; } else { afterLoss.g++; if (cur.w) afterLoss.w++; }\n" +
            "      }\n" +
            "      const si = Math.min(3, Math.max(0, pos - 1));\n" +
            "      sess[si].g++; if (cur.w) sess[si].w++;\n" +
            "      if (cur.w) { runW++; runL = 0; if (runW > bestWin) bestWin = runW; }\n" +
            "      else { runL++; runW = 0; if (runL > worstLoss) worstLoss = runL; }\n" +
            "    }\n" +
            "    let curStreak = { type: '', n: 0 };\n" +
            "    if (list.length) {\n" +
            "      const firstW = Boolean(list[0].w); let n = 0;\n" +
            "      for (const m of list) { if (Boolean(m.w) === firstW) n++; else break; }\n" +
            "      curStreak = { type: firstW ? 'W' : 'L', n };\n" +
            "    }\n" +
            "    const fmtD1 = (d, suf) => { const z = Math.abs(d) < 0.05 ? 0 : d; return (z > 0 ? '+' : '') + z.toFixed(1) + (suf || ''); };\n" +
            "    const fmtD0 = (d, suf) => { const r = Math.round(d) || 0; return (r > 0 ? '+' : '') + r + (suf || ''); };\n" +
            "    const mkLever = (id, name, wAvg, lAvg, fmt, deltaFmt, scaleFloor, lowerBetter, zeroEps, covN) => {\n" +
            "      const hasBoth = wAvg !== null && lAvg !== null && isFinite(wAvg) && isFinite(lAvg);\n" +
            "      const scale = Math.max(wAvg || 0, lAvg || 0, scaleFloor || 1);\n" +
            "      const diff = hasBoth ? (wAvg - lAvg) : 0;\n" +
            "      const edge = lowerBetter ? -diff : diff;\n" +
            "      const sep = hasBoth ? (Math.abs(diff) / Math.max(Math.abs(wAvg), Math.abs(lAvg), 1)) : -1;\n" +
            "      const eps = zeroEps || 0.05;\n" +
            "      const deltaCls = !hasBoth ? 'neu' : (Math.abs(edge) < eps ? 'neu' : (id === 'dur' ? (diff < 0 ? 'pos' : 'neu') : (edge > 0 ? 'pos' : 'neg')));\n" +
            "      return {\n" +
            "        id, name,\n" +
            "        win: (wAvg !== null && isFinite(wAvg)) ? fmt(wAvg) : '\u2014',\n" +
            "        loss: (lAvg !== null && isFinite(lAvg)) ? fmt(lAvg) : '\u2014',\n" +
            "        delta: hasBoth ? deltaFmt(diff) : '\u2014',\n" +
            "        deltaCls,\n" +
            "        wPct: (wAvg !== null && isFinite(wAvg)) ? Math.min(100, Math.max(4, Math.round((wAvg / scale) * 100))) : 0,\n" +
            "        lPct: (lAvg !== null && isFinite(lAvg)) ? Math.min(100, Math.max(4, Math.round((lAvg / scale) * 100))) : 0,\n" +
            "        sep, top: false, covN: covN !== undefined ? covN : total, partial: covN !== undefined && covN > 0 && covN < total\n" +
            "      };\n" +
            "    };\n" +
            "    const visW = srN > 0 ? (tel.srW ? tel.srVsW / tel.srW : null) : (tel.vs.sum > 0 && insWins ? tel.vs.wSum / insWins : null);\n" +
            "    const visL = srN > 0 ? (tel.srL ? tel.srVsL / tel.srL : null) : (tel.vs.sum > 0 && insLosses ? tel.vs.lSum / insLosses : null);\n" +
            "    const levers = [\n" +
            "      mkLever('deaths', 'Deaths / game', insWins ? tel.dWSum / insWins : null, insLosses ? tel.dLSum / insLosses : null, v => v.toFixed(1), d => fmtD1(d), 8, true, 0.05),\n" +
            "      mkLever('kp', 'Kill Participation', insWins ? tel.kpWSum / insWins : null, insLosses ? tel.kpLSum / insLosses : null, v => Math.round(v) + '%', d => fmtD0(d, '%'), 100, false, 0.5),\n" +
            "      mkLever('gpm', 'Gold / min', tel.gpm.wN ? tel.gpm.wSum / tel.gpm.wN : null, tel.gpm.lN ? tel.gpm.lSum / tel.gpm.lN : null, v => String(Math.round(v)), d => fmtD0(d), 500, false, 0.5, tel.gpm.n),\n" +
            "      mkLever('dmg', 'Team Damage %', insWins ? tel.tdp.wSum / insWins : null, insLosses ? tel.tdp.lSum / insLosses : null, v => v.toFixed(1) + '%', d => fmtD1(d, '%'), 35, false, 0.05),\n" +
            "      mkLever('csm', 'CS / min', tel.cs.wN ? tel.cs.wSum / tel.cs.wN : null, tel.cs.lN ? tel.cs.lSum / tel.cs.lN : null, v => v.toFixed(1), d => fmtD1(d), 10, false, 0.05, tel.cs.n),\n" +
            "      mkLever('vis', 'Vision Score', visW, visL, v => v.toFixed(1), d => fmtD1(d), 40, false, 0.05),\n" +
            "      mkLever('dur', 'Game Duration', insWins ? tel.durWSum / insWins : null, insLosses ? tel.durLSum / insLosses : null, v => v.toFixed(1) + 'm', d => fmtD1(d, 'm'), 45, true, 0.05)\n" +
            "    ];\n" +
            "    if (insWins > 0 && insLosses > 0) {\n" +
            "      let bestIdx = -1, bestSep = 0.02;\n" +
            "      for (let i = 0; i < levers.length; i++) { if (levers[i].sep > bestSep) { bestSep = levers[i].sep; bestIdx = i; } }\n" +
            "      if (bestIdx >= 0) levers[bestIdx].top = true;\n" +
            "    }\n" +
            "    const recent20 = list.slice(0, 20);\n" +
            "    return {\n" +
            "      total, wins, allCount: all.length, insN, insWins, insLosses, srN, covCount, fdCov,\n" +
            "      avgDur: total ? durSum / total : 0, durs, objs, sideSplit, roleStats, roleTotal: roleBase.length,\n" +
            "      topChamps, champFallback, muBest, muWorst, muFallback, muCount: allMus.length,\n" +
            "      levers, sess, afterWin, afterLoss, curStreak, bestWin, worstLoss, recent20, tod, wk,\n" +
            "      teamFf, enemyFf, comebacks, tel, queues, roles, champs\n" +
            "    };\n" +
            "  };\n" +
            "  let insPopPinned = -1, insPopBound = false;\n" +
            "  const insGetRadarPop = () => {\n" +
            "    let el = document.getElementById('bb-ins-rpop');\n" +
            "    if (!el) {\n" +
            "      el = document.createElement('div');\n" +
            "      el.id = 'bb-ins-rpop';\n" +
            "      el.setAttribute('role', 'tooltip');\n" +
            "      document.body.appendChild(el);\n" +
            "    }\n" +
            "    return el;\n" +
            "  };\n" +
            "  const insHideRadarPop = () => {\n" +
            "    insPopPinned = -1;\n" +
            "    const el = document.getElementById('bb-ins-rpop');\n" +
            "    if (el) el.classList.remove('open');\n" +
            "    document.querySelectorAll('#bb-ins-panel [data-radar-i].active, #bb-ins-panel [data-radar-spoke].active').forEach(n => n.classList.remove('active'));\n" +
            "  };\n" +
            "  const insRadarSvg = (scores) => {\n" +
            "    const cx = 180, cy = 126, rMax = 74;\n" +
            "    const pt = (i, pct) => {\n" +
            "      const a = (-Math.PI / 2) + (i * Math.PI / 3);\n" +
            "      const r = (Math.max(12, Math.min(100, pct)) / 100) * rMax;\n" +
            "      return [Math.round((cx + Math.cos(a) * r) * 10) / 10, Math.round((cy + Math.sin(a) * r) * 10) / 10];\n" +
            "    };\n" +
            "    const ring = (p) => [0,1,2,3,4,5].map(i => pt(i, p).join(',')).join(' ');\n" +
            "    const pts = scores.map((s, i) => pt(i, s.val));\n" +
            "    const poly = pts.map(p => p.join(',')).join(' ');\n" +
            "    const spokes = [0,1,2,3,4,5].map(i => {\n" +
            "      const o = pt(i, 100);\n" +
            "      return '<line class=\"bb-ins-rspoke\" data-radar-spoke=\"' + i + '\" x1=\"' + cx + '\" y1=\"' + cy + '\" x2=\"' + o[0] + '\" y2=\"' + o[1] + '\"/>';\n" +
            "    }).join('');\n" +
            "    const anchors = [\n" +
            "      { x: 180, y: 18, a: 'middle' }, { x: 262, y: 80, a: 'start' }, { x: 262, y: 162, a: 'start' },\n" +
            "      { x: 180, y: 222, a: 'middle' }, { x: 98, y: 162, a: 'end' }, { x: 98, y: 80, a: 'end' }\n" +
            "    ];\n" +
            "    const labels = scores.map((s, i) => {\n" +
            "      const an = anchors[i];\n" +
            "      const v = Math.round(s.val);\n" +
            "      const numCls = s.na ? 'na' : (v >= 80 ? 'hi' : '');\n" +
            "      const scoreTxt = s.na ? 'N/A' : (v + '<tspan class=\"bb-ins-rlabel-den\">/100</tspan>');\n" +
            "      const aria = esc(s.label + ': ' + (s.na ? 'N/A' : (v + ' out of 100')) + '. Focus or hover for details.');\n" +
            "      return '<g class=\"bb-ins-rlabel\" data-radar-i=\"' + i + '\" tabindex=\"0\" role=\"button\" aria-label=\"' + aria + '\">' +\n" +
            "        '<text x=\"' + an.x + '\" y=\"' + an.y + '\" text-anchor=\"' + an.a + '\" class=\"bb-ins-rlabel-name\">' + esc(s.label) + '</text>' +\n" +
            "        '<text x=\"' + an.x + '\" y=\"' + (an.y + 16) + '\" text-anchor=\"' + an.a + '\" class=\"bb-ins-rlabel-num ' + numCls + '\">' + scoreTxt + '</text>' +\n" +
            "      '</g>';\n" +
            "    }).join('');\n" +
            "    const nodes = scores.map((s, i) => {\n" +
            "      const p = pts[i], v = Math.round(s.val);\n" +
            "      const aria = esc(s.label + ' datapoint: ' + (s.na ? 'N/A' : (v + ' out of 100')));\n" +
            "      return '<g class=\"bb-ins-rnode' + (s.na ? ' na' : '') + '\" data-radar-i=\"' + i + '\" tabindex=\"0\" role=\"button\" aria-label=\"' + aria + '\">' +\n" +
            "        '<circle class=\"bb-ins-rnode-halo\" cx=\"' + p[0] + '\" cy=\"' + p[1] + '\" r=\"10\"/>' +\n" +
            "        '<circle class=\"bb-ins-rnode-dot\" cx=\"' + p[0] + '\" cy=\"' + p[1] + '\" r=\"4.2\"/>' +\n" +
            "        '<circle cx=\"' + p[0] + '\" cy=\"' + p[1] + '\" r=\"16\" fill=\"transparent\"/>' +\n" +
            "      '</g>';\n" +
            "    }).join('');\n" +
            "    return '<div class=\"bb-ins-radar-wrap\"><svg class=\"bb-ins-radar-svg\" viewBox=\"0 0 360 250\" role=\"img\" aria-label=\"Playstyle radar chart\">' +\n" +
            "      '<polygon points=\"' + ring(100) + '\" fill=\"none\" stroke=\"hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.95)\" stroke-width=\"1\"/>' +\n" +
            "      '<polygon points=\"' + ring(66) + '\" fill=\"none\" stroke=\"hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.6)\" stroke-width=\"1\"/>' +\n" +
            "      '<polygon points=\"' + ring(33) + '\" fill=\"none\" stroke=\"hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.35)\" stroke-width=\"1\"/>' +\n" +
            "      spokes +\n" +
            "      '<polygon points=\"' + poly + '\" fill=\"hsla(var(--primary-hsl, 266deg 100% 79%) / 0.2)\" stroke=\"hsla(var(--primary-hsl, 266deg 100% 79%) / 1)\" stroke-width=\"2\" stroke-linejoin=\"round\"/>' +\n" +
            "      nodes + labels + '</svg></div>';\n" +
            "  };\n" +
            "  const insBindRadarPopover = (panel, scores) => {\n" +
            "    if (!panel || !scores || !scores.length) return;\n" +
            "    const pop = insGetRadarPop();\n" +
            "    const setActive = (idx) => {\n" +
            "      panel.querySelectorAll('[data-radar-i], [data-radar-spoke]').forEach(el => {\n" +
            "        const n = Number(el.getAttribute('data-radar-i') ?? el.getAttribute('data-radar-spoke'));\n" +
            "        el.classList.toggle('active', n === idx);\n" +
            "      });\n" +
            "    };\n" +
            "    const show = (idx) => {\n" +
            "      const s = scores[idx]; if (!s) return;\n" +
            "      setActive(idx);\n" +
            "      const v = Math.round(s.val);\n" +
            "      const rowsHtml = (s.rows || []).map(r => '<div class=\"bb-ins-rpop-row\"><span class=\"bb-ins-rpop-k\">' + esc(r.k) + '</span><span class=\"bb-ins-rpop-v\">' + esc(r.v) + (r.sub ? '<span class=\"bb-ins-rpop-sub\">' + esc(r.sub) + '</span>' : '') + '</span></div>').join('');\n" +
            "      pop.innerHTML =\n" +
            "        '<div class=\"bb-ins-rpop-head\"><div class=\"bb-ins-rpop-title\"><span>' + esc(s.label) + '</span><span class=\"bb-ins-rpop-tier ' + (s.tierCls || '') + '\">' + esc(s.tier || '') + '</span></div>' +\n" +
            "        '<div class=\"bb-ins-rpop-score\">' + (s.na ? 'N/A' : (v + '<span>/100</span>')) + '</div></div>' +\n" +
            "        '<div class=\"bb-ins-rpop-bar\"><i style=\"width:' + (s.na ? 0 : Math.max(4, Math.min(100, v))) + '%\"></i></div>' +\n" +
            "        '<div class=\"bb-ins-rpop-rows\">' + rowsHtml + '</div>' +\n" +
            "        (s.note ? '<div class=\"bb-ins-rpop-note\">' + esc(s.note) + '</div>' : '');\n" +
            "      const anchor = panel.querySelector('.bb-ins-rnode[data-radar-i=\"' + idx + '\"] .bb-ins-rnode-dot') || panel.querySelector('[data-radar-i=\"' + idx + '\"]');\n" +
            "      if (anchor) {\n" +
            "        const r = anchor.getBoundingClientRect();\n" +
            "        const pw = pop.offsetWidth || 244, ph = pop.offsetHeight || 150;\n" +
            "        let left = r.left + r.width / 2 - pw / 2;\n" +
            "        left = Math.max(10, Math.min(window.innerWidth - pw - 10, left));\n" +
            "        let top = r.top - ph - 12;\n" +
            "        if (top < 10) top = Math.min(window.innerHeight - ph - 10, r.bottom + 12);\n" +
            "        pop.style.left = Math.round(left) + 'px';\n" +
            "        pop.style.top = Math.round(top) + 'px';\n" +
            "      }\n" +
            "      pop.classList.add('open');\n" +
            "    };\n" +
            "    const hideIfUnpinned = () => {\n" +
            "      if (insPopPinned >= 0) { show(insPopPinned); return; }\n" +
            "      setActive(-1);\n" +
            "      pop.classList.remove('open');\n" +
            "    };\n" +
            "    panel.querySelectorAll('[data-radar-i]').forEach(el => {\n" +
            "      const idx = Number(el.getAttribute('data-radar-i'));\n" +
            "      el.addEventListener('mouseenter', () => show(idx));\n" +
            "      el.addEventListener('mouseleave', hideIfUnpinned);\n" +
            "      el.addEventListener('focus', () => show(idx));\n" +
            "      el.addEventListener('blur', hideIfUnpinned);\n" +
            "      el.addEventListener('click', (e) => { e.stopPropagation(); if (insPopPinned === idx) { insHideRadarPop(); } else { insPopPinned = idx; show(idx); } });\n" +
            "      el.addEventListener('keydown', (e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); if (insPopPinned === idx) insHideRadarPop(); else { insPopPinned = idx; show(idx); } } });\n" +
            "    });\n" +
            "    if (!insPopBound) {\n" +
            "      insPopBound = true;\n" +
            "      document.addEventListener('click', (e) => { if (insPopPinned >= 0 && !e.target.closest('[data-radar-i]')) insHideRadarPop(); });\n" +
            "      document.addEventListener('keydown', (e) => { if (e.key === 'Escape') insHideRadarPop(); });\n" +
            "      window.addEventListener('scroll', () => { if (insPopPinned < 0) { const p = document.getElementById('bb-ins-rpop'); if (p) p.classList.remove('open'); } }, true);\n" +
            "    }\n" +
            "  };\n" +
            "  const insRenderWin = (agg, baseWr, teamFfPct, enemyFfPct, objList, wrP, wrC, barC) => {\n" +
            "    /* 1C + 2A: Duration Curve + Objective Conversion (6 slots incl. First Dragon) + Win vs Loss Levers */\n" +
            "    const durBars = agg.durs.map(d => {\n" +
            "      const p = wrP(d.w, d.g);\n" +
            "      return '<div class=\"bb-ins-vcol\"><strong class=\"' + (d.g ? wrC(p) : 'bb-enc-muted') + '\" style=\"font-size:12px\">' + (d.g ? p + '%' : '\u2014') + '</strong><div class=\"bb-ins-vbar-wrap\"><div class=\"bb-ins-vbar ' + (d.g ? barC(p) : 'empty') + '\" style=\"height:' + (d.g ? Math.max(10, p) : 6) + '%\"></div></div><div style=\"font-weight:700;font-size:11px\">' + esc(d.label) + '</div><div class=\"bb-enc-muted\" style=\"font-size:10px\">' + d.w + 'W-' + (d.g - d.w) + 'L</div></div>';\n" +
            "    }).join('');\n" +
            "    const objCards = objList.map((o, idx) => {\n" +
            "      const p = wrP(o.w, o.g), lift = o.g ? (p - baseWr) : 0;\n" +
            "      const liftTxt = o.g ? ((lift >= 0 ? '+' : '') + lift + '%') : '\u2014';\n" +
            "      const liftCls = lift >= 0 ? 'bb-enc-good' : 'bb-enc-bad';\n" +
            "      const subNote = idx === 5 && agg.fdCov < agg.total ? (agg.fdCov ? (o.w + 'W-' + (o.g - o.w) + 'L \u00B7 ' + agg.fdCov + 'g data') : 'Rescan to backfill') : (o.w + 'W-' + (o.g - o.w) + 'L \u00B7 ' + o.g + ' games');\n" +
            "      return '<div class=\"bb-ins-inset\"><div style=\"display:flex;justify-content:space-between;align-items:baseline;gap:4px\"><strong style=\"font-size:11.5px\">' + esc(o.name) + '</strong><span class=\"' + (o.g ? liftCls : 'bb-enc-muted') + '\" style=\"font-size:10px;font-weight:700\">' + liftTxt + '</span></div><div class=\"bb-enc-kpi-val ' + (o.g ? wrC(p) : 'bb-enc-muted') + '\" style=\"font-size:16px\">' + (o.g ? p + '%' : '\u2014') + '</div><div class=\"bb-ins-track\"><div class=\"bb-ins-fill ' + (o.g ? barC(p) : 'mid') + '\" style=\"width:' + (o.g ? p : 0) + '%\"></div></div><div class=\"bb-enc-muted\" style=\"margin-top:4px;font-size:10px\">' + subNote + '</div></div>';\n" +
            "    }).join('');\n" +
            "    const partialEcon = agg.tel.cs.n < agg.total || agg.tel.gpm.n < agg.total;\n" +
            "    const leverTag = partialEcon\n" +
            "      ? ('<span class=\"bb-ins-pill amber\">CS &amp; Gold: ' + Math.min(agg.tel.cs.n, agg.tel.gpm.n) + '/' + agg.total + 'g</span>')\n" +
            "      : ('<span class=\"bb-enc-muted\">In Wins (' + agg.insWins + 'g) vs Losses (' + agg.insLosses + 'g)</span>');\n" +
            "    const leverRows = agg.levers.map(lv => (\n" +
            "      '<div class=\"bb-lever-row\">' +\n" +
            "        '<div><div style=\"display:flex;align-items:center;gap:5px;flex-wrap:wrap\">' +\n" +
            "          '<strong style=\"font-size:12px\">' + esc(lv.name) + '</strong>' +\n" +
            "          (lv.top ? '<span class=\"bb-ins-pill\">Top Driver</span>' : '') +\n" +
            "          (lv.partial ? '<span class=\"bb-ins-pill amber\" style=\"font-size:9px\">' + lv.covN + 'g</span>' : '') +\n" +
            "        '</div></div>' +\n" +
            "        '<div class=\"bb-lever-bars\">' +\n" +
            "          '<div class=\"bb-lever-side\"><div class=\"bb-lever-side-lbl\"><span>Win</span><strong class=\"bb-enc-good\">' + esc(lv.win) + '</strong></div><div class=\"bb-ins-track\" style=\"margin-top:0\"><div class=\"bb-ins-fill\" style=\"width:' + lv.wPct + '%\"></div></div></div>' +\n" +
            "          '<div class=\"bb-lever-side\"><div class=\"bb-lever-side-lbl\"><span>Loss</span><strong class=\"bb-enc-bad\">' + esc(lv.loss) + '</strong></div><div class=\"bb-ins-track\" style=\"margin-top:0\"><div class=\"bb-ins-fill bad\" style=\"width:' + lv.lPct + '%\"></div></div></div>' +\n" +
            "        '</div>' +\n" +
            "        '<div style=\"text-align:right\"><span class=\"bb-delta-pill ' + lv.deltaCls + '\">' + esc(lv.delta) + '</span></div>' +\n" +
            "      '</div>'\n" +
            "    )).join('');\n" +
            "    return '<div class=\"bb-ins-2col-wide\">' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Winrate by Game Length</span><span class=\"bb-enc-muted\">Avg ' + agg.avgDur.toFixed(1) + ' min</span></div><div class=\"bb-ins-vchart\"><div class=\"bb-ins-vline\"><span>50%</span></div>' + durBars + '</div><div class=\"bb-ins-foot-row\"><span>Team FF: <strong class=\"bb-enc-bad\">' + teamFfPct + '%</strong></span><span>Enemy FF: <strong class=\"bb-enc-good\">' + enemyFfPct + '%</strong></span><span>Comebacks: <strong class=\"bb-enc-mid\">' + agg.comebacks + '</strong></span></div></div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Objective Conversion</span><span class=\"bb-enc-muted\">' + (agg.srN ? ('vs ' + baseWr + '% baseline') : 'SR objectives N/A in this mode') + '</span></div><div class=\"bb-ins-obj-grid\">' + objCards + '</div></div>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Win vs Loss Levers</span>' + leverTag + '</div>' + leverRows + '</div>';\n" +
            "  };\n" +
            "  const insRenderChamps = (agg, b, wrP, wrC, barC) => {\n" +
            "    /* 3A: Role Breakdown Strip + Top-10 Ranked Table with Inline Matchup Expand + 4A: Split Free LP vs Nemesis */\n" +
            "    const rTot = Math.max(1, agg.roleTotal);\n" +
            "    const roleBar = '<div class=\"bb-role-bar\" aria-label=\"Role share breakdown\">' + agg.roleStats.map(r => '<div style=\"width:' + Math.max(4, Math.round((r.g / rTot) * 100)) + '%;background:' + (ENC_ROLE_COL[r.id] || '#94a3b8') + '\" title=\"' + esc(r.id) + ': ' + r.g + 'g\"></div>').join('') + '</div>';\n" +
            "    const roleTiles = '<div class=\"bb-role-grid\">' + agg.roleStats.map(r => {\n" +
            "      const p = wrP(r.w, r.g), sh = Math.round((r.g / rTot) * 100);\n" +
            "      return '<button type=\"button\" class=\"bb-role-tile ' + (insUi.role === r.id ? 'active' : '') + '\" data-role-pill=\"' + esc(r.id) + '\">' +\n" +
            "        '<div style=\"display:flex;align-items:center;justify-content:space-between\"><span style=\"display:inline-flex;align-items:center;gap:5px;font-weight:700;font-size:11px\"><i style=\"width:7px;height:7px;border-radius:50%;background:' + (ENC_ROLE_COL[r.id] || '#94a3b8') + ';display:inline-block\"></i>' + esc(r.id) + '</span><span class=\"bb-enc-muted\">' + sh + '%</span></div>' +\n" +
            "        '<div style=\"margin-top:3px;display:flex;align-items:baseline;justify-content:space-between\"><strong class=\"' + wrC(p) + '\" style=\"font-size:13.5px\">' + p + '%</strong><span class=\"bb-enc-muted\">' + r.g + 'g \u00B7 ' + r.kda + '</span></div>' +\n" +
            "      '</button>';\n" +
            "    }).join('') + '</div>';\n" +
            "    const rolePillsHtml = '<div class=\"bb-enc-grp\">' + ['ALL'].concat(agg.roleStats.map(r => r.id)).map(r => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.role === r ? 'active' : '') + '\" data-role-pill=\"' + esc(r) + '\">' + (r === 'ALL' ? 'All Roles' : esc(r)) + '</button>').join('') + '</div>';\n" +
            "    const sortPillsHtml = '<div class=\"bb-enc-grp\"><span class=\"bb-enc-muted\">Sort:</span>' + [['games', 'Games'], ['wr', 'WR (3g+)'], ['kda', 'KDA']].map(s => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.champSort === s[0] ? 'active' : '') + '\" data-champ-sort=\"' + s[0] + '\">' + s[1] + '</button>').join('') + (agg.champFallback ? '<span class=\"bb-ins-pill amber\">Auto-fallback: 1+ games</span>' : '') + '</div>';\n" +
            "    const renderInlineMus = (c) => {\n" +
            "      if (!c.mus || !c.mus.length) return '<div class=\"bb-enc-muted\">No SR lane matchup data recorded for ' + esc(c.name) + ' in this slice.' + (agg.covCount < agg.total ? ' Rescan to backfill older matches.' : '') + '</div>';\n" +
            "      return '<div class=\"bb-enc-muted\">Lane matchups on <strong>' + esc(c.name) + '</strong>' + (agg.covCount < agg.total ? (' (' + agg.covCount + '/' + agg.total + ' games covered)') : '') + ':</div>' +\n" +
            "        '<div class=\"bb-mu-inline-grid\">' + c.mus.map(m => {\n" +
            "          const p = wrP(m.w, m.g);\n" +
            "          return '<div class=\"bb-mu-inline-item\"><div style=\"display:flex;align-items:center;gap:6px\">' + insChampAva(m.opp, 'sm') + '<div><strong style=\"font-size:11px\">vs ' + esc(m.opp) + '</strong><div class=\"bb-enc-muted\">' + m.w + 'W-' + (m.g - m.w) + 'L \u00B7 ' + m.kda + ' KDA</div></div></div><strong class=\"' + wrC(p) + '\">' + p + '%</strong></div>';\n" +
            "        }).join('') + '</div>';\n" +
            "    };\n" +
            "    const champRows = agg.topChamps.map((c, idx) => {\n" +
            "      const p = wrP(c.w, c.g);\n" +
            "      const isExp = insUi.expandedChamp === c.name;\n" +
            "      const csmTxt = c.csm !== null ? (c.csm.toFixed(1) + (c.csN < c.g ? '<span class=\"bb-enc-amber\">*</span>' : '')) : '\u2014';\n" +
            "      return '<tr class=\"clickable ' + (isExp ? 'expanded' : '') + '\" tabindex=\"0\" role=\"button\" aria-expanded=\"' + isExp + '\" data-exp-champ=\"' + esc(c.name) + '\">' +\n" +
            "        '<td class=\"bb-enc-muted\">' + (idx + 1) + '</td>' +\n" +
            "        '<td><div style=\"display:flex;align-items:center;gap:8px\">' + insChampAva(c.name) + '<div><strong>' + esc(c.name) + '</strong> <span class=\"bb-enc-muted\">' + esc(c.role) + '</span></div></div></td>' +\n" +
            "        '<td class=\"num\"><strong>' + c.g + '</strong></td>' +\n" +
            "        '<td><div style=\"display:flex;align-items:center;gap:7px;min-width:128px\"><strong class=\"' + wrC(p) + '\" style=\"width:32px\">' + p + '%</strong><div class=\"bb-ins-track\" style=\"margin:0;flex:1\"><div class=\"bb-ins-fill ' + barC(p) + '\" style=\"width:' + p + '%\"></div></div><span class=\"bb-enc-muted\">' + c.w + '-' + (c.g - c.w) + '</span></div></td>' +\n" +
            "        '<td class=\"num\"><strong>' + c.kdaNum.toFixed(2) + '</strong> <span class=\"bb-enc-muted\">' + c.k.toFixed(1) + '/' + c.d.toFixed(1) + '/' + c.a.toFixed(1) + '</span></td>' +\n" +
            "        '<td class=\"num\">' + csmTxt + '</td>' +\n" +
            "        '<td class=\"num\">' + c.dmg.toFixed(1) + '%</td>' +\n" +
            "        '<td class=\"num\"><button type=\"button\" class=\"bb-btn-sec ' + (insUi.champ === c.name ? 'active' : '') + '\" data-filter-champ=\"' + esc(c.name) + '\">' + (insUi.champ === c.name ? 'Filtered' : 'Filter') + '</button></td>' +\n" +
            "      '</tr>' + (isExp ? '<tr><td colspan=\"8\" class=\"bb-champ-expand\">' + renderInlineMus(c) + '</td></tr>' : '');\n" +
            "    }).join('');\n" +
            "    const partialMu = agg.covCount < agg.total;\n" +
            "    const filterNote = (insUi.role !== 'ALL' ? insUi.role : 'All Roles') + (insUi.champ !== 'ALL' ? (' \u00B7 ' + insUi.champ) : '') + ' \u00B7 ' + (agg.muFallback ? '1+ games' : 'Min 3g');\n" +
            "    const coverageBar = agg.srN === 0\n" +
            "      ? '<div class=\"bb-backfill-bar complete\"><span>SR lane matchups N/A in this mode</span></div>'\n" +
            "      : ('<div class=\"bb-backfill-bar ' + (partialMu ? '' : 'complete') + '\"><span>' +\n" +
            "        (partialMu ? ('<strong>' + agg.covCount + '/' + agg.total + ' games</strong> with CS &amp; matchup data \u00B7 Older matches pre-date lane telemetry')\n" +
            "          : (agg.muFallback ? ('Low matchup sample (' + agg.total + 'g) \u00B7 Auto-showing 1+ game matchups') : ('<strong>' + agg.total + '/' + agg.total + ' games</strong> with CS &amp; lane matchup data \u00B7 Min 3 games'))) +\n" +
            "        '</span><button type=\"button\" class=\"bb-link-btn\" id=\"bb-ins-backfill\">' + (b.scanning ? 'Scanning\u2026' : 'Rescan to backfill') + '</button></div>');\n" +
            "    const muRow = (m, kind) => {\n" +
            "      const p = wrP(m.w, m.g);\n" +
            "      const sub = m.w + 'W-' + (m.g - m.w) + 'L \u00B7 ' + m.kda + ' KDA' + (m.csm !== null ? (' \u00B7 ' + m.csm + ' CS/m') : '') + (m.csd !== null ? (' \u00B7 ' + (m.csd >= 0 ? '+' : '') + m.csd + ' max CS adv') : '');\n" +
            "      return '<div class=\"bb-mu-row ' + kind + '\"><div style=\"display:flex;align-items:center;gap:8px;min-width:0\">' + insChampAva(m.opp) + '<div><strong>vs ' + esc(m.opp) + '</strong> <span class=\"bb-enc-muted\">' + esc(m.role) + '</span><div class=\"bb-enc-muted\">' + sub + '</div></div></div><div style=\"text-align:right;min-width:56px\"><strong class=\"' + wrC(p) + '\" style=\"font-size:13.5px\">' + p + '%</strong><div class=\"bb-ins-track\" style=\"margin-top:3px\"><div class=\"bb-ins-fill ' + barC(p) + '\" style=\"width:' + p + '%\"></div></div></div></div>';\n" +
            "    };\n" +
            "    const emptyMuMsg = agg.srN === 0 ? 'SR lane matchups are not tracked in ARAM or Arena.' : (agg.covCount === 0 ? 'Click Rescan to backfill lane opponent telemetry.' : 'No qualifying matchups in this column.');\n" +
            "    return '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Role Breakdown</span><span class=\"bb-enc-muted\">Click a role to slice Top 10 &amp; Matchups</span></div>' + roleBar + roleTiles + '</div>' +\n" +
            "      '<div class=\"bb-ins-card\"><div class=\"bb-enc-bar\" style=\"margin-bottom:8px\">' + rolePillsHtml + sortPillsHtml + '</div><div class=\"bb-tbl-wrap\"><table class=\"bb-tbl\"><thead><tr><th>#</th><th>Champion</th><th class=\"num\">Games</th><th>Winrate</th><th class=\"num\">KDA</th><th class=\"num\">CS/m</th><th class=\"num\">Dmg%</th><th class=\"num\">Action</th></tr></thead><tbody>' + (champRows || '<tr><td colspan=\"8\" class=\"bb-enc-muted\" style=\"text-align:center;padding:18px\">No champions match current filters.</td></tr>') + '</tbody></table></div><div class=\"bb-enc-muted\" style=\"margin-top:7px\">Click any champion row to expand its per-champion lane matchups.</div></div>' +\n" +
            "      '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Best &amp; Worst Lane Matchups</span><span class=\"bb-enc-muted\">' + esc(filterNote) + '</span></div>' + coverageBar +\n" +
            "        '<div class=\"bb-ins-2col\">' +\n" +
            "          '<div><div class=\"bb-ins-sec\" style=\"color:#4ade80\"><span>Free LP \u00B7 Top 5 Best</span><span>Highest WR</span></div><div style=\"display:flex;flex-direction:column;gap:6px\">' + (agg.muBest.length ? agg.muBest.map(m => muRow(m, 'best')).join('') : '<div class=\"bb-ins-inset bb-enc-muted\">' + emptyMuMsg + '</div>') + '</div></div>' +\n" +
            "          '<div><div class=\"bb-ins-sec\" style=\"color:#fb7185\"><span>Nemesis \u00B7 Top 5 Toughest</span><span>Lowest WR</span></div><div style=\"display:flex;flex-direction:column;gap:6px\">' + (agg.muWorst.length ? agg.muWorst.map(m => muRow(m, 'worst')).join('') : '<div class=\"bb-ins-inset bb-enc-muted\">' + emptyMuMsg + '</div>') + '</div></div>' +\n" +
            "        '</div>' +\n" +
            "      '</div>';\n" +
            "  };\n" +
            "  const insRenderHabits = (agg, baseWr, wrP, wrC, barC, pillC) => {\n" +
            "    /* 5B: Horizontal Session Ladder + 6A: Recent 20 Form Ribbon + Sparkline + Time of Day & Weekday/Weekend */\n" +
            "    const g1Wr = wrP(agg.sess[0].w, agg.sess[0].g);\n" +
            "    const qualSess = agg.sess.filter(s => s.g >= 2);\n" +
            "    const bestSess = (qualSess.length ? qualSess : agg.sess.filter(s => s.g > 0)).slice().sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g) || x.g - a.g)[0];\n" +
            "    let peakSessLbl = 'No games', peakSessCls = 'mid';\n" +
            "    if (bestSess) {\n" +
            "      const bWr = wrP(bestSess.w, bestSess.g);\n" +
            "      peakSessCls = pillC(bWr);\n" +
            "      const g2 = agg.sess[1];\n" +
            "      if (agg.sess[0].g >= 2 && g2.g >= 2 && wrP(agg.sess[0].w, agg.sess[0].g) >= 55 && wrP(g2.w, g2.g) >= 55 && Math.abs(wrP(agg.sess[0].w, agg.sess[0].g) - wrP(g2.w, g2.g)) <= 8 && (bestSess.lbl === 'Game 1' || bestSess.lbl === 'Game 2')) {\n" +
            "        peakSessLbl = 'Peak: Games 1\u20132';\n" +
            "      } else {\n" +
            "        peakSessLbl = 'Peak: ' + bestSess.lbl;\n" +
            "      }\n" +
            "    }\n" +
            "    const ladderRows = agg.sess.map((s, idx) => {\n" +
            "      const p = wrP(s.w, s.g);\n" +
            "      const deltaTxt = !s.g ? 'No games' : (idx === 0 ? 'Baseline' : (agg.sess[0].g ? (((p - g1Wr) >= 0 ? '+' : '') + (p - g1Wr) + '% vs G1') : (s.g + 'g')));\n" +
            "      return '<div class=\"bb-ladder-row\" style=\"border-top:' + (idx ? '1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.55)' : '0') + '\">' +\n" +
            "        '<strong>' + esc(s.lbl) + '</strong>' +\n" +
            "        '<div class=\"bb-ins-track\" style=\"margin:0;height:8px\"><div class=\"bb-ins-fill ' + (s.g ? barC(p) : 'mid') + '\" style=\"width:' + (s.g ? p : 0) + '%\"></div></div>' +\n" +
            "        '<div style=\"text-align:right\"><strong class=\"' + (s.g ? wrC(p) : 'bb-enc-muted') + '\">' + (s.g ? p + '%' : '\u2014') + '</strong> <span class=\"bb-enc-muted\">' + s.w + '-' + (s.g - s.w) + ' \u00B7 ' + deltaTxt + '</span></div>' +\n" +
            "      '</div>';\n" +
            "    }).join('');\n" +
            "    const awWr = wrP(agg.afterWin.w, agg.afterWin.g), alWr = wrP(agg.afterLoss.w, agg.afterLoss.g);\n" +
            "    const alDiff = (agg.afterWin.g && agg.afterLoss.g) ? (alWr - awWr) : null;\n" +
            "    const curStrTxt = agg.curStreak.n ? (agg.curStreak.type + agg.curStreak.n) : '\u2014';\n" +
            "    const curStrCls = agg.curStreak.type === 'W' ? 'bb-enc-good' : (agg.curStreak.type === 'L' ? 'bb-enc-bad' : 'bb-enc-muted');\n" +
            "    const r20 = agg.recent20;\n" +
            "    const w20 = r20.filter(x => x.w).length, wr20 = wrP(w20, r20.length);\n" +
            "    const selGame = r20[insUi.selectedFormIdx] || r20[0];\n" +
            "    const chrono20 = r20.slice().reverse();\n" +
            "    let sparkSvg = '';\n" +
            "    if (chrono20.length >= 2) {\n" +
            "      const denom = Math.max(1, chrono20.length - 1);\n" +
            "      const rollPts = chrono20.map((_, idx) => {\n" +
            "        const sl = chrono20.slice(Math.max(0, idx - 4), idx + 1);\n" +
            "        const p = Math.round((sl.filter(x => x.w).length / sl.length) * 100);\n" +
            "        const x = 10 + (idx * (380 / denom));\n" +
            "        const y = 52 - (p * 0.44);\n" +
            "        return x.toFixed(1) + ',' + y.toFixed(1);\n" +
            "      }).join(' ');\n" +
            "      sparkSvg = '<svg viewBox=\"0 0 400 60\" style=\"width:100%;height:56px;display:block;margin-top:8px\" role=\"img\" aria-label=\"Rolling 5-game winrate trend over last ' + chrono20.length + ' games\"><line x1=\"10\" y1=\"30\" x2=\"390\" y2=\"30\" stroke=\"hsla(var(--shade4-hsl, 258deg 22% 32%) / 0.75)\" stroke-dasharray=\"3 3\"/><text x=\"390\" y=\"26\" text-anchor=\"end\" fill=\"hsla(var(--shade2-hsl, 260deg 16% 62%) / 1)\" font-size=\"8.5\">50% rolling</text><polyline fill=\"none\" stroke=\"hsla(var(--primary-hsl, 266deg 100% 79%) / 1)\" stroke-width=\"2\" stroke-linejoin=\"round\" points=\"' + rollPts + '\"/></svg>';\n" +
            "    }\n" +
            "    const ribbonHtml = '<div class=\"bb-form-ribbon\">' + r20.map((g, idx) => {\n" +
            "      const kdaStr = (g.k || 0) + '/' + (g.de || 0) + '/' + (g.a || 0);\n" +
            "      return '<button type=\"button\" class=\"bb-form-pip ' + (g.w ? 'w' : 'l') + (insUi.selectedFormIdx === idx ? ' active' : '') + '\" data-form-idx=\"' + idx + '\" title=\"' + esc((g.c || 'Unknown') + ' ' + kdaStr) + '\" aria-label=\"Game ' + (idx + 1) + ': ' + (g.w ? 'Win' : 'Loss') + ' on ' + esc(g.c || 'Unknown') + ' ' + kdaStr + '\">' + (g.w ? 'W' : 'L') + '</button>';\n" +
            "    }).join('') + '</div>' +\n" +
            "      (selGame ? ('<div class=\"bb-enc-muted\" style=\"margin-top:6px;display:flex;justify-content:space-between;flex-wrap:wrap;gap:6px\"><span>Selected game #' + (insUi.selectedFormIdx + 1) + ': <strong class=\"' + (selGame.w ? 'bb-enc-good' : 'bb-enc-bad') + '\">' + (selGame.w ? 'Win' : 'Loss') + '</strong> \u00B7 <strong>' + esc(selGame.c || 'Unknown') + '</strong> (' + (selGame.k || 0) + '/' + (selGame.de || 0) + '/' + (selGame.a || 0) + ') \u00B7 ' + Math.round((selGame.d || 0) / 60) + 'm</span><span>' + esc(encTimeAgo(selGame.t)) + '</span></div>') : '');\n" +
            "    const todQual = agg.tod.filter(t => t.g >= 3);\n" +
            "    const todPool = todQual.length ? todQual : agg.tod.filter(t => t.g > 0);\n" +
            "    const worstTod = todPool.slice().sort((a, x) => wrP(a.w, a.g) - wrP(x.w, x.g) || x.g - a.g)[0];\n" +
            "    const bestTod = todPool.slice().sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g) || x.g - a.g)[0];\n" +
            "    let todBadge = '<span class=\"bb-enc-muted\">Local clock</span>';\n" +
            "    if (worstTod && wrP(worstTod.w, worstTod.g) < 48 && (wrP(worstTod.w, worstTod.g) - baseWr) <= -5) {\n" +
            "      todBadge = '<span class=\"bb-ins-pill bad\">Avoid ' + esc(worstTod.lbl) + ' (' + (wrP(worstTod.w, worstTod.g) - baseWr) + '%)</span>';\n" +
            "    } else if (bestTod && wrP(bestTod.w, bestTod.g) >= 55) {\n" +
            "      todBadge = '<span class=\"bb-ins-pill good\">Best: ' + esc(bestTod.lbl) + ' (' + wrP(bestTod.w, bestTod.g) + '%)</span>';\n" +
            "    }\n" +
            "    const todRows = agg.tod.map(t => {\n" +
            "      const p = wrP(t.w, t.g);\n" +
            "      return '<div style=\"margin-bottom:7px\"><div style=\"display:flex;justify-content:space-between;font-size:11px\"><span><strong>' + esc(t.lbl) + '</strong> <span class=\"bb-enc-muted\">' + esc(t.hrs) + '</span></span><span><strong class=\"' + (t.g ? wrC(p) : 'bb-enc-muted') + '\">' + (t.g ? p + '%' : '\u2014') + '</strong> <span class=\"bb-enc-muted\">' + t.w + 'W-' + (t.g - t.w) + 'L</span></span></div><div class=\"bb-ins-track\"><div class=\"bb-ins-fill ' + (t.g ? barC(p) : 'mid') + '\" style=\"width:' + (t.g ? p : 0) + '%\"></div></div></div>';\n" +
            "    }).join('');\n" +
            "    const wd = agg.wk.wd, we = agg.wk.we, wdWr = wrP(wd.w, wd.g), weWr = wrP(we.w, we.g);\n" +
            "    const wkDiff = (wd.g && we.g) ? (wdWr - weWr) : null;\n" +
            "    const wkBadge = wkDiff === null ? '<span class=\"bb-enc-muted\">Local calendar</span>'\n" +
            "      : (wkDiff > 0 ? '<span class=\"bb-ins-pill good\">+' + wkDiff + '% Weekday Edge</span>'\n" +
            "        : (wkDiff < 0 ? '<span class=\"bb-ins-pill mid\">+' + Math.abs(wkDiff) + '% Weekend Edge</span>' : '<span class=\"bb-ins-pill mid\">Even Split</span>'));\n" +
            "    const bestDay = !wd.g ? 'Weekend' : (!we.g ? 'Weekday' : (wkDiff > 0 ? 'Weekday' : (wkDiff < 0 ? 'Weekend' : 'Any day')));\n" +
            "    const bestClimbTxt = (!wd.g && !we.g) ? 'No timestamped matches yet'\n" +
            "      : (bestDay + (bestTod ? (' ' + bestTod.lbl + 's (' + wrP(bestTod.w, bestTod.g) + '%)') : '') + (wkDiff ? (' (+' + Math.abs(wkDiff) + '%)') : ''));\n" +
            "    return '<div class=\"bb-ins-card\">' +\n" +
            "        '<div class=\"bb-ins-sec\"><span>Session Fatigue Ladder (60m gap = new session)</span><span class=\"bb-ins-pill ' + peakSessCls + '\">' + esc(peakSessLbl) + '</span></div>' +\n" +
            "        ladderRows +\n" +
            "        '<div class=\"bb-ins-foot-row\">' +\n" +
            "          '<span>After Win: <strong class=\"' + (agg.afterWin.g ? wrC(awWr) : 'bb-enc-muted') + '\">' + (agg.afterWin.g ? awWr + '%' : '\u2014') + '</strong></span>' +\n" +
            "          '<span>After Loss: <strong class=\"' + (agg.afterLoss.g ? wrC(alWr) : 'bb-enc-muted') + '\">' + (agg.afterLoss.g ? (alWr + '%' + (alDiff !== null ? (' (' + (alDiff >= 0 ? '+' : '') + alDiff + '%)') : '')) : '\u2014') + '</strong></span>' +\n" +
            "          '<span>Current: <strong class=\"' + curStrCls + '\">' + curStrTxt + '</strong> \u00B7 Best <strong class=\"bb-enc-good\">' + (agg.bestWin ? 'W' + agg.bestWin : '\u2014') + '</strong> / Worst <strong class=\"bb-enc-bad\">' + (agg.worstLoss ? 'L' + agg.worstLoss : '\u2014') + '</strong></span>' +\n" +
            "        '</div>' +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-ins-card\">' +\n" +
            "        '<div class=\"bb-ins-sec\"><span>Recent ' + r20.length + ' Form &amp; Rolling 5-Game WR</span><span class=\"bb-ins-pill ' + pillC(wr20) + '\">' + w20 + 'W-' + (r20.length - w20) + 'L (' + wr20 + '%)' + (agg.curStreak.n ? (' \u00B7 ' + curStrTxt + ' Streak') : '') + '</span></div>' +\n" +
            "        ribbonHtml + sparkSvg +\n" +
            "      '</div>' +\n" +
            "      '<div class=\"bb-ins-2col\">' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Time of Day (Local)</span>' + todBadge + '</div>' + todRows + '</div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Weekday vs Weekend</span>' + wkBadge + '</div>' +\n" +
            "          '<div style=\"display:grid;grid-template-columns:1fr 1fr;gap:8px\">' +\n" +
            "            '<div class=\"bb-ins-inset\" style=\"border-top:3px solid #4ade80\"><div class=\"bb-enc-muted\">Weekday (Mon\u2013Fri)</div><div class=\"bb-enc-kpi-val ' + (wd.g ? wrC(wdWr) : 'bb-enc-muted') + '\">' + (wd.g ? wdWr + '%' : '\u2014') + '</div><div class=\"bb-enc-muted\">' + wd.w + 'W-' + (wd.g - wd.w) + 'L \u00B7 ' + wd.g + ' games</div><div class=\"bb-ins-track\"><div class=\"bb-ins-fill ' + (wd.g ? barC(wdWr) : 'mid') + '\" style=\"width:' + (wd.g ? wdWr : 0) + '%\"></div></div></div>' +\n" +
            "            '<div class=\"bb-ins-inset\" style=\"border-top:3px solid #38bdf8\"><div class=\"bb-enc-muted\">Weekend (Sat\u2013Sun)</div><div class=\"bb-enc-kpi-val ' + (we.g ? wrC(weWr) : 'bb-enc-muted') + '\">' + (we.g ? weWr + '%' : '\u2014') + '</div><div class=\"bb-enc-muted\">' + we.w + 'W-' + (we.g - we.w) + 'L \u00B7 ' + we.g + ' games</div><div class=\"bb-ins-track\"><div class=\"bb-ins-fill ' + (we.g ? barC(weWr) : 'mid') + '\" style=\"width:' + (we.g ? weWr : 0) + '%\"></div></div></div>' +\n" +
            "          '</div>' +\n" +
            "          '<div class=\"bb-ins-foot-row\"><span class=\"bb-enc-muted\">Best climb window:</span><strong class=\"bb-enc-good\">' + esc(bestClimbTxt) + '</strong></div>' +\n" +
            "        '</div>' +\n" +
            "      '</div>';\n" +
            "  };\n" +
            "  const insRenderPlay = (agg, nTel, nTot, archetype, avgSk, avgSd, avgTdp, avgCw, avgWk, avgSc, totPings, pingsPerG, fmtWl, fmtWlInt, wrP) => {\n" +
            "    /* Playstyle: 6-Axis Interactive Radar + Popover + Ping Personality + Combat, Vision & Econ Telemetry */\n" +
            "    const avgDeaths = agg.tel.dSum / nTot, avgKp = agg.tel.kpSum / nTot;\n" +
            "    const hasSr = agg.srN > 0;\n" +
            "    const objRate = hasSr ? ((agg.objs.ft.g + agg.objs.bar.g + agg.objs.grb.g) / (agg.srN * 1.8)) * 100 : 50;\n" +
            "    const visScore = hasSr ? ((agg.tel.srCw / agg.srN) * 14 + (agg.tel.srWk / agg.srN) * 8 + (agg.tel.srVs / agg.srN) * 0.5) : 50;\n" +
            "    const rTier = (v, na) => na ? { tier: 'N/A', tierCls: 'mid' } : (v >= 85 ? { tier: 'Dominant', tierCls: 'good' } : (v >= 65 ? { tier: 'Strong', tierCls: '' } : (v >= 45 ? { tier: 'Balanced', tierCls: 'mid' } : { tier: 'Low', tierCls: 'low' })));\n" +
            "    const aggV = Math.min(100, Math.round(avgSk * 35 + avgKp * 0.45));\n" +
            "    const mechV = Math.min(100, Math.round(avgSd * 2.6 + avgSk * 12));\n" +
            "    const objV = Math.min(100, Math.round(objRate));\n" +
            "    const survV = Math.max(15, Math.min(100, Math.round(100 - avgDeaths * 8.5)));\n" +
            "    const visV = Math.min(100, Math.round(visScore));\n" +
            "    const dmgV = Math.min(100, Math.round(avgTdp * 3.1));\n" +
            "    const avgKda = ((agg.tel.kSum + agg.tel.aSum) / Math.max(1, agg.tel.dSum)).toFixed(2);\n" +
            "    const deathDiff = (agg.insWins && agg.insLosses) ? ((agg.tel.dLSum / agg.insLosses) - (agg.tel.dWSum / agg.insWins)) : 0;\n" +
            "    const radarScores = [\n" +
            "      Object.assign({ label: 'Aggression', val: aggV }, rTier(aggV, false), {\n" +
            "        rows: [\n" +
            "          { k: 'Solo Kills', v: avgSk.toFixed(1) + '/g', sub: 'Best ' + agg.tel.sk.best },\n" +
            "          { k: 'Kill Participation', v: Math.round(avgKp) + '%', sub: 'avg' },\n" +
            "          { k: 'Outnumbered Kills', v: agg.tel.ok + ' total', sub: (agg.tel.ok / nTel).toFixed(1) + '/g' }\n" +
            "        ],\n" +
            "        note: 'Solo kills: ' + fmtWl(agg.tel.sk.wSum, agg.insWins) + '/g in wins vs ' + fmtWl(agg.tel.sk.lSum, agg.insLosses) + '/g in losses.'\n" +
            "      }),\n" +
            "      Object.assign({ label: 'Mechanics', val: mechV }, rTier(mechV, false), {\n" +
            "        rows: [\n" +
            "          { k: 'Skillshots Dodged', v: avgSd.toFixed(1) + '/g', sub: 'Best ' + agg.tel.sd.best },\n" +
            "          { k: 'Solo Kills', v: avgSk.toFixed(1) + '/g', sub: 'W ' + fmtWl(agg.tel.sk.wSum, agg.insWins) },\n" +
            "          { k: 'Summoner Casts', v: avgSc.toFixed(1) + '/g', sub: 'Best ' + agg.tel.sc.best }\n" +
            "        ],\n" +
            "        note: 'Dodged ' + fmtWl(agg.tel.sd.wSum, agg.insWins) + '/g in wins vs ' + fmtWl(agg.tel.sd.lSum, agg.insLosses) + '/g in losses.'\n" +
            "      }),\n" +
            "      Object.assign({ label: 'Objectives', val: objV, na: !hasSr }, rTier(objV, !hasSr), hasSr ? {\n" +
            "        rows: [\n" +
            "          { k: 'First Tower', v: Math.round((agg.objs.ft.g / agg.srN) * 100) + '%', sub: agg.objs.ft.g ? (wrP(agg.objs.ft.w, agg.objs.ft.g) + '% WR') : '0g' },\n" +
            "          { k: 'Baron Taken', v: Math.round((agg.objs.bar.g / agg.srN) * 100) + '%', sub: agg.objs.bar.g ? (wrP(agg.objs.bar.w, agg.objs.bar.g) + '% WR') : '0g' },\n" +
            "          { k: 'Voidgrubs (4+)', v: Math.round((agg.objs.grb.g / agg.srN) * 100) + '%', sub: agg.objs.grb.g ? (wrP(agg.objs.grb.w, agg.objs.grb.g) + '% WR') : '0g' }\n" +
            "        ],\n" +
            "        note: 'Scored across ' + agg.srN + ' SR games (' + agg.objs.drg.g + ' Dragon Souls).'\n" +
            "      } : {\n" +
            "        rows: [{ k: 'Tracked Mode', v: 'SR Only', sub: agg.total + 'g' }],\n" +
            "        note: 'Summoner\u2019s Rift objectives aren\u2019t tracked in ARAM or Arena.'\n" +
            "      }),\n" +
            "      Object.assign({ label: 'Survival', val: survV }, rTier(survV, false), {\n" +
            "        rows: [\n" +
            "          { k: 'Avg Deaths', v: avgDeaths.toFixed(1) + '/g', sub: 'W ' + fmtWl(agg.tel.dWSum, agg.insWins) + ' / L ' + fmtWl(agg.tel.dLSum, agg.insLosses) },\n" +
            "          { k: 'Avg KDA', v: avgKda, sub: (agg.tel.kSum / nTot).toFixed(1) + '/' + avgDeaths.toFixed(1) + '/' + (agg.tel.aSum / nTot).toFixed(1) },\n" +
            "          { k: '1-HP Escapes', v: agg.tel.hp1 + ' total', sub: agg.tel.zeroD + ' deathless' }\n" +
            "        ],\n" +
            "        note: deathDiff > 0.3 ? ('You average ' + deathDiff.toFixed(1) + ' fewer deaths in wins.') : 'Lower deaths per game raise your Survival score.'\n" +
            "      }),\n" +
            "      Object.assign({ label: 'Vision', val: visV, na: !hasSr }, rTier(visV, !hasSr), hasSr ? {\n" +
            "        rows: [\n" +
            "          { k: 'Vision Score', v: (agg.tel.srVs / agg.srN).toFixed(1) + '/g', sub: 'SR avg' },\n" +
            "          { k: 'Control Wards', v: (agg.tel.srCw / agg.srN).toFixed(1) + '/g', sub: 'Best ' + agg.tel.cw.best },\n" +
            "          { k: 'Wards Cleared', v: (agg.tel.srWk / agg.srN).toFixed(1) + '/g', sub: 'Best ' + agg.tel.wk.best }\n" +
            "        ],\n" +
            "        note: 'Control wards: ' + fmtWl(agg.tel.cw.wSum, agg.insWins) + '/g in wins vs ' + fmtWl(agg.tel.cw.lSum, agg.insLosses) + '/g in losses.'\n" +
            "      } : {\n" +
            "        rows: [{ k: 'Tracked Mode', v: 'SR Only', sub: agg.total + 'g' }],\n" +
            "        note: 'Vision score and wards aren\u2019t tracked in ARAM or Arena.'\n" +
            "      }),\n" +
            "      Object.assign({ label: 'Dmg Share', val: dmgV }, rTier(dmgV, false), {\n" +
            "        rows: [\n" +
            "          { k: 'Team Dmg Share', v: avgTdp.toFixed(1) + '%', sub: 'avg' },\n" +
            "          { k: 'Win vs Loss', v: fmtWl(agg.tel.tdp.wSum, agg.insWins, '%') + ' / ' + fmtWl(agg.tel.tdp.lSum, agg.insLosses, '%'), sub: 'W / L' },\n" +
            "          { k: 'Peak Game', v: agg.tel.tdp.best.toFixed(0) + '%', sub: agg.tel.tdp.bestC || 'Best' }\n" +
            "        ],\n" +
            "        note: avgTdp >= 26 ? 'Primary carry output \u2014 consistently leading team damage.' : 'Share of total champion damage dealt by your team.'\n" +
            "      })\n" +
            "    ];\n" +
            "    const pings = [\n" +
            "      { label: 'Enemy Missing (?)', sum: agg.tel.pm, col: '#f59e0b' },\n" +
            "      { label: 'On My Way', sum: agg.tel.po, col: '#38bdf8' },\n" +
            "      { label: 'Assist Me', sum: agg.tel.pa, col: '#4ade80' },\n" +
            "      { label: 'Danger / Retreat', sum: agg.tel.pd, col: '#fb7185' },\n" +
            "      { label: 'Push / Vision', sum: agg.tel.pp, col: '#c084fc' }\n" +
            "    ].sort((a, x) => x.sum - a.sum);\n" +
            "    const topPing = pings[0];\n" +
            "    const topPingPct = totPings ? Math.round((topPing.sum / totPings) * 100) : 0;\n" +
            "    const pingRows = pings.map(p => {\n" +
            "      const pg = p.sum / nTel;\n" +
            "      const pct = totPings ? Math.round((p.sum / totPings) * 100) : 0;\n" +
            "      return '<div class=\"bb-ins-ping-row\"><span style=\"font-size:11.5px;font-weight:600\">' + esc(p.label) + '</span><div class=\"bb-ins-track\" style=\"margin:0\"><div class=\"bb-ins-fill\" style=\"width:' + Math.min(100, pct * 2) + '%;background:' + p.col + '\"></div></div><strong style=\"text-align:right;font-size:11.5px\">' + pg.toFixed(1) + '/g</strong></div>';\n" +
            "    }).join('');\n" +
            "    const avgCs = agg.tel.cs.n ? (agg.tel.cs.sum / agg.tel.cs.n) : null;\n" +
            "    const avgGpm = agg.tel.gpm.n ? (agg.tel.gpm.sum / agg.tel.gpm.n) : null;\n" +
            "    const econNote = (agg.tel.cs.n < agg.total || agg.tel.gpm.n < agg.total) ? ('CS/Gold from ' + Math.min(agg.tel.cs.n, agg.tel.gpm.n) + '/' + agg.total + ' games \u00B7 ') : '';\n" +
            "    const dnaList = [\n" +
            "      { name: 'Solo Kills', val: avgSk.toFixed(1) + ' /g', w: fmtWl(agg.tel.sk.wSum, agg.insWins), l: fmtWl(agg.tel.sk.lSum, agg.insLosses), best: agg.tel.sk.best + ' in 1g', pct: Math.min(100, Math.round((avgSk / 3) * 100)) },\n" +
            "      { name: 'Skillshots Dodged', val: avgSd.toFixed(1) + ' /g', w: fmtWl(agg.tel.sd.wSum, agg.insWins), l: fmtWl(agg.tel.sd.lSum, agg.insLosses), best: agg.tel.sd.best + ' in 1g', pct: Math.min(100, Math.round((avgSd / 35) * 100)) },\n" +
            "      { name: 'Team Damage Share', val: avgTdp.toFixed(1) + '%', w: fmtWl(agg.tel.tdp.wSum, agg.insWins, '%'), l: fmtWl(agg.tel.tdp.lSum, agg.insLosses, '%'), best: agg.tel.tdp.best.toFixed(0) + '%' + (agg.tel.tdp.bestC ? ' (' + agg.tel.tdp.bestC + ')' : ''), pct: Math.min(100, Math.round((avgTdp / 35) * 100)) },\n" +
            "      { name: 'CS / min', val: avgCs !== null ? (avgCs.toFixed(1) + ' /m') : '\u2014', w: fmtWl(agg.tel.cs.wSum, agg.tel.cs.wN), l: fmtWl(agg.tel.cs.lSum, agg.tel.cs.lN), best: agg.tel.cs.n ? (agg.tel.cs.best.toFixed(1) + (agg.tel.cs.bestC ? ' (' + agg.tel.cs.bestC + ')' : '')) : '\u2014', pct: avgCs !== null ? Math.min(100, Math.round((avgCs / 10) * 100)) : 0 },\n" +
            "      { name: 'Gold / min', val: avgGpm !== null ? (Math.round(avgGpm) + ' /m') : '\u2014', w: fmtWlInt(agg.tel.gpm.wSum, agg.tel.gpm.wN), l: fmtWlInt(agg.tel.gpm.lSum, agg.tel.gpm.lN), best: agg.tel.gpm.n ? (Math.round(agg.tel.gpm.best) + (agg.tel.gpm.bestC ? ' (' + agg.tel.gpm.bestC + ')' : '')) : '\u2014', pct: avgGpm !== null ? Math.min(100, Math.round((avgGpm / 550) * 100)) : 0 },\n" +
            "      { name: 'Control Wards Bought', val: avgCw.toFixed(1) + ' /g', w: fmtWl(agg.tel.cw.wSum, agg.insWins), l: fmtWl(agg.tel.cw.lSum, agg.insLosses), best: agg.tel.cw.best + ' in 1g', pct: Math.min(100, Math.round((avgCw / 5) * 100)) },\n" +
            "      { name: 'Wards Cleared', val: avgWk.toFixed(1) + ' /g', w: fmtWl(agg.tel.wk.wSum, agg.insWins), l: fmtWl(agg.tel.wk.lSum, agg.insLosses), best: agg.tel.wk.best + ' in 1g', pct: Math.min(100, Math.round((avgWk / 7) * 100)) },\n" +
            "      { name: 'Flash / Summs Cast', val: avgSc.toFixed(1) + ' /g', w: fmtWl(agg.tel.sc.wSum, agg.insWins), l: fmtWl(agg.tel.sc.lSum, agg.insLosses), best: agg.tel.sc.best + ' in 1g', pct: Math.min(100, Math.round((avgSc / 10) * 100)) }\n" +
            "    ];\n" +
            "    const dnaCards = dnaList.map(m => '<div class=\"bb-ins-met\"><div class=\"bb-ins-met-head\"><span><strong>' + esc(m.name) + '</strong> <span class=\"bb-enc-muted\">\u00B7 Best: ' + esc(m.best) + '</span></span><span><strong class=\"bb-ins-accent\">' + esc(m.val) + '</strong> <span class=\"bb-enc-muted\">(W ' + esc(m.w) + ' / L ' + esc(m.l) + ')</span></span></div><div class=\"bb-ins-track\" style=\"margin-top:3px\"><div class=\"bb-ins-fill accent\" style=\"width:' + m.pct + '%\"></div></div></div>').join('');\n" +
            "    return {\n" +
            "      radarScores,\n" +
            "      html: '<div class=\"bb-ins-2col\">' +\n" +
            "          '<div class=\"bb-ins-card\" style=\"display:flex;flex-direction:column;align-items:center\"><div class=\"bb-ins-sec\" style=\"width:100%\"><span>Playstyle Radar</span><span class=\"bb-ins-pill\">' + esc(archetype) + '</span></div>' + insRadarSvg(radarScores) + '<div style=\"display:grid;grid-template-columns:1fr 1fr;gap:8px;width:100%;margin-top:6px\"><div class=\"bb-ins-inset\"><div class=\"bb-enc-muted\">Outnumbered Kills</div><strong style=\"font-size:14px\">' + agg.tel.ok + ' total</strong></div><div class=\"bb-ins-inset\"><div class=\"bb-enc-muted\">1-HP Escapes</div><strong style=\"font-size:14px\">' + agg.tel.hp1 + ' total</strong></div></div></div>' +\n" +
            "          '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Ping Personality</span><span class=\"bb-ins-pill\">' + pingsPerG.toFixed(1) + ' pings /g</span></div><div class=\"bb-enc-muted\" style=\"margin-bottom:8px\">' + (totPings ? (topPingPct + '% of your pings are <strong>' + esc(topPing.label) + '</strong> (' + (topPing.sum / nTel).toFixed(1) + '/g).') : 'No ping telemetry recorded in these games yet.') + '</div>' + pingRows + '</div>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Combat, Vision &amp; Econ Telemetry</span><span class=\"bb-enc-muted\">' + econNote + 'Win vs Loss avg</span></div><div class=\"bb-ins-dna-grid\">' + dnaCards + '</div></div>'\n" +
            "    };\n" +
            "  };\n" +
            "  const renderInsightsPanel = (prof) => {\n" +
            "    insHideRadarPop();\n" +
            "    const nav = document.querySelector('nav.page-tabs');\n" +
            "    if (!nav || !nav.parentElement) return;\n" +
            "    let panel = document.getElementById('bb-ins-panel');\n" +
            "    if (!panel) { panel = document.createElement('section'); panel.id = 'bb-ins-panel'; nav.insertAdjacentElement('afterend', panel); }\n" +
            "    const b = insGetBucket(prof.encKey);\n" +
            "    const agg = insAggregate(b.matches);\n" +
            "    if (insUi.selectedFormIdx < 0 || insUi.selectedFormIdx >= agg.recent20.length) insUi.selectedFormIdx = 0;\n" +
            "    updateInsightsTabBadge(prof);\n" +
            "    const wrP = (w, g) => g ? Math.round((w / g) * 100) : 0;\n" +
            "    const wrC = (p) => p >= 55 ? 'bb-enc-good' : (p < 48 ? 'bb-enc-bad' : 'bb-enc-mid');\n" +
            "    const barC = (p) => p >= 55 ? '' : (p < 48 ? 'bad' : 'mid');\n" +
            "    const pillC = (p) => p >= 55 ? 'good' : (p < 48 ? 'bad' : 'mid');\n" +
            "    const baseWr = wrP(agg.wins, agg.total);\n" +
            "    const pctScan = b.total > 0 ? Math.min(100, Math.round((b.done / b.total) * 100)) : 100;\n" +
            "    const scanHtml = b.scanning ? ('<div class=\"bb-enc-scan\"><span>Scanning Match-V5 telemetry <strong>' + b.done + ' / ' + (b.total || '?') + '</strong>\u2026</span><div class=\"bb-enc-track\"><div class=\"bb-enc-fill\" style=\"width:' + pctScan + '%\"></div></div><span class=\"bb-enc-muted\">Saving locally</span></div>') : (b.err ? '<div class=\"bb-enc-scan\"><span class=\"bb-enc-bad\">Scan warning: ' + esc(b.err) + '</span></div>' : '');\n" +
            "    const nTel = Math.max(1, agg.insN), nTot = Math.max(1, agg.total);\n" +
            "    const fmtWl = (sum, n, suf) => n ? ((sum / n).toFixed(1) + (suf || '')) : '\u2014';\n" +
            "    const fmtWlInt = (sum, n) => n ? String(Math.round(sum / n)) : '\u2014';\n" +
            "    const avgSk = agg.tel.sk.sum / nTel, avgSd = agg.tel.sd.sum / nTel, avgTdp = agg.tel.tdp.sum / nTel;\n" +
            "    const avgCw = agg.tel.cw.sum / nTel, avgWk = agg.tel.wk.sum / nTel, avgSc = agg.tel.sc.sum / nTel, avgVs = agg.tel.vs.sum / nTel;\n" +
            "    const totPings = agg.tel.pm + agg.tel.po + agg.tel.pa + agg.tel.pd + agg.tel.pp;\n" +
            "    const pingsPerG = totPings / nTel;\n" +
            "    const archetype = avgSk >= 1.5 ? 'Lane Bully' : (avgCw >= 3.2 || avgVs >= 40 ? 'Vision Tactician' : (avgTdp >= 26 ? 'Primary Carry' : (pingsPerG >= 24 ? 'Shotcaller' : 'Balanced Flex')));\n" +
            "    const peakWin = agg.durs.filter(d => d.g >= 2).sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g) || x.g - a.g)[0] || agg.durs.filter(d => d.g > 0).sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g) || x.g - a.g)[0] || agg.durs[1];\n" +
            "    const worstWin = agg.durs.filter(d => d.g >= 2).sort((a, x) => wrP(a.w, a.g) - wrP(x.w, x.g) || x.g - a.g)[0];\n" +
            "    const objList = [agg.objs.bar, agg.objs.drg, agg.objs.ft, agg.objs.fb, agg.objs.grb, agg.objs.fd];\n" +
            "    const topDriver = objList.filter(o => o.g >= 3).sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g))[0];\n" +
            "    const headline = !agg.total ? 'Scan matches to unlock Win Conditions, Champions, Habits, and Playstyle telemetry.' :\n" +
            "      (topDriver && worstWin && worstWin.label !== peakWin.label\n" +
            "        ? ('You win <span class=\"' + wrC(wrP(topDriver.w, topDriver.g)) + '\">' + wrP(topDriver.w, topDriver.g) + '%</span> with ' + esc(topDriver.name) + ', but drop to <span class=\"' + wrC(wrP(worstWin.w, worstWin.g)) + '\">' + wrP(worstWin.w, worstWin.g) + '%</span> in ' + esc(worstWin.label) + ' games.')\n" +
            "        : ('Overall <span class=\"' + wrC(baseWr) + '\">' + baseWr + '% WR</span> across ' + agg.total + ' games \u00B7 peak window is <strong>' + esc(peakWin.label) + '</strong> (' + wrP(peakWin.w, peakWin.g) + '%).'));\n" +
            "    const tabs = [\n" +
            "      { id: 'win', lbl: 'Win Conditions', svg: '<svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" aria-hidden=\"true\"><path d=\"M6 9H4.5a2.5 2.5 0 0 1 0-5H6\"/><path d=\"M18 9h1.5a2.5 2.5 0 0 0 0-5H18\"/><path d=\"M4 22h16\"/><path d=\"M18 2H6v7a6 6 0 0 0 12 0V2Z\"/></svg>' },\n" +
            "      { id: 'champs', lbl: 'Champions &amp; Roles', svg: '<svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" aria-hidden=\"true\"><path d=\"M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z\"/></svg>' },\n" +
            "      { id: 'habits', lbl: 'Habits &amp; Form', svg: '<svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" aria-hidden=\"true\"><circle cx=\"12\" cy=\"12\" r=\"10\"/><polyline points=\"12 6 12 12 16 14\"/></svg>' },\n" +
            "      { id: 'play', lbl: 'Playstyle', svg: '<svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" aria-hidden=\"true\"><path d=\"M22 12h-4l-3 9L9 3l-3 9H2\"/></svg>' }\n" +
            "    ];\n" +
            "    const subnavHtml = '<div class=\"bb-ins-subnav\" role=\"tablist\" aria-label=\"Insights sections\">' + tabs.map(t => '<button type=\"button\" role=\"tab\" aria-selected=\"' + (insUi.sub === t.id) + '\" class=\"' + (insUi.sub === t.id ? 'active' : '') + '\" data-ins-sub=\"' + t.id + '\">' + t.svg + t.lbl + '</button>').join('') + '</div>';\n" +
            "    /* 1C: Hero Ribbon Integration (Side Split in Tile 3) */\n" +
            "    const blueG = agg.sideSplit.blue.g, blueW = agg.sideSplit.blue.w, blueWr = wrP(blueW, blueG);\n" +
            "    const redG = agg.sideSplit.red.g, redW = agg.sideSplit.red.w, redWr = wrP(redW, redG);\n" +
            "    const sideDiff = blueWr - redWr;\n" +
            "    const sideBadge = (blueG > 0 && redG > 0)\n" +
            "      ? ('<span class=\"bb-ins-pill ' + (sideDiff > 0 ? 'mid' : (sideDiff < 0 ? 'bad' : '')) + '\">' + (sideDiff > 0 ? ('+' + sideDiff + '% Blue') : (sideDiff < 0 ? ('+' + Math.abs(sideDiff) + '% Red') : 'Even')) + '</span>')\n" +
            "      : '<span class=\"bb-enc-muted\">Click side</span>';\n" +
            "    const covSub = agg.covCount < agg.total ? (agg.covCount + '/' + agg.total + ' matches with full telemetry') : (agg.total + ' matches with full telemetry');\n" +
            "    const heroHtml =\n" +
            "      '<div class=\"bb-ins-hero\">' +\n" +
            "        '<div class=\"bb-ins-hero-banner\"><div class=\"bb-ins-sec\" style=\"margin:0\">Primary Win Signal</div><div style=\"font-size:13px;font-weight:700;line-height:1.35\">' + headline + '</div><div class=\"bb-enc-muted\">' + agg.wins + 'W-' + (agg.total - agg.wins) + 'L (' + baseWr + '% WR) \u00B7 ' + covSub + '</div></div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\" style=\"margin:0\">Peak Window</div><div class=\"bb-enc-kpi-val ' + (peakWin.g ? wrC(wrP(peakWin.w, peakWin.g)) : 'bb-enc-muted') + '\">' + esc(peakWin.label) + '</div><div class=\"bb-enc-kpi-sub\">' + (peakWin.g ? (wrP(peakWin.w, peakWin.g) + '% WR \u00B7 ' + peakWin.w + 'W-' + (peakWin.g - peakWin.w) + 'L') : 'No games yet') + '</div></div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\" style=\"margin:0\">Playstyle DNA</div><div class=\"bb-enc-kpi-val bb-ins-accent\">' + esc(archetype) + '</div><div class=\"bb-enc-kpi-sub\">' + avgSk.toFixed(1) + ' solo kills \u00B7 ' + pingsPerG.toFixed(1) + ' pings/g</div></div>' +\n" +
            "        '<div class=\"bb-ins-card\">' +\n" +
            "          '<div class=\"bb-ins-sec\" style=\"margin:0\"><span>Side Split</span>' + sideBadge + '</div>' +\n" +
            "          '<div class=\"bb-hero-split-btns\">' +\n" +
            "            '<button type=\"button\" class=\"bb-hero-split-btn blue ' + (insUi.side === 'B' ? 'active' : '') + '\" data-toggle-side=\"B\" title=\"Blue Side: ' + blueW + 'W-' + (blueG - blueW) + 'L\"><div style=\"font-size:9.5px;color:#38bdf8;font-weight:700\">BLUE</div><div style=\"display:flex;align-items:baseline;justify-content:space-between;gap:4px\"><strong class=\"' + (blueG ? wrC(blueWr) : 'bb-enc-muted') + '\" style=\"font-size:14px\">' + (blueG ? blueWr + '%' : '\u2014') + '</strong><span class=\"bb-enc-muted\" style=\"font-size:9.5px\">' + blueW + '-' + (blueG - blueW) + '</span></div></button>' +\n" +
            "            '<button type=\"button\" class=\"bb-hero-split-btn red ' + (insUi.side === 'R' ? 'active' : '') + '\" data-toggle-side=\"R\" title=\"Red Side: ' + redW + 'W-' + (redG - redW) + 'L\"><div style=\"font-size:9.5px;color:#fb7185;font-weight:700\">RED</div><div style=\"display:flex;align-items:baseline;justify-content:space-between;gap:4px\"><strong class=\"' + (redG ? wrC(redWr) : 'bb-enc-muted') + '\" style=\"font-size:14px\">' + (redG ? redWr + '%' : '\u2014') + '</strong><span class=\"bb-enc-muted\" style=\"font-size:9.5px\">' + redW + '-' + (redG - redW) + '</span></div></button>' +\n" +
            "          '</div>' +\n" +
            "        '</div>' +\n" +
            "      '</div>';\n" +
            "    /* Global Slice Bar */\n" +
            "    const qBtns = ['ALL'].concat(agg.queues).map(q => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.queue === q ? 'active' : '') + '\" data-ins-q=\"' + esc(q) + '\">' + (q === 'ALL' ? 'All Queues' : esc(q)) + '</button>').join('');\n" +
            "    const sBtns = [['ALL', 'Both Sides'], ['B', 'Blue'], ['R', 'Red']].map(s => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.side === s[0] ? 'active' : '') + '\" data-ins-side=\"' + s[0] + '\">' + s[1] + '</button>').join('');\n" +
            "    const wBtns = [['20', 'Last 20'], ['50', 'Last 50'], ['ALL', 'All (' + agg.allCount + ')']].map(w => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.win === w[0] ? 'active' : '') + '\" data-ins-win=\"' + w[0] + '\">' + w[1] + '</button>').join('');\n" +
            "    const roleOpts = '<option value=\"ALL\">All Roles</option>' + agg.roles.map(r => '<option value=\"' + esc(r[0]) + '\"' + (insUi.role === r[0] ? ' selected' : '') + '>' + esc(r[0]) + ' (' + r[1] + 'g)</option>').join('');\n" +
            "    const champSlice = agg.champs.slice(0, 40);\n" +
            "    if (insUi.champ !== 'ALL' && !champSlice.some(c => c[0] === insUi.champ)) {\n" +
            "      const found = agg.champs.find(c => c[0] === insUi.champ);\n" +
            "      champSlice.push(found || [insUi.champ, 0]);\n" +
            "    }\n" +
            "    const champOpts = '<option value=\"ALL\">All Champions</option>' + champSlice.map(c => '<option value=\"' + esc(c[0]) + '\"' + (insUi.champ === c[0] ? ' selected' : '') + '>' + esc(c[0]) + ' (' + c[1] + 'g)</option>').join('');\n" +
            "    const filterHtml =\n" +
            "      '<div class=\"bb-enc-bar\" style=\"margin-bottom:0\">' +\n" +
            "        '<div class=\"bb-enc-grp\">' + qBtns + '</div>' +\n" +
            "        '<div class=\"bb-enc-grp\">' + sBtns + '<span class=\"bb-enc-sep\"></span>' + wBtns + '<select class=\"bb-enc-select\" id=\"bb-ins-role\" aria-label=\"Filter role\">' + roleOpts + '</select><select class=\"bb-enc-select\" id=\"bb-ins-champ\" aria-label=\"Filter champion\">' + champOpts + '</select></div>' +\n" +
            "      '</div>';\n" +
            "    const teamFfPct = agg.insN ? Math.round((agg.teamFf / agg.insN) * 100) : 0;\n" +
            "    const enemyFfPct = agg.insN ? Math.round((agg.enemyFf / agg.insN) * 100) : 0;\n" +
            "    let bodyHtml = '', activeRadarScores = null;\n" +
            "    if (!agg.total) {\n" +
            "      bodyHtml = '<div class=\"bb-ins-card bb-enc-muted\" style=\"padding:26px;text-align:center\">' + (b.scanning ? 'Loading Match-V5 telemetry\u2026' : 'No non-remake matches match these filters. Try widening Queue, Side, Role, or Champion.') + '</div>';\n" +
            "    } else if (insUi.sub === 'win') {\n" +
            "      bodyHtml = insRenderWin(agg, baseWr, teamFfPct, enemyFfPct, objList, wrP, wrC, barC);\n" +
            "    } else if (insUi.sub === 'champs') {\n" +
            "      bodyHtml = insRenderChamps(agg, b, wrP, wrC, barC);\n" +
            "    } else if (insUi.sub === 'habits') {\n" +
            "      bodyHtml = insRenderHabits(agg, baseWr, wrP, wrC, barC, pillC);\n" +
            "    } else {\n" +
            "      const play = insRenderPlay(agg, nTel, nTot, archetype, avgSk, avgSd, avgTdp, avgCw, avgWk, avgSc, totPings, pingsPerG, fmtWl, fmtWlInt, wrP);\n" +
            "      bodyHtml = play.html;\n" +
            "      activeRadarScores = play.radarScores;\n" +
            "    }\n" +
            "    const storedTotal = Object.keys(b.matches).length;\n" +
            "    panel.innerHTML = scanHtml + subnavHtml + heroHtml + filterHtml + bodyHtml +\n" +
            "      '<div class=\"bb-enc-foot\" style=\"margin-top:0\"><span class=\"bb-enc-muted\">Local history (insights.json): <strong>' + storedTotal + '</strong> matches saved for this profile</span><div class=\"bb-enc-grp\"><button type=\"button\" class=\"bb-link-btn\" id=\"bb-ins-rescan\">Rescan Blitz</button><span class=\"bb-enc-muted\">\u00B7</span><button type=\"button\" class=\"bb-link-btn\" id=\"bb-ins-openfile\">Open local file</button></div></div>';\n" +
            "    panel.querySelectorAll('[data-ins-sub]').forEach(btn => { btn.onclick = () => { insUi.sub = btn.dataset.insSub; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-ins-q]').forEach(btn => { btn.onclick = () => { insUi.queue = btn.dataset.insQ; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-ins-side]').forEach(btn => { btn.onclick = () => { insUi.side = btn.dataset.insSide; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-toggle-side]').forEach(btn => { btn.onclick = () => { const s = btn.dataset.toggleSide; insUi.side = insUi.side === s ? 'ALL' : s; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-ins-win]').forEach(btn => { btn.onclick = () => { insUi.win = btn.dataset.insWin; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-role-pill]').forEach(btn => { btn.onclick = () => { const r = btn.dataset.rolePill; insUi.role = (insUi.role === r && r !== 'ALL') ? 'ALL' : r; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-champ-sort]').forEach(btn => { btn.onclick = () => { insUi.champSort = btn.dataset.champSort; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-exp-champ]').forEach(row => {\n" +
            "      const toggle = () => { const c = row.dataset.expChamp; insUi.expandedChamp = insUi.expandedChamp === c ? '' : c; renderInsightsPanel(prof); };\n" +
            "      row.onclick = (e) => { if (e.target.closest('[data-filter-champ]')) return; toggle(); };\n" +
            "      row.onkeydown = (e) => { if ((e.key === 'Enter' || e.key === ' ') && !e.target.closest('[data-filter-champ]')) { e.preventDefault(); toggle(); } };\n" +
            "    });\n" +
            "    panel.querySelectorAll('[data-filter-champ]').forEach(btn => { btn.onclick = (e) => { e.stopPropagation(); const c = btn.dataset.filterChamp; insUi.champ = insUi.champ === c ? 'ALL' : c; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-form-idx]').forEach(btn => { btn.onclick = () => { insUi.selectedFormIdx = Number(btn.dataset.formIdx); renderInsightsPanel(prof); }; });\n" +
            "    const rs = panel.querySelector('#bb-ins-role'); if (rs) rs.onchange = (e) => { insUi.role = e.target.value; renderInsightsPanel(prof); };\n" +
            "    const cs = panel.querySelector('#bb-ins-champ'); if (cs) cs.onchange = (e) => { insUi.champ = e.target.value; renderInsightsPanel(prof); };\n" +
            "    const bf = panel.querySelector('#bb-ins-backfill'); if (bf) bf.onclick = () => insStartScan(prof, true);\n" +
            "    const rb = panel.querySelector('#bb-ins-rescan'); if (rb) rb.onclick = () => insStartScan(prof, true);\n" +
            "    const of = panel.querySelector('#bb-ins-openfile'); if (of) of.onclick = () => sendAction('openInsightsFile', '');\n" +
            "    if (activeRadarScores) insBindRadarPopover(panel, activeRadarScores);\n" +
            "  };\n" +
            "  const setInsightsActive = (active, prof) => {\n" +
            "    if (active && encUi.active) setEncountersActive(false, null);\n" +
            "    insUi.active = active;\n" +
            "    bbToggleProfileTab(active, 'bb-ins-tab-btn', 'bb-ins-panel');\n" +
            "    if (!active) { insHideRadarPop(); return; }\n" +
            "    if (prof) {\n" +
            "      insUi.profileKey = prof.encKey;\n" +
            "      const b = insGetBucket(prof.encKey);\n" +
            "      renderInsightsPanel(prof);\n" +
            "      if (!b.loadedLocal) { b.loadedLocal = true; sendAction('loadInsights', prof.encKey); }\n" +
            "      else if (b.localReady) insStartScan(prof, false);\n" +
            "    }\n" +
            "  };\n" +
            "  window.__blitzBlockInsights = (payload) => {\n" +
            "    if (!payload || !payload.profileKey) return;\n" +
            "    const b = insGetBucket(payload.profileKey);\n" +
            "    const m = payload.matches || {};\n" +
            "    for (const k of Object.keys(m)) {\n" +
            "      if (!b.matches[k]) b.matches[k] = m[k];\n" +
            "      else {\n" +
            "        for (const fk of Object.keys(m[k] || {})) {\n" +
            "          if (b.matches[k][fk] === undefined || b.matches[k][fk] === null) b.matches[k][fk] = m[k][fk];\n" +
            "        }\n" +
            "      }\n" +
            "    }\n" +
            "    b.localReady = true;\n" +
            "    b._defCntLen = -1;\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (prof && prof.encKey === payload.profileKey) {\n" +
            "      updateInsightsTabBadge(prof);\n" +
            "      if (insUi.active) {\n" +
            "        renderInsightsPanel(prof);\n" +
            "        if (!b.scanned) insStartScan(prof, false);\n" +
            "      }\n" +
            "    }\n" +
            "  };\n" +
            "  window.__blitzBlockInsightsSaved = (profileKey) => {\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (prof && prof.encKey === profileKey) {\n" +
            "      updateInsightsTabBadge(prof);\n" +
            "      if (insUi.active) renderInsightsPanel(prof);\n" +
            "    }\n" +
            "  };\n" +
            "  const ensureInsightsTab = () => {\n" +
            "    if (state.adOnly) {\n" +
            "      if (insUi.active) setInsightsActive(false, null);\n" +
            "      const ex = document.getElementById('bb-ins-tab-li'); if (ex) ex.remove();\n" +
            "      const p = document.getElementById('bb-ins-panel'); if (p) p.remove();\n" +
            "      return;\n" +
            "    }\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (location.pathname !== insUi.lastPath) {\n" +
            "      insUi.lastPath = location.pathname;\n" +
            "      if (insUi.active) setInsightsActive(false, null);\n" +
            "      insUi.queue = 'ALL'; insUi.side = 'ALL'; insUi.role = 'ALL'; insUi.champ = 'ALL';\n" +
            "      insUi.expandedChamp = ''; insUi.selectedFormIdx = 0;\n" +
            "    }\n" +
            "    if (!prof) { const ex = document.getElementById('bb-ins-tab-li'); if (ex) ex.remove(); const p = document.getElementById('bb-ins-panel'); if (p) p.remove(); return; }\n" +
            "    const nav = document.querySelector('nav.page-tabs');\n" +
            "    const ul = nav && nav.querySelector('ul');\n" +
            "    if (!ul) return;\n" +
            "    let li = document.getElementById('bb-ins-tab-li');\n" +
            "    if (!li) {\n" +
            "      const sampleLi = ul.querySelector('li');\n" +
            "      const sampleTab = ul.querySelector('a.page-tab, button.page-tab');\n" +
            "      li = document.createElement('li'); li.id = 'bb-ins-tab-li';\n" +
            "      if (sampleLi) li.className = sampleLi.className;\n" +
            "      const btn = document.createElement('button'); btn.type = 'button'; btn.id = 'bb-ins-tab-btn';\n" +
            "      btn.className = sampleTab ? sampleTab.className.replace(/\\bcurrent\\b/g, '').trim() : 'type-form--tab page-tab';\n" +
            "      btn.innerHTML = bbTabHtml('Insights', 'bb-ins-tab-count');\n" +
            "      btn.onclick = (e) => {\n" +
            "        e.preventDefault(); e.stopPropagation();\n" +
            "        const cur = parseProfilePath(location.pathname || '');\n" +
            "        if (cur) setInsightsActive(true, cur);\n" +
            "      };\n" +
            "      li.append(btn);\n" +
            "      ul.append(li);\n" +
            "    } else if (!li.isConnected) { ul.append(li); }\n" +
            "    if (!ul.dataset.bbInsHooked) {\n" +
            "      ul.dataset.bbInsHooked = '1';\n" +
            "      ul.addEventListener('click', (e) => {\n" +
            "        if (insUi.active && e.target.closest('a.page-tab, button.page-tab') && !e.target.closest('#bb-ins-tab-btn')) setInsightsActive(false, null);\n" +
            "      }, true);\n" +
            "    }\n" +
            "    const b = insGetBucket(prof.encKey);\n" +
            "    if (!b.loadedLocal) { b.loadedLocal = true; sendAction('loadInsights', prof.encKey); }\n" +
            "    updateInsightsTabBadge(prof);\n" +
            "    if (insUi.active && !document.getElementById('bb-ins-panel')) setInsightsActive(true, prof);\n" +
            "  };\n";
    }
}
