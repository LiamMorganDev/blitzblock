internal static class BlitzBlockInsightsUi
{
    internal static string Css()
    {
        return
            /* Profile Insights tab (1A Sub-pills + 2A Hero Banner + 3A Duration & Objectives + 4A+4B Radar, Pings & Combat DNA + 5D Full Slice Bar) */
            "#bb-ins-panel {\n" +
            "  margin-top: 14px; display: flex; flex-direction: column; gap: 12px;\n" +
            "  color: hsla(var(--shade0-hsl, 264deg 40% 96%) / 1);\n" +
            "  font: 12.5px/1.45 \"Segoe UI\", Inter, system-ui, sans-serif; font-variant-numeric: tabular-nums;\n" +
            "}\n" +
            "#bb-ins-panel * { box-sizing: border-box; }\n" +
            ".bb-ins-subnav {\n" +
            "  display: inline-flex; align-items: center; gap: 4px; padding: 3px; align-self: flex-start;\n" +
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
            ".bb-ins-hero {\n" +
            "  display: grid; grid-template-columns: 1.7fr 1fr 1fr 1fr; gap: 10px;\n" +
            "}\n" +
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
            "  display: flex; align-items: center; justify-content: space-between; gap: 8px;\n" +
            "}\n" +
            ".bb-ins-accent { color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-ins-2col { display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); gap: 12px; align-items: start; }\n" +
            ".bb-ins-2col-wide { display: grid; grid-template-columns: 1.1fr 1.25fr; gap: 12px; align-items: start; }\n" +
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
            ".bb-ins-dna-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 10px 16px; }\n" +
            "@media (max-width: 720px) { .bb-ins-dna-grid { grid-template-columns: 1fr; } }\n" +
            ".bb-ins-met { display: flex; flex-direction: column; gap: 4px; padding: 8px 10px; border-radius: 9px; background: hsla(var(--shade8-hsl, 256deg 38% 9%) / 1); border: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 1); }\n" +
            ".bb-ins-met-head { display: flex; align-items: baseline; justify-content: space-between; gap: 8px; flex-wrap: wrap; }\n" +
            ".bb-ins-ping-row { display: grid; grid-template-columns: 118px minmax(0, 1fr) 52px; gap: 8px; align-items: center; padding: 5px 0; }\n" +
            ".bb-ins-pill { display: inline-flex; align-items: center; gap: 4px; padding: 2px 7px; border-radius: 5px; font-size: 10px; font-weight: 700; background: hsla(var(--primary-hsl, 266deg 100% 79%) / 0.16); color: hsla(var(--primary-hsl, 266deg 100% 79%) / 1); }\n" +
            ".bb-ins-foot-row { display: flex; justify-content: space-between; gap: 8px; flex-wrap: wrap; margin-top: 10px; padding-top: 8px; border-top: 1px solid hsla(var(--shade5-hsl, 258deg 28% 22%) / 0.7); font-size: 11px; }\n" +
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
            "@media (prefers-reduced-motion: reduce) { .bb-ins-subnav button, .bb-ins-rspoke, .bb-ins-rnode-halo, .bb-ins-rnode-dot, .bb-ins-rlabel-name, .bb-ins-rlabel-num, #bb-ins-rpop { transition: none !important; } }\n";
    }

    internal static string Script()
    {
        return
            "  // --- Profile Insights Tab (1A Sub-pills · 2A Hero · 3A Win Conditions · 4A+4B Radar + Pings + Combat DNA · 5D Full Slice Bar) ---\n" +
            "  const insStore = Object.create(null);\n" +
            "  const insUi = { active: false, profileKey: '', sub: 'win', queue: 'ALL', side: 'ALL', win: 'ALL', role: 'ALL', champ: 'ALL', lastPath: '' };\n" +
            "  const insGetBucket = (key) => {\n" +
            "    if (!insStore[key]) insStore[key] = { matches: Object.create(null), loadedLocal: false, localReady: false, scanned: false, scanning: false, done: 0, total: 0, err: '' };\n" +
            "    return insStore[key];\n" +
            "  };\n" +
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
            "    return {\n" +
            "      id: matchId, t: Number(info.gameCreation || 0), d: dur, q: qId, m: String(info.gameMode || ''), rm: remake,\n" +
            "      c: String(me.championName || 'Unknown'), r: encNormRole(me.teamPosition || me.individualPosition, qName),\n" +
            "      w: Boolean(me.win), k, de, a, kp: Math.min(100, Math.round(((k + a) / Math.max(1, teamKills)) * 100)),\n" +
            "      side: me.teamId === 100 ? 'B' : (me.teamId === 200 ? 'R' : ''),\n" +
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
            "  };\n" +
            "  const insStartScan = (prof, force) => bbScanProfileMatches(prof, insGetBucket(prof.encKey), insExtractRecord, 'saveInsights', () => { if (insUi.active && insUi.profileKey === prof.encKey) renderInsightsPanel(prof); }, force);\n" +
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
            "    let list = all.filter(m => {\n" +
            "      if (insUi.queue !== 'ALL' && encQueueName(m.q, m.m) !== insUi.queue) return false;\n" +
            "      if (insUi.role !== 'ALL' && (m.r || 'FILL') !== insUi.role) return false;\n" +
            "      if (insUi.champ !== 'ALL' && (m.c || 'Unknown') !== insUi.champ) return false;\n" +
            "      if (insUi.side !== 'ALL' && m.side !== insUi.side) return false;\n" +
            "      return true;\n" +
            "    });\n" +
            "    if (insUi.win === '20') list = list.slice(0, 20);\n" +
            "    else if (insUi.win === '50') list = list.slice(0, 50);\n" +
            "    const total = list.length;\n" +
            "    let wins = 0, durSum = 0, insN = 0, insWins = 0, insLosses = 0, srN = 0;\n" +
            "    const durs = [\n" +
            "      { label: '<20m', w: 0, g: 0 },\n" +
            "      { label: '20\u201330m', w: 0, g: 0 },\n" +
            "      { label: '30\u201340m', w: 0, g: 0 },\n" +
            "      { label: '40m+', w: 0, g: 0 }\n" +
            "    ];\n" +
            "    const objs = {\n" +
            "      ft: { name: 'First Tower', w: 0, g: 0 },\n" +
            "      bar: { name: 'Baron Taken', w: 0, g: 0 },\n" +
            "      drg: { name: 'Dragon Soul', w: 0, g: 0 },\n" +
            "      fb: { name: 'First Blood', w: 0, g: 0 },\n" +
            "      grb: { name: 'Voidgrubs (4+)', w: 0, g: 0 },\n" +
            "      blue: { name: 'Blue Side', w: 0, g: 0 },\n" +
            "      red: { name: 'Red Side', w: 0, g: 0 }\n" +
            "    };\n" +
            "    let teamFf = 0, enemyFf = 0, comebacks = 0;\n" +
            "    const tel = {\n" +
            "      sk: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      sd: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      tdp: { sum: 0, wSum: 0, lSum: 0, best: 0, bestC: '' },\n" +
            "      cw: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      wk: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      sc: { sum: 0, wSum: 0, lSum: 0, best: 0 },\n" +
            "      vs: { sum: 0 }, srCw: 0, srWk: 0, srVs: 0, dSum: 0, dWSum: 0, dLSum: 0, kSum: 0, aSum: 0, zeroD: 0, kpSum: 0, ok: 0, hp1: 0,\n" +
            "      pm: 0, po: 0, pa: 0, pd: 0, pp: 0\n" +
            "    };\n" +
            "    for (const m of list) {\n" +
            "      const w = Boolean(m.w);\n" +
            "      const qn = encQueueName(m.q, m.m);\n" +
            "      const isSr = qn !== 'ARAM' && qn !== 'Arena';\n" +
            "      if (w) wins++;\n" +
            "      const dm = (m.d || 0) / 60;\n" +
            "      durSum += dm;\n" +
            "      const di = dm < 20 ? 0 : (dm < 30 ? 1 : (dm < 40 ? 2 : 3));\n" +
            "      durs[di].g++; if (w) durs[di].w++;\n" +
            "      const mDe = Number(m.de || 0);\n" +
            "      tel.dSum += mDe; tel.kSum += Number(m.k || 0); tel.aSum += Number(m.a || 0); tel.kpSum += Number(m.kp || 0);\n" +
            "      if (w) tel.dWSum += mDe; else tel.dLSum += mDe;\n" +
            "      if (mDe === 0) tel.zeroD++;\n" +
            "      insN++;\n" +
            "      if (isSr) { srN++; tel.srCw += Number(m.cw || 0); tel.srWk += Number(m.wk || 0); tel.srVs += Number(m.vs || 0); }\n" +
            "      if (w) insWins++; else insLosses++;\n" +
            "      if (m.ft) { objs.ft.g++; if (w) objs.ft.w++; }\n" +
            "      if (Number(m.bar || 0) > 0) { objs.bar.g++; if (w) objs.bar.w++; }\n" +
            "      if (Number(m.drg || 0) >= 4) { objs.drg.g++; if (w) objs.drg.w++; }\n" +
            "      if (m.fb) { objs.fb.g++; if (w) objs.fb.w++; }\n" +
            "      if (Number(m.grb || 0) >= 4) { objs.grb.g++; if (w) objs.grb.w++; }\n" +
            "      if (m.side === 'B') { objs.blue.g++; if (w) objs.blue.w++; }\n" +
            "      else if (m.side === 'R') { objs.red.g++; if (w) objs.red.w++; }\n" +
            "      if (m.ff) { if (w) enemyFf++; else teamFf++; }\n" +
            "      if (m.cb) comebacks++;\n" +
            "      const addTel = (k, v) => {\n" +
            "        const n = Number(v || 0);\n" +
            "        tel[k].sum += n; if (w) tel[k].wSum += n; else tel[k].lSum += n;\n" +
            "        if (n > tel[k].best) { tel[k].best = n; if (k === 'tdp') tel[k].bestC = m.c || ''; }\n" +
            "      };\n" +
            "      addTel('sk', m.sk); addTel('sd', m.sd); addTel('tdp', m.tdp); addTel('cw', m.cw); addTel('wk', m.wk); addTel('sc', m.sc);\n" +
            "      tel.vs.sum += Number(m.vs || 0);\n" +
            "      tel.ok += Number(m.ok || 0); tel.hp1 += Number(m.hp1 || 0);\n" +
            "      tel.pm += Number(m.pm || 0); tel.po += Number(m.po || 0); tel.pa += Number(m.pa || 0); tel.pd += Number(m.pd || 0); tel.pp += Number(m.pp || 0);\n" +
            "    }\n" +
            "    return { total, wins, allCount: all.length, insN, insWins, insLosses, srN, avgDur: total ? durSum / total : 0, durs, objs, teamFf, enemyFf, comebacks, tel, queues, roles, champs };\n" +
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
            "  const renderInsightsPanel = (prof) => {\n" +
            "    insHideRadarPop();\n" +
            "    const nav = document.querySelector('nav.page-tabs');\n" +
            "    if (!nav || !nav.parentElement) return;\n" +
            "    let panel = document.getElementById('bb-ins-panel');\n" +
            "    if (!panel) { panel = document.createElement('section'); panel.id = 'bb-ins-panel'; nav.insertAdjacentElement('afterend', panel); }\n" +
            "    const b = insGetBucket(prof.encKey);\n" +
            "    const agg = insAggregate(b.matches);\n" +
            "    const badge = document.getElementById('bb-ins-tab-count');\n" +
            "    if (badge && agg.allCount > 0) { badge.textContent = agg.allCount + 'g'; badge.style.display = 'inline-flex'; }\n" +
            "    const wrP = (w, g) => g ? Math.round((w / g) * 100) : 0;\n" +
            "    const wrC = (p) => p >= 55 ? 'bb-enc-good' : (p < 48 ? 'bb-enc-bad' : 'bb-enc-mid');\n" +
            "    const barC = (p) => p >= 55 ? '' : (p < 48 ? 'bad' : 'mid');\n" +
            "    const baseWr = wrP(agg.wins, agg.total);\n" +
            "    const pctScan = b.total > 0 ? Math.min(100, Math.round((b.done / b.total) * 100)) : 100;\n" +
            "    const scanHtml = b.scanning ? ('<div class=\"bb-enc-scan\"><span>Scanning Match-V5 telemetry <strong>' + b.done + ' / ' + (b.total || '?') + '</strong>\u2026</span><div class=\"bb-enc-track\"><div class=\"bb-enc-fill\" style=\"width:' + pctScan + '%\"></div></div><span class=\"bb-enc-muted\">Saving locally</span></div>') : (b.err ? '<div class=\"bb-enc-scan\"><span class=\"bb-enc-bad\">Scan warning: ' + esc(b.err) + '</span></div>' : '');\n" +
            "    const nTel = Math.max(1, agg.insN), nTot = Math.max(1, agg.total);\n" +
            "    const fmtWl = (sum, n, suf) => n ? ((sum / n).toFixed(1) + (suf || '')) : '\u2014';\n" +
            "    const avgSk = agg.tel.sk.sum / nTel, avgSd = agg.tel.sd.sum / nTel, avgTdp = agg.tel.tdp.sum / nTel;\n" +
            "    const avgCw = agg.tel.cw.sum / nTel, avgWk = agg.tel.wk.sum / nTel, avgSc = agg.tel.sc.sum / nTel, avgVs = agg.tel.vs.sum / nTel;\n" +
            "    const totPings = agg.tel.pm + agg.tel.po + agg.tel.pa + agg.tel.pd + agg.tel.pp;\n" +
            "    const pingsPerG = totPings / nTel;\n" +
            "    const archetype = avgSk >= 1.5 ? 'Lane Bully' : (avgCw >= 3.2 || avgVs >= 40 ? 'Vision Tactician' : (avgTdp >= 26 ? 'Primary Carry' : (pingsPerG >= 24 ? 'Shotcaller' : 'Balanced Flex')));\n" +
            "    const peakWin = agg.durs.filter(d => d.g >= 2).sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g) || x.g - a.g)[0] || agg.durs[1];\n" +
            "    const worstWin = agg.durs.filter(d => d.g >= 2).sort((a, x) => wrP(a.w, a.g) - wrP(x.w, x.g) || x.g - a.g)[0];\n" +
            "    const objList = [agg.objs.ft, agg.objs.bar, agg.objs.drg, agg.objs.fb, agg.objs.grb];\n" +
            "    const topDriver = objList.filter(o => o.g >= 3).sort((a, x) => wrP(x.w, x.g) - wrP(a.w, a.g))[0];\n" +
            "    const headline = !agg.total ? 'Scan matches to unlock Win Conditions and Playstyle telemetry.' :\n" +
            "      (topDriver && worstWin && worstWin.label !== peakWin.label\n" +
            "        ? ('You win <span class=\"' + wrC(wrP(topDriver.w, topDriver.g)) + '\">' + wrP(topDriver.w, topDriver.g) + '%</span> with ' + esc(topDriver.name) + ', but drop to <span class=\"' + wrC(wrP(worstWin.w, worstWin.g)) + '\">' + wrP(worstWin.w, worstWin.g) + '%</span> in ' + esc(worstWin.label) + ' games.')\n" +
            "        : ('Overall <span class=\"' + wrC(baseWr) + '\">' + baseWr + '% WR</span> across ' + agg.total + ' games \u00B7 peak window is <strong>' + esc(peakWin.label) + '</strong> (' + wrP(peakWin.w, peakWin.g) + '%).'));\n" +
            "    const subnavHtml =\n" +
            "      '<div class=\"bb-ins-subnav\">' +\n" +
            "        '<button type=\"button\" class=\"' + (insUi.sub === 'win' ? 'active' : '') + '\" data-ins-sub=\"win\"><svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\"><path d=\"M6 9H4.5a2.5 2.5 0 0 1 0-5H6\"/><path d=\"M18 9h1.5a2.5 2.5 0 0 0 0-5H18\"/><path d=\"M4 22h16\"/><path d=\"M10 14.66V17c0 .55-.47.98-.97 1.21C7.85 18.75 7 20.24 7 22\"/><path d=\"M14 14.66V17c0 .55.47.98.97 1.21C16.15 18.75 17 20.24 17 22\"/><path d=\"M18 2H6v7a6 6 0 0 0 12 0V2Z\"/></svg>Win Conditions</button>' +\n" +
            "        '<button type=\"button\" class=\"' + (insUi.sub === 'play' ? 'active' : '') + '\" data-ins-sub=\"play\"><svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\"><path d=\"M22 12h-4l-3 9L9 3l-3 9H2\"/></svg>Playstyle &amp; Telemetry</button>' +\n" +
            "      '</div>';\n" +
            "    const teamFfPct = agg.insN ? Math.round((agg.teamFf / agg.insN) * 100) : 0;\n" +
            "    const enemyFfPct = agg.insN ? Math.round((agg.enemyFf / agg.insN) * 100) : 0;\n" +
            "    const heroHtml =\n" +
            "      '<div class=\"bb-ins-hero\">' +\n" +
            "        '<div class=\"bb-ins-hero-banner\"><div class=\"bb-ins-sec\" style=\"margin:0\">Primary Win Signal</div><div style=\"font-size:13.5px;font-weight:700;line-height:1.35\">' + headline + '</div><div class=\"bb-enc-muted\">' + agg.wins + 'W-' + (agg.total - agg.wins) + 'L (' + baseWr + '% WR) \u00B7 ' + agg.insN + ' matches with full telemetry</div></div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\" style=\"margin:0\">Peak Window</div><div class=\"bb-enc-kpi-val ' + wrC(wrP(peakWin.w, peakWin.g)) + '\">' + esc(peakWin.label) + '</div><div class=\"bb-enc-kpi-sub\">' + (peakWin.g ? (wrP(peakWin.w, peakWin.g) + '% WR \u00B7 ' + peakWin.w + 'W-' + (peakWin.g - peakWin.w) + 'L') : 'No games yet') + '</div></div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\" style=\"margin:0\">Playstyle DNA</div><div class=\"bb-enc-kpi-val bb-ins-accent\">' + esc(archetype) + '</div><div class=\"bb-enc-kpi-sub\">' + avgSk.toFixed(1) + ' solo kills \u00B7 ' + pingsPerG.toFixed(1) + ' pings/g</div></div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\" style=\"margin:0\">Surrender Split</div><div class=\"bb-enc-kpi-val\">' + teamFfPct + '% <span class=\"bb-enc-muted\" style=\"font-size:11px;font-weight:600\">yours</span></div><div class=\"bb-enc-kpi-sub\">Enemy FF\u2019d ' + enemyFfPct + '% of games</div></div>' +\n" +
            "      '</div>';\n" +
            "    /* 5D: Full Power Slice Bar */\n" +
            "    const qBtns = ['ALL'].concat(agg.queues).map(q => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.queue === q ? 'active' : '') + '\" data-ins-q=\"' + esc(q) + '\">' + (q === 'ALL' ? 'All Queues' : esc(q)) + '</button>').join('');\n" +
            "    const sBtns = [['ALL', 'Both Sides'], ['B', 'Blue'], ['R', 'Red']].map(s => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.side === s[0] ? 'active' : '') + '\" data-ins-side=\"' + s[0] + '\">' + s[1] + '</button>').join('');\n" +
            "    const wBtns = [['20', 'Last 20'], ['50', 'Last 50'], ['ALL', 'All (' + agg.allCount + ')']].map(w => '<button type=\"button\" class=\"bb-enc-chip ' + (insUi.win === w[0] ? 'active' : '') + '\" data-ins-win=\"' + w[0] + '\">' + w[1] + '</button>').join('');\n" +
            "    const roleOpts = '<option value=\"ALL\">All Roles</option>' + agg.roles.map(r => '<option value=\"' + esc(r[0]) + '\"' + (insUi.role === r[0] ? ' selected' : '') + '>' + esc(r[0]) + ' (' + r[1] + 'g)</option>').join('');\n" +
            "    const champOpts = '<option value=\"ALL\">All Champions</option>' + agg.champs.slice(0, 40).map(c => '<option value=\"' + esc(c[0]) + '\"' + (insUi.champ === c[0] ? ' selected' : '') + '>' + esc(c[0]) + ' (' + c[1] + 'g)</option>').join('');\n" +
            "    const filterHtml =\n" +
            "      '<div class=\"bb-enc-bar\" style=\"margin-bottom:0\">' +\n" +
            "        '<div class=\"bb-enc-grp\">' + qBtns + '</div>' +\n" +
            "        '<div class=\"bb-enc-grp\">' + sBtns + '<span class=\"bb-enc-sep\"></span>' + wBtns + '<select class=\"bb-enc-select\" id=\"bb-ins-role\" aria-label=\"Filter role\">' + roleOpts + '</select><select class=\"bb-enc-select\" id=\"bb-ins-champ\" aria-label=\"Filter champion\">' + champOpts + '</select></div>' +\n" +
            "      '</div>';\n" +
            "    let bodyHtml = '', activeRadarScores = null;\n" +
            "    if (!agg.total) {\n" +
            "      bodyHtml = '<div class=\"bb-ins-card bb-enc-muted\" style=\"padding:26px;text-align:center\">' + (b.scanning ? 'Loading Match-V5 telemetry\u2026' : 'No non-remake matches match these filters. Try widening Queue, Side, Role, or Champion.') + '</div>';\n" +
            "    } else if (insUi.sub === 'win') {\n" +
            "      /* 3A: Duration Curve + Objective & Side Conversion Cards */\n" +
            "      const durBars = agg.durs.map(d => {\n" +
            "        const p = wrP(d.w, d.g);\n" +
            "        return '<div class=\"bb-ins-vcol\"><strong class=\"' + (d.g ? wrC(p) : 'bb-enc-muted') + '\" style=\"font-size:12px\">' + (d.g ? p + '%' : '\u2014') + '</strong><div class=\"bb-ins-vbar-wrap\"><div class=\"bb-ins-vbar ' + (d.g ? barC(p) : 'empty') + '\" style=\"height:' + (d.g ? Math.max(10, p) : 6) + '%\"></div></div><div style=\"font-weight:700;font-size:11px\">' + esc(d.label) + '</div><div class=\"bb-enc-muted\" style=\"font-size:10px\">' + d.w + 'W-' + (d.g - d.w) + 'L</div></div>';\n" +
            "      }).join('');\n" +
            "      const redWr = wrP(agg.objs.red.w, agg.objs.red.g);\n" +
            "      const objCards = objList.concat([agg.objs.blue]).map((o, idx) => {\n" +
            "        const p = wrP(o.w, o.g), lift = o.g ? (p - baseWr) : 0;\n" +
            "        const liftTxt = o.g ? ((lift >= 0 ? '+' : '') + lift + '%') : '\u2014';\n" +
            "        const liftCls = lift >= 0 ? 'bb-enc-good' : 'bb-enc-bad';\n" +
            "        const note = idx === 5 ? ('Red: ' + (agg.objs.red.g ? (redWr + '% (' + agg.objs.red.w + '-' + (agg.objs.red.g - agg.objs.red.w) + ')') : '\u2014')) : (o.g + ' games');\n" +
            "        return '<div class=\"bb-ins-inset\"><div style=\"display:flex;justify-content:space-between;align-items:baseline;gap:4px\"><strong style=\"font-size:11.5px\">' + esc(o.name) + '</strong><span class=\"' + (o.g ? liftCls : 'bb-enc-muted') + '\" style=\"font-size:10px;font-weight:700\">' + liftTxt + '</span></div><div class=\"bb-enc-kpi-val ' + (o.g ? wrC(p) : 'bb-enc-muted') + '\" style=\"font-size:16px\">' + (o.g ? p + '%' : '\u2014') + '</div><div class=\"bb-ins-track\"><div class=\"bb-ins-fill ' + (o.g ? barC(p) : 'mid') + '\" style=\"width:' + (o.g ? p : 0) + '%\"></div></div><div class=\"bb-enc-muted\" style=\"margin-top:4px;font-size:10px\">' + o.w + 'W-' + (o.g - o.w) + 'L \u00B7 ' + note + '</div></div>';\n" +
            "      }).join('');\n" +
            "      bodyHtml =\n" +
            "        '<div class=\"bb-ins-2col-wide\">' +\n" +
            "          '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Winrate by Game Length</span><span class=\"bb-enc-muted\">Avg ' + agg.avgDur.toFixed(1) + ' min</span></div><div class=\"bb-ins-vchart\"><div class=\"bb-ins-vline\"><span>50%</span></div>' + durBars + '</div><div class=\"bb-ins-foot-row\"><span>Team FF: <strong class=\"bb-enc-bad\">' + teamFfPct + '%</strong></span><span>Enemy FF: <strong class=\"bb-enc-good\">' + enemyFfPct + '%</strong></span><span>Comebacks: <strong class=\"bb-enc-mid\">' + agg.comebacks + '</strong></span></div></div>' +\n" +
            "          '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Objective &amp; Side Conversion</span><span class=\"bb-enc-muted\">' + (agg.srN ? ('vs ' + baseWr + '% baseline') : 'SR objectives N/A in this mode') + '</span></div><div class=\"bb-ins-obj-grid\">' + objCards + '</div></div>' +\n" +
            "        '</div>';\n" +
            "    } else {\n" +
            "      /* 4A + 4B Combined: Top row = 6-Axis Radar + Ping Personality; Bottom row = Combat DNA 2-col meters */\n" +
            "      const avgDeaths = agg.tel.dSum / nTot, avgKp = agg.tel.kpSum / nTot;\n" +
            "      const hasSr = agg.srN > 0;\n" +
            "      const objRate = hasSr ? ((agg.objs.ft.g + agg.objs.bar.g + agg.objs.grb.g) / (agg.srN * 1.8)) * 100 : 50;\n" +
            "      const visScore = hasSr ? ((agg.tel.srCw / agg.srN) * 14 + (agg.tel.srWk / agg.srN) * 8 + (agg.tel.srVs / agg.srN) * 0.5) : 50;\n" +
            "      const rTier = (v, na) => na ? { tier: 'N/A', tierCls: 'mid' } : (v >= 85 ? { tier: 'Dominant', tierCls: 'good' } : (v >= 65 ? { tier: 'Strong', tierCls: '' } : (v >= 45 ? { tier: 'Balanced', tierCls: 'mid' } : { tier: 'Low', tierCls: 'low' })));\n" +
            "      const aggV = Math.min(100, Math.round(avgSk * 35 + avgKp * 0.45));\n" +
            "      const mechV = Math.min(100, Math.round(avgSd * 2.6 + avgSk * 12));\n" +
            "      const objV = Math.min(100, Math.round(objRate));\n" +
            "      const survV = Math.max(15, Math.min(100, Math.round(100 - avgDeaths * 8.5)));\n" +
            "      const visV = Math.min(100, Math.round(visScore));\n" +
            "      const dmgV = Math.min(100, Math.round(avgTdp * 3.1));\n" +
            "      const avgKda = ((agg.tel.kSum + agg.tel.aSum) / Math.max(1, agg.tel.dSum)).toFixed(2);\n" +
            "      const deathDiff = (agg.insWins && agg.insLosses) ? ((agg.tel.dLSum / agg.insLosses) - (agg.tel.dWSum / agg.insWins)) : 0;\n" +
            "      const radarScores = [\n" +
            "        Object.assign({ label: 'Aggression', val: aggV }, rTier(aggV, false), {\n" +
            "          rows: [\n" +
            "            { k: 'Solo Kills', v: avgSk.toFixed(1) + '/g', sub: 'Best ' + agg.tel.sk.best },\n" +
            "            { k: 'Kill Participation', v: Math.round(avgKp) + '%', sub: 'avg' },\n" +
            "            { k: 'Outnumbered Kills', v: agg.tel.ok + ' total', sub: (agg.tel.ok / nTel).toFixed(1) + '/g' }\n" +
            "          ],\n" +
            "          note: 'Solo kills: ' + fmtWl(agg.tel.sk.wSum, agg.insWins) + '/g in wins vs ' + fmtWl(agg.tel.sk.lSum, agg.insLosses) + '/g in losses.'\n" +
            "        }),\n" +
            "        Object.assign({ label: 'Mechanics', val: mechV }, rTier(mechV, false), {\n" +
            "          rows: [\n" +
            "            { k: 'Skillshots Dodged', v: avgSd.toFixed(1) + '/g', sub: 'Best ' + agg.tel.sd.best },\n" +
            "            { k: 'Solo Kills', v: avgSk.toFixed(1) + '/g', sub: 'W ' + fmtWl(agg.tel.sk.wSum, agg.insWins) },\n" +
            "            { k: 'Summoner Casts', v: avgSc.toFixed(1) + '/g', sub: 'Best ' + agg.tel.sc.best }\n" +
            "          ],\n" +
            "          note: 'Dodged ' + fmtWl(agg.tel.sd.wSum, agg.insWins) + '/g in wins vs ' + fmtWl(agg.tel.sd.lSum, agg.insLosses) + '/g in losses.'\n" +
            "        }),\n" +
            "        Object.assign({ label: 'Objectives', val: objV, na: !hasSr }, rTier(objV, !hasSr), hasSr ? {\n" +
            "          rows: [\n" +
            "            { k: 'First Tower', v: Math.round((agg.objs.ft.g / agg.srN) * 100) + '%', sub: agg.objs.ft.g ? (wrP(agg.objs.ft.w, agg.objs.ft.g) + '% WR') : '0g' },\n" +
            "            { k: 'Baron Taken', v: Math.round((agg.objs.bar.g / agg.srN) * 100) + '%', sub: agg.objs.bar.g ? (wrP(agg.objs.bar.w, agg.objs.bar.g) + '% WR') : '0g' },\n" +
            "            { k: 'Voidgrubs (4+)', v: Math.round((agg.objs.grb.g / agg.srN) * 100) + '%', sub: agg.objs.grb.g ? (wrP(agg.objs.grb.w, agg.objs.grb.g) + '% WR') : '0g' }\n" +
            "          ],\n" +
            "          note: 'Scored across ' + agg.srN + ' SR games (' + agg.objs.drg.g + ' Dragon Souls).'\n" +
            "        } : {\n" +
            "          rows: [{ k: 'Tracked Mode', v: 'SR Only', sub: agg.total + 'g' }],\n" +
            "          note: 'Summoner\u2019s Rift objectives aren\u2019t tracked in ARAM or Arena.'\n" +
            "        }),\n" +
            "        Object.assign({ label: 'Survival', val: survV }, rTier(survV, false), {\n" +
            "          rows: [\n" +
            "            { k: 'Avg Deaths', v: avgDeaths.toFixed(1) + '/g', sub: 'W ' + fmtWl(agg.tel.dWSum, agg.insWins) + ' / L ' + fmtWl(agg.tel.dLSum, agg.insLosses) },\n" +
            "            { k: 'Avg KDA', v: avgKda, sub: (agg.tel.kSum / nTot).toFixed(1) + '/' + avgDeaths.toFixed(1) + '/' + (agg.tel.aSum / nTot).toFixed(1) },\n" +
            "            { k: '1-HP Escapes', v: agg.tel.hp1 + ' total', sub: agg.tel.zeroD + ' deathless' }\n" +
            "          ],\n" +
            "          note: deathDiff > 0.3 ? ('You average ' + deathDiff.toFixed(1) + ' fewer deaths in wins.') : 'Lower deaths per game raise your Survival score.'\n" +
            "        }),\n" +
            "        Object.assign({ label: 'Vision', val: visV, na: !hasSr }, rTier(visV, !hasSr), hasSr ? {\n" +
            "          rows: [\n" +
            "            { k: 'Vision Score', v: (agg.tel.srVs / agg.srN).toFixed(1) + '/g', sub: 'SR avg' },\n" +
            "            { k: 'Control Wards', v: (agg.tel.srCw / agg.srN).toFixed(1) + '/g', sub: 'Best ' + agg.tel.cw.best },\n" +
            "            { k: 'Wards Cleared', v: (agg.tel.srWk / agg.srN).toFixed(1) + '/g', sub: 'Best ' + agg.tel.wk.best }\n" +
            "          ],\n" +
            "          note: 'Control wards: ' + fmtWl(agg.tel.cw.wSum, agg.insWins) + '/g in wins vs ' + fmtWl(agg.tel.cw.lSum, agg.insLosses) + '/g in losses.'\n" +
            "        } : {\n" +
            "          rows: [{ k: 'Tracked Mode', v: 'SR Only', sub: agg.total + 'g' }],\n" +
            "          note: 'Vision score and wards aren\u2019t tracked in ARAM or Arena.'\n" +
            "        }),\n" +
            "        Object.assign({ label: 'Dmg Share', val: dmgV }, rTier(dmgV, false), {\n" +
            "          rows: [\n" +
            "            { k: 'Team Dmg Share', v: avgTdp.toFixed(1) + '%', sub: 'avg' },\n" +
            "            { k: 'Win vs Loss', v: fmtWl(agg.tel.tdp.wSum, agg.insWins, '%') + ' / ' + fmtWl(agg.tel.tdp.lSum, agg.insLosses, '%'), sub: 'W / L' },\n" +
            "            { k: 'Peak Game', v: agg.tel.tdp.best.toFixed(0) + '%', sub: agg.tel.tdp.bestC || 'Best' }\n" +
            "          ],\n" +
            "          note: avgTdp >= 26 ? 'Primary carry output \u2014 consistently leading team damage.' : 'Share of total champion damage dealt by your team.'\n" +
            "        })\n" +
            "      ];\n" +
            "      activeRadarScores = radarScores;\n" +
            "      const pings = [\n" +
            "        { label: 'Enemy Missing (?)', sum: agg.tel.pm, col: '#f59e0b' },\n" +
            "        { label: 'On My Way', sum: agg.tel.po, col: '#38bdf8' },\n" +
            "        { label: 'Assist Me', sum: agg.tel.pa, col: '#4ade80' },\n" +
            "        { label: 'Danger / Retreat', sum: agg.tel.pd, col: '#fb7185' },\n" +
            "        { label: 'Push / Vision', sum: agg.tel.pp, col: '#c084fc' }\n" +
            "      ].sort((a, x) => x.sum - a.sum);\n" +
            "      const topPing = pings[0];\n" +
            "      const topPingPct = totPings ? Math.round((topPing.sum / totPings) * 100) : 0;\n" +
            "      const pingRows = pings.map(p => {\n" +
            "        const pg = p.sum / nTel;\n" +
            "        const pct = totPings ? Math.round((p.sum / totPings) * 100) : 0;\n" +
            "        return '<div class=\"bb-ins-ping-row\"><span style=\"font-size:11.5px;font-weight:600\">' + esc(p.label) + '</span><div class=\"bb-ins-track\" style=\"margin:0\"><div class=\"bb-ins-fill\" style=\"width:' + Math.min(100, pct * 2) + '%;background:' + p.col + '\"></div></div><strong style=\"text-align:right;font-size:11.5px\">' + pg.toFixed(1) + '/g</strong></div>';\n" +
            "      }).join('');\n" +
            "      const dnaList = [\n" +
            "        { name: 'Solo Kills', val: avgSk.toFixed(1) + ' /g', w: fmtWl(agg.tel.sk.wSum, agg.insWins), l: fmtWl(agg.tel.sk.lSum, agg.insLosses), best: agg.tel.sk.best + ' in 1g', pct: Math.min(100, Math.round((avgSk / 3) * 100)) },\n" +
            "        { name: 'Skillshots Dodged', val: avgSd.toFixed(1) + ' /g', w: fmtWl(agg.tel.sd.wSum, agg.insWins), l: fmtWl(agg.tel.sd.lSum, agg.insLosses), best: agg.tel.sd.best + ' in 1g', pct: Math.min(100, Math.round((avgSd / 35) * 100)) },\n" +
            "        { name: 'Team Damage Share', val: avgTdp.toFixed(1) + '%', w: fmtWl(agg.tel.tdp.wSum, agg.insWins, '%'), l: fmtWl(agg.tel.tdp.lSum, agg.insLosses, '%'), best: agg.tel.tdp.best.toFixed(0) + '%' + (agg.tel.tdp.bestC ? ' (' + agg.tel.tdp.bestC + ')' : ''), pct: Math.min(100, Math.round((avgTdp / 35) * 100)) },\n" +
            "        { name: 'Control Wards Bought', val: avgCw.toFixed(1) + ' /g', w: fmtWl(agg.tel.cw.wSum, agg.insWins), l: fmtWl(agg.tel.cw.lSum, agg.insLosses), best: agg.tel.cw.best + ' in 1g', pct: Math.min(100, Math.round((avgCw / 5) * 100)) },\n" +
            "        { name: 'Wards Cleared', val: avgWk.toFixed(1) + ' /g', w: fmtWl(agg.tel.wk.wSum, agg.insWins), l: fmtWl(agg.tel.wk.lSum, agg.insLosses), best: agg.tel.wk.best + ' in 1g', pct: Math.min(100, Math.round((avgWk / 7) * 100)) },\n" +
            "        { name: 'Flash / Summs Cast', val: avgSc.toFixed(1) + ' /g', w: fmtWl(agg.tel.sc.wSum, agg.insWins), l: fmtWl(agg.tel.sc.lSum, agg.insLosses), best: agg.tel.sc.best + ' in 1g', pct: Math.min(100, Math.round((avgSc / 10) * 100)) }\n" +
            "      ];\n" +
            "      const dnaCards = dnaList.map(m => '<div class=\"bb-ins-met\"><div class=\"bb-ins-met-head\"><span><strong>' + esc(m.name) + '</strong> <span class=\"bb-enc-muted\">\u00B7 Best: ' + esc(m.best) + '</span></span><span><strong class=\"bb-ins-accent\">' + esc(m.val) + '</strong> <span class=\"bb-enc-muted\">(W ' + esc(m.w) + ' / L ' + esc(m.l) + ')</span></span></div><div class=\"bb-ins-track\" style=\"margin-top:3px\"><div class=\"bb-ins-fill accent\" style=\"width:' + m.pct + '%\"></div></div></div>').join('');\n" +
            "      bodyHtml =\n" +
            "        '<div class=\"bb-ins-2col\">' +\n" +
            "          '<div class=\"bb-ins-card\" style=\"display:flex;flex-direction:column;align-items:center\"><div class=\"bb-ins-sec\" style=\"width:100%\"><span>Playstyle Radar</span><span class=\"bb-ins-pill\">' + esc(archetype) + '</span></div>' + insRadarSvg(radarScores) + '<div style=\"display:grid;grid-template-columns:1fr 1fr;gap:8px;width:100%;margin-top:6px\"><div class=\"bb-ins-inset\"><div class=\"bb-enc-muted\">Outnumbered Kills</div><strong style=\"font-size:14px\">' + agg.tel.ok + ' total</strong></div><div class=\"bb-ins-inset\"><div class=\"bb-enc-muted\">1-HP Escapes</div><strong style=\"font-size:14px\">' + agg.tel.hp1 + ' total</strong></div></div></div>' +\n" +
            "          '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Ping Personality</span><span class=\"bb-ins-pill\">' + pingsPerG.toFixed(1) + ' pings /g</span></div><div class=\"bb-enc-muted\" style=\"margin-bottom:8px\">' + (totPings ? (topPingPct + '% of your pings are <strong>' + esc(topPing.label) + '</strong> (' + (topPing.sum / nTel).toFixed(1) + '/g).') : 'No ping telemetry recorded in these games yet.') + '</div>' + pingRows + '</div>' +\n" +
            "        '</div>' +\n" +
            "        '<div class=\"bb-ins-card\"><div class=\"bb-ins-sec\"><span>Combat, Vision &amp; Spell Telemetry</span><span class=\"bb-enc-muted\">Match-V5 challenges \u00B7 Win vs Loss avg</span></div><div class=\"bb-ins-dna-grid\">' + dnaCards + '</div></div>';\n" +
            "    }\n" +
            "    const storedTotal = Object.keys(b.matches).length;\n" +
            "    panel.innerHTML = scanHtml + subnavHtml + heroHtml + filterHtml + bodyHtml +\n" +
            "      '<div class=\"bb-enc-foot\" style=\"margin-top:0\"><span class=\"bb-enc-muted\">Local history (insights.json): <strong>' + storedTotal + '</strong> matches saved for this profile</span><div class=\"bb-enc-grp\"><button type=\"button\" class=\"bb-link-btn\" id=\"bb-ins-rescan\">Rescan Blitz</button><span class=\"bb-enc-muted\">\u00B7</span><button type=\"button\" class=\"bb-link-btn\" id=\"bb-ins-openfile\">Open local file</button></div></div>';\n" +
            "    panel.querySelectorAll('[data-ins-sub]').forEach(btn => { btn.onclick = () => { insUi.sub = btn.dataset.insSub; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-ins-q]').forEach(btn => { btn.onclick = () => { insUi.queue = btn.dataset.insQ; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-ins-side]').forEach(btn => { btn.onclick = () => { insUi.side = btn.dataset.insSide; renderInsightsPanel(prof); }; });\n" +
            "    panel.querySelectorAll('[data-ins-win]').forEach(btn => { btn.onclick = () => { insUi.win = btn.dataset.insWin; renderInsightsPanel(prof); }; });\n" +
            "    const rs = panel.querySelector('#bb-ins-role'); if (rs) rs.onchange = (e) => { insUi.role = e.target.value; renderInsightsPanel(prof); };\n" +
            "    const cs = panel.querySelector('#bb-ins-champ'); if (cs) cs.onchange = (e) => { insUi.champ = e.target.value; renderInsightsPanel(prof); };\n" +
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
            "    for (const k of Object.keys(m)) { if (!b.matches[k]) b.matches[k] = m[k]; }\n" +
            "    b.localReady = true;\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (insUi.active && prof && prof.encKey === payload.profileKey) {\n" +
            "      renderInsightsPanel(prof);\n" +
            "      if (!b.scanned) insStartScan(prof, false);\n" +
            "    }\n" +
            "  };\n" +
            "  window.__blitzBlockInsightsSaved = (profileKey) => {\n" +
            "    const prof = parseProfilePath(location.pathname || '');\n" +
            "    if (insUi.active && prof && prof.encKey === profileKey) renderInsightsPanel(prof);\n" +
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
            "      btn.innerHTML = 'Insights <span class=\"bb-enc-tab-badge\" id=\"bb-ins-tab-count\" style=\"display:none\">0g</span>';\n" +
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
            "    const badge = document.getElementById('bb-ins-tab-count');\n" +
            "    const b = insStore[prof.encKey];\n" +
            "    if (badge) {\n" +
            "      const cnt = b ? Object.values(b.matches).filter(m => m && !m.rm).length : 0;\n" +
            "      if (cnt > 0) { badge.textContent = cnt + 'g'; badge.style.display = 'inline-flex'; }\n" +
            "      else { badge.style.display = 'none'; }\n" +
            "    }\n" +
            "    if (insUi.active && !document.getElementById('bb-ins-panel')) setInsightsActive(true, prof);\n" +
            "  };\n";
    }
}
