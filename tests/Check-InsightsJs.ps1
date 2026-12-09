param([Parameter(Mandatory)][string]$Setup)

$ErrorActionPreference = 'Stop'
if (-not (Get-Command node -ErrorAction SilentlyContinue)) {
    Write-Warning 'node not found; skipping Insights JS checks.'
    exit 0
}

$asm = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $Setup).Path)
$flags = [Reflection.BindingFlags]'NonPublic,Static'
$encJs = $asm.GetType('BlitzBlockEncountersUi').GetMethod('Script', $flags).Invoke($null, $null)
$insJs = $asm.GetType('BlitzBlockInsightsUi').GetMethod('Script', $flags).Invoke($null, $null)

$tag = [Guid]::NewGuid().ToString('N')
$scriptFile = Join-Path ([IO.Path]::GetTempPath()) "bb-insights-src-$tag.js"
$harnessFile = Join-Path ([IO.Path]::GetTempPath()) "bb-insights-test-$tag.js"

$harness = @'
const assert = require('assert'), fs = require('fs'), vm = require('vm');
const src = fs.readFileSync(process.argv[2], 'utf8');
const els = Object.create(null);
const actions = [];
const mkEl = (tag) => {
  const attrs = Object.create(null);
  let _html = '', _txt = '';
  const el = {
    tagName: tag, id: '', title: '', style: {}, dataset: {}, isConnected: false, children: [], textWrites: 0,
    classList: { add() {}, remove() {}, toggle() {}, contains() { return false; } },
    setAttribute(k, v) { attrs[k] = String(v); }, getAttribute(k) { return k in attrs ? attrs[k] : null; },
    querySelector(sel) { return sel === 'ul' ? this._ul || null : null; }, querySelectorAll() { return []; },
    addEventListener() {}, remove() { this.isConnected = false; if (this.id) delete els[this.id]; },
    append(...kids) { for (const c of kids) this.appendChild(c); },
    appendChild(c) {
      if (c) { c.isConnected = true; this.children.push(c); if (c.id) els[c.id] = c; }
      return c;
    }
  };
  Object.defineProperty(el, 'textContent', {
    get() { return _txt; },
    set(v) { el.textWrites++; _txt = String(v); }
  });
  Object.defineProperty(el, 'innerHTML', {
    get() { return _html; },
    set(v) {
      _html = String(v);
      const ms = _html.matchAll(/id="(bb-(?:enc|ins)-tab-count)"/g);
      for (const m of ms) { const sp = mkEl('span'); sp.id = m[1]; sp.style.display = 'none'; els[m[1]] = sp; }
    }
  });
  return el;
};
const ul = mkEl('ul');
const nav = Object.assign(mkEl('nav'), { _ul: ul, parentElement: {}, insertAdjacentElement(_p, el) { if (el && el.id) els[el.id] = el; } });
const parseProfilePath = (p) => {
  const m = (p || '').match(/\/lol\/profile\/([^\/]+)\/([^\/?#]+)(?:\/([^?#]*))?/i);
  if (!m) return null;
  const rawReg = m[1].toUpperCase(), reg = m[1].toLowerCase().replace(/1$/, '');
  const raw = decodeURIComponent(m[2]), parts = raw.split('-');
  const tag = parts.length > 1 ? parts.pop() : reg.toUpperCase();
  const name = parts.join('-');
  return { rawReg, reg, raw, name, tag, subPath: (m[3] || '').replace(/\/+$/, ''), encKey: (rawReg + '/' + name + '#' + tag).toLowerCase() };
};
const calls = { liveHud: 0, hoverList: 0, postGame: 0 };
const docEl = { _vars: { '--primary-hsl': '266deg 100% 79%' } };
const bodyEl = { _vars: { '--primary-hsl': '354deg 100% 60%' }, appendChild(c) { if (c && c.id) els[c.id] = c; return c; } };
const ctx = {
  console, Math, Date, Number, String, Boolean, Array, Object, Set, Map, JSON, RegExp, Error,
  isFinite, isNaN, encodeURIComponent, decodeURIComponent, parseProfilePath,
  state: { adOnly: false }, sendAction: (a, v) => { actions.push([a, v]); },
  esc: (s) => String(s || '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c])),
  location: { pathname: '/lol/profile/euw1/TestUser-EUW' },
  window: { innerWidth: 1280, innerHeight: 800, addEventListener() {} },
  hoverSheetOpen: false,
  renderLiveHud: () => { calls.liveHud++; },
  renderHoverList: () => { calls.hoverList++; },
  renderPostGameDebrief: () => { calls.postGame++; },
  getComputedStyle: (el) => ({ getPropertyValue: (k) => (el && el._vars && el._vars[k]) || '' }),
  document: {
    documentElement: docEl,
    body: bodyEl,
    getElementById: (id) => els[id] || null,
    querySelector: (sel) => (sel === 'nav.page-tabs' ? nav : null),
    querySelectorAll: () => [], createElement: mkEl, addEventListener() {}
  }
};
ctx.globalThis = ctx;
vm.runInNewContext(src + '\n;globalThis.__api = { insExtractRecord, insNeedsBackfill, insAggregate, renderInsightsPanel, insUi, insGetBucket, encGetBucket, ensureEncountersTab, ensureInsightsTab, bbTabHtml, insCssHsl };', ctx);
const { insExtractRecord, insNeedsBackfill, insAggregate, renderInsightsPanel, insUi, insGetBucket, encGetBucket, ensureEncountersTab, ensureInsightsTab, bbTabHtml, insCssHsl } = ctx.__api;

// (a) insExtractRecord: SR & ARAM + Patch Version (pv)
const mkRaw = (qId, mode, pos, oppChamp, firstDrag, ver) => ({
  info: {
    queueId: qId, gameMode: mode, gameCreation: 1700000000000, gameDuration: 1800,
    gameVersion: ver !== undefined ? ver : '15.10.678.1234',
    teams: [{ teamId: 100, objectives: { dragon: { first: firstDrag, kills: firstDrag ? 2 : 0 } } }],
    participants: [
      { riotIdGameName: 'TestUser', riotIdTagline: 'EUW', teamId: 100, teamPosition: pos, championName: 'Ahri', win: true,
        kills: 8, deaths: 2, assists: 6, totalMinionsKilled: 210, neutralMinionsKilled: 30, goldEarned: 13500, totalDamageDealtToChampions: 25000 },
      { riotIdGameName: 'Enemy', riotIdTagline: 'EUW', teamId: 200, teamPosition: pos, championName: oppChamp, win: false,
        kills: 2, deaths: 8, assists: 1, totalDamageDealtToChampions: 12000 }
    ]
  }
});
const sr = insExtractRecord('EUW1_SR', mkRaw(420, 'CLASSIC', 'MIDDLE', 'Orianna', true, '15.10.678.1234'), 'TestUser', 'EUW');
assert.strictEqual(sr.cs, 8); assert.strictEqual(sr.gpm, 450); assert.strictEqual(sr.opp, 'Orianna'); assert.strictEqual(sr.fd, true); assert.strictEqual(sr.pv, '15.10');
const aram = insExtractRecord('EUW1_AR', mkRaw(450, 'ARAM', '', 'Lux', false, ''), 'TestUser', 'EUW');
assert.strictEqual(aram.opp, ''); assert.strictEqual(aram.fd, false); assert.strictEqual(aram.pv, '');
assert.strictEqual(typeof aram.cs, 'number'); assert.strictEqual(typeof aram.gpm, 'number');

// (b) insNeedsBackfill
assert.strictEqual(insNeedsBackfill({ rm: true }), false);
assert.strictEqual(insNeedsBackfill({ rm: false, cs: 4.5, gpm: 480, opp: '', fd: false, pv: '' }), false);
assert.strictEqual(insNeedsBackfill({ rm: false, cs: 4.5, gpm: 480, opp: '', fd: false, pv: '15.10' }), false);
for (const k of ['cs', 'gpm', 'opp', 'fd', 'pv']) {
  const mNull = { rm: false, cs: 7, gpm: 400, opp: 'Zed', fd: true, pv: '15.10', [k]: null };
  const mMiss = { rm: false, cs: 7, gpm: 400, opp: 'Zed', fd: true, pv: '15.10' }; delete mMiss[k];
  assert.strictEqual(insNeedsBackfill(mNull), true, 'null ' + k);
  assert.strictEqual(insNeedsBackfill(mMiss), true, 'missing ' + k);
}

// (c) 30-match Last 20 + side='B' consistency (guards finding 1)
const mkMatch = (i, ex) => Object.assign({
  id: 'M' + i, t: 1700000000000 + i * 3600000, d: 1800, q: 420, m: 'CLASSIC', rm: false,
  c: i % 2 === 0 ? 'Ahri' : 'Syndra', r: 'MID', w: i % 3 !== 0, k: 6, de: 3, a: 7, kp: 60,
  side: i % 2 === 0 ? 'B' : 'R', cs: 7.5, gpm: 420, opp: 'Orianna', fd: i % 2 === 0,
  tdp: 24, vs: 22, cw: 2, wk: 3, sk: 1, sd: 10, sc: 6, bar: 0, drg: 2, grb: 3
}, ex);
const m30 = Object.create(null);
for (let i = 0; i < 30; i++) m30['M' + i] = mkMatch(i);
insUi.win = '20'; insUi.side = 'B'; insUi.queue = 'ALL'; insUi.role = 'ALL'; insUi.champ = 'ALL';
const agg30 = insAggregate(m30);
assert.strictEqual(agg30.sideSplit.blue.g, agg30.total, 'sideSplit.blue.g must match agg.total under Last 20 + Blue');
assert.strictEqual(agg30.sideSplit.blue.w, agg30.wins, 'sideSplit.blue.w must match agg.wins under Last 20 + Blue');
insUi.win = 'ALL'; insUi.side = 'ALL';

// (d) & (e) Edge datasets + renderInsightsPanel across all 4 tabs
const prof = { encKey: 'euw1/testuser#euw', rawReg: 'euw1', name: 'TestUser', tag: 'EUW' };
const b = insGetBucket(prof.encKey);
const checkTabs = (matches, label) => {
  b.matches = matches;
  for (const sub of ['win', 'champs', 'habits', 'play']) {
    insUi.sub = sub; renderInsightsPanel(prof);
    const html = (els['bb-ins-panel'] && els['bb-ins-panel'].innerHTML) || '';
    assert.ok(html.length > 0 && !/\b(NaN|Infinity)\b/.test(html), label + '/' + sub + ' invalid HTML');
  }
};
const partial = { P1: mkMatch(1), P2: mkMatch(2, { cs: null, gpm: null, opp: null, fd: null }) };
const aggP = insAggregate(partial);
assert.strictEqual(aggP.covCount, 1); assert.strictEqual(aggP.fdCov, 1);
checkTabs(partial, 'partial');

const aramOnly = { A1: mkMatch(1, { q: 450, m: 'ARAM', r: 'ARAM', opp: '', fd: false }), A2: mkMatch(2, { q: 450, m: 'ARAM', r: 'ARAM', opp: '', fd: false, w: false }) };
const aggA = insAggregate(aramOnly);
assert.strictEqual(aggA.srN, 0); assert.strictEqual(aggA.muCount, 0);
checkTabs(aramOnly, 'aram-only');

checkTabs({ O1: mkMatch(1) }, '1-game');
assert.strictEqual(insAggregate({}).total, 0);
checkTabs({}, 'empty');

// (f) Profile tabs: joined split BB tag + pre-click local counts + unit suffixes (p / g)
actions.length = 0;
ctx.location.pathname = '/lol/profile/euw1/PreloadUser-EUW';
ensureEncountersTab();
ensureInsightsTab();
// Repeated DOM mutations must not duplicate local loads
ensureEncountersTab();
ensureInsightsTab();
assert.deepStrictEqual(actions, [
  ['loadEncounters', 'euw1/preloaduser#euw'],
  ['loadInsights', 'euw1/preloaduser#euw']
]);
const encBtn = els['bb-enc-tab-btn'], insBtn = els['bb-ins-tab-btn'];
assert.ok(encBtn.innerHTML.includes('bb-tab-split') && encBtn.innerHTML.includes('bb-tab-mark') && encBtn.innerHTML.includes('<svg') && encBtn.innerHTML.includes('BB'));
assert.ok(insBtn.innerHTML.includes('bb-tab-split') && insBtn.innerHTML.includes('bb-tab-mark') && insBtn.innerHTML.includes('<svg') && insBtn.innerHTML.includes('BB'));
assert.strictEqual(els['bb-enc-tab-count'].style.display, 'none', 'unscanned Encounters count stays hidden');
assert.strictEqual(els['bb-ins-tab-count'].style.display, 'none', 'unscanned Insights count stays hidden');

// Local history arrives BEFORE either tab is clicked -> counts show immediately with p / g suffixes
const mkEncMatch = (id, t, players, rm) => ({
  id, t, d: rm ? 180 : 1800, q: 420, m: 'CLASSIC', rm: !!rm,
  me: { id: 'me', n: 'PreloadUser', tag: 'EUW', ic: 1, rel: 'me', c: 'Ahri', r: 'MID', w: true, k: 5, d: 2, a: 6, cs: 200, dmg: 20000, kp: 60 },
  p: players.map(n => ({ id: n, n, tag: 'EUW', ic: 1, rel: 'with', c: 'LeeSin', r: 'JGL', w: true, k: 4, d: 3, a: 8, cs: 150, dmg: 15000, kp: 55 }))
});
ctx.window.__blitzBlockEncounters({
  profileKey: 'euw1/preloaduser#euw',
  matches: {
    E1: mkEncMatch('E1', 1700000001000, ['DuoA', 'OnceB'], false),
    E2: mkEncMatch('E2', 1700000002000, ['DuoA', 'OnceC'], false),
    E3: mkEncMatch('E3', 1700000003000, ['OnceB'], true) // remake excluded
  }
});
ctx.window.__blitzBlockInsights({
  profileKey: 'euw1/preloaduser#euw',
  matches: {
    I1: mkMatch(1),
    I2: mkMatch(2),
    I3: mkMatch(3, { rm: true })
  }
});
assert.strictEqual(els['bb-enc-tab-count'].style.display, 'inline-flex');
assert.strictEqual(els['bb-enc-tab-count'].textContent, '1p');
assert.strictEqual(encBtn.getAttribute('aria-label'), 'BlitzBlock Encounters \u00B7 1 recurring players');
assert.strictEqual(els['bb-ins-tab-count'].style.display, 'inline-flex');
assert.strictEqual(els['bb-ins-tab-count'].textContent, '2g');
assert.strictEqual(insBtn.getAttribute('aria-label'), 'BlitzBlock Insights \u00B7 2 tracked matches');

// Repeat ensure*Tab() calls with unchanged counts must not rewrite textContent (avoids MutationObserver loop)
const encWritesBefore = els['bb-enc-tab-count'].textWrites;
const insWritesBefore = els['bb-ins-tab-count'].textWrites;
ensureEncountersTab();
ensureInsightsTab();
assert.strictEqual(els['bb-enc-tab-count'].textWrites, encWritesBefore, 'unchanged Encounters badge must not rewrite textContent');
assert.strictEqual(els['bb-ins-tab-count'].textWrites, insWritesBefore, 'unchanged Insights badge must not rewrite textContent');

// Navigating to an unscanned profile clears stale counts, and late payload for old profile doesn't clobber it
ctx.location.pathname = '/lol/profile/euw1/FreshUser-EUW';
ensureEncountersTab();
ensureInsightsTab();
assert.strictEqual(els['bb-enc-tab-count'].style.display, 'none');
assert.strictEqual(els['bb-ins-tab-count'].style.display, 'none');
ctx.window.__blitzBlockEncounters({ profileKey: 'euw1/preloaduser#euw', matches: {} });
ctx.window.__blitzBlockInsights({ profileKey: 'euw1/preloaduser#euw', matches: {} });
assert.strictEqual(els['bb-enc-tab-count'].style.display, 'none');
assert.strictEqual(els['bb-ins-tab-count'].style.display, 'none');

// Bulk load (__blitzBlockAllEncounters) while on a profile updates its Encounters badge immediately
ctx.window.__blitzBlockAllEncounters({
  profiles: {
    'euw1/freshuser#euw': {
      F1: mkEncMatch('F1', 1700000001000, ['BulkDuo1', 'BulkDuo2'], false),
      F2: mkEncMatch('F2', 1700000002000, ['BulkDuo1', 'BulkDuo2'], false)
    }
  }
});
assert.strictEqual(els['bb-enc-tab-count'].style.display, 'inline-flex');
assert.strictEqual(els['bb-enc-tab-count'].textContent, '2p');

// (g) Patch Drift semantic sorting (15.2 < 15.9 < 15.10), deltaWr, topChamp & D9-D HTML
const patchMatches = {
  PM1: mkMatch(1, { pv: '15.10', c: 'Ahri', w: true }),
  PM2: mkMatch(2, { pv: '15.10', c: 'Ahri', w: true }),
  PM3: mkMatch(3, { pv: '15.10', c: 'Ahri', w: false }),
  PM4: mkMatch(4, { pv: '15.2', c: 'Orianna', w: false }),
  PM5: mkMatch(5, { pv: '15.2', c: 'Orianna', w: false }),
  PM6: mkMatch(6, { pv: '15.9', c: 'Syndra', w: true }),
  PM7: mkMatch(7, { pv: '15.9', c: 'Syndra', w: false })
};
const aggPatch = insAggregate(patchMatches);
assert.deepStrictEqual(aggPatch.patches.map(p => p.patch), ['15.2', '15.9', '15.10'], 'patches must sort semantically ascending');
assert.strictEqual(aggPatch.patches[0].deltaWr, null);
assert.strictEqual(aggPatch.patches[1].deltaWr, 50);
assert.strictEqual(aggPatch.patches[2].deltaWr, 16.7);
assert.strictEqual(aggPatch.patches[0].topChamp, 'Orianna');
assert.strictEqual(aggPatch.patches[2].topChamp, 'Ahri');
b.matches = patchMatches;
insUi.sub = 'habits';
renderInsightsPanel(prof);
const habHtml = (els['bb-ins-panel'] && els['bb-ins-panel'].innerHTML) || '';
assert.ok(habHtml.includes('Patch Drift') && habHtml.includes('bb-pd-svg') && habHtml.includes('bb-pd-ribbon'), 'D9-D curve and Shift Ribbon must render');
assert.ok(habHtml.includes('bb-ins-season-card-btn') && habHtml.includes('Season Card'), 'Season Card button must render in header');

// (h) Multi-profile __blitzBlockAllInsights & __bbInsightsHelpers (ensureLoaded, CS avg, topChamps, debriefLevers, champSelectScout)
const insH = ctx.window.__bbInsightsHelpers;
assert.ok(insH && typeof insH.ensureLoaded === 'function');
actions.length = 0;
insH.ensureLoaded();
insH.ensureLoaded(); // must not double-request
assert.deepStrictEqual(actions, [['loadAllInsights', '']]);

ctx.window.__blitzBlockAllInsights({
  profiles: {
    'euw1/kestrel#euw': {
      K1: mkMatch(1, { c: 'Ahri', r: 'MID', opp: 'Syndra', w: false, cs: 7.2, gpm: 390, de: 6, kp: 50, vs: 18, tdp: 20, pv: '15.9' }),
      K2: mkMatch(2, { c: 'Ahri', r: 'MID', opp: 'Syndra', w: false, cs: 7.4, gpm: 400, de: 5, kp: 55, vs: 20, tdp: 22, pv: '15.9' }),
      K3: mkMatch(3, { c: 'Orianna', r: 'MID', opp: 'Syndra', w: true, cs: 8.6, gpm: 470, de: 2, kp: 72, vs: 28, tdp: 30, pv: '15.10' }),
      K4: mkMatch(4, { c: 'Orianna', r: 'MID', opp: 'Syndra', w: true, cs: 8.8, gpm: 480, de: 1, kp: 75, vs: 30, tdp: 31, pv: '15.10' }),
      K5: mkMatch(5, { c: 'Ahri', r: 'MID', opp: 'Lux', w: true, cs: 8.2, gpm: 460, de: 2, kp: 70, vs: 26, tdp: 29, pv: '15.10' }),
      K6: mkMatch(6, { c: 'Ahri', r: 'MID', opp: 'Lux', w: true, cs: 8.0, gpm: 455, de: 2, kp: 68, vs: 25, tdp: 28, pv: '15.10' }),
      K7: mkMatch(7, { c: 'Viktor', r: 'MID', opp: 'Zed', w: false, cs: 7.0, gpm: 380, de: 5, kp: 48, vs: 19, tdp: 21, pv: '15.10' })
    }
  }
});
const csAvgAhri = insH.getPersonalCsAvg('Kestrel #EUW', 'Ahri');
assert.strictEqual(csAvgAhri.count, 4);
assert.strictEqual(csAvgAhri.avg, 7.7);
const topMid = insH.getTopChampsByRole('Kestrel#EUW', 'MIDDLE');
assert.strictEqual(topMid[0].champ, 'Ahri');
assert.strictEqual(topMid[0].games, 4);
assert.strictEqual(topMid[1].champ, 'Orianna');
assert.strictEqual(topMid[1].wr, 100);

const dl = insH.getDebriefLevers('Kestrel#EUW', { queueId: 420, deaths: 7, csm: 6.1, gpm: 340, kp: 45, vis: 15, dmg: 19 });
assert.ok(dl && dl.levers.length === 2 && dl.sampleSize === 7, 'getDebriefLevers must return top 2 levers');
assert.ok(typeof dl.levers[0].deltaText === 'string' && typeof dl.levers[0].good === 'boolean');

const scoutDirect = insH.getChampSelectScout('Kestrel#EUW', 'MID', [
  { champ: 'Syndra', name: 'Foe1', role: 'MID', locked: true },
  { champ: 'Lux', name: 'Foe2', role: 'SUP', locked: false },
  { champ: 'Aurora', name: 'Foe3', role: 'TOP', locked: false }
], 'direct');
assert.strictEqual(scoutDirect.myRole, 'MID');
assert.strictEqual(scoutDirect.rows[0].tag, 'Even'); // 2W-2L = 50%
assert.strictEqual(scoutDirect.rows[0].counters[0].champ, 'Orianna');
assert.strictEqual(scoutDirect.rows[0].counters[0].direct, true);
assert.strictEqual(scoutDirect.rows[1].tag, 'Free LP'); // 2W-0L = 100%
assert.strictEqual(scoutDirect.rows[2].tag, 'New'); // 0g
assert.strictEqual(scoutDirect.rows[2].counters[0].direct, false); // role fallback

const scoutRole = insH.getChampSelectScout('Kestrel#EUW', 'MID', [{ champ: 'Syndra', name: 'Foe1', role: 'MID', locked: true }], 'role');
assert.strictEqual(scoutRole.rows[0].counters[0].direct, false);

// Add 3rd Syndra loss to verify Nemesis tag (<45% WR, >=2g)
ctx.window.__blitzBlockAllInsights({
  profiles: { 'euw1/kestrel#euw': { K8: mkMatch(8, { c: 'Ahri', r: 'MID', opp: 'Syndra', w: false }) } }
});
const scoutNem = insH.getChampSelectScout('Kestrel#EUW', 'MID', [{ champ: 'Syndra', name: 'Foe1', role: 'MID', locked: true }], 'direct');
assert.strictEqual(scoutNem.rows[0].tag, 'Nemesis'); // 2W-3L = 40%

// (i) __bbEncountersHelpers: getTopDuo + getMatchUpdates deduplication
const encH = ctx.window.__bbEncountersHelpers;
assert.ok(encH && typeof encH.getTopDuo === 'function' && typeof encH.getMatchUpdates === 'function');
const duo = encH.getTopDuo('euw1/freshuser#euw');
assert.ok(duo && duo.games === 2 && duo.wr === 100);

ctx.window.__blitzBlockAllEncounters({
  profiles: {
    'euw1/dedupuser#euw': {
      EUW1_1001: mkEncMatch('EUW1_1001', 1700000001000, ['BuddyOne'], false)
    }
  }
});
// Same gameId already stored -> must NOT double-count (stays 1g -> not recurring)
const updDup = encH.getMatchUpdates('DedupUser#EUW', {
  gameId: 1001, win: true,
  participants: [{ name: 'BuddyOne', tag: 'EUW', champ: 'LeeSin', team: 100, sameTeam: true }]
});
assert.strictEqual(updDup.length, 0, 'existing gameId must not double-count');

// New gameId not yet stored -> increments +1 -> totalG = 2 (2W-0L with)
const updNew = encH.getMatchUpdates('DedupUser#EUW', {
  gameId: 1002, win: true,
  participants: [
    { name: 'DedupUser', tag: 'EUW', champ: 'Ahri', team: 100, sameTeam: true },
    { name: 'BuddyOne', tag: 'EUW', champ: 'LeeSin', team: 100, sameTeam: true }
  ]
});
assert.strictEqual(updNew.length, 1);
assert.strictEqual(updNew[0].name, 'BuddyOne');
assert.strictEqual(updNew[0].withW, 2);
assert.strictEqual(updNew[0].withL, 0);
assert.strictEqual(updNew[0].totalG, 2);

// (j) Fallback debrief: skips missing/null/0 fallback levers & never increments W/L
const fbLevers = insH.getDebriefLevers('Kestrel#EUW', {
  fallback: true, deaths: 2, csm: 7.5, gpm: null, visionScore: undefined, dmgShare: null, kp: 0
});
assert.ok(fbLevers && fbLevers.levers.length === 2, 'fallback debrief should only evaluate valid metrics');
assert.deepStrictEqual(Array.from(fbLevers.levers, x => x.label).sort(), ['CS / min', 'Deaths'], 'fallback debrief must skip missing/0 levers');
const fbEmpty = insH.getDebriefLevers('Kestrel#EUW', {
  fallback: true, deaths: null, csm: null, gpm: null, visionScore: null, dmgShare: null, kp: null
});
assert.strictEqual(fbEmpty, null, 'fallback debrief with no valid stats returns null');

// Fallback debrief in getMatchUpdates: must NOT add fake loss or increment 1g -> 2g
ctx.window.__blitzBlockAllEncounters({
  profiles: {
    'euw1/fbuser#euw': {
      EUW1_2001: mkEncMatch('EUW1_2001', 1700000001000, ['PriorDuo', 'OncePlayer'], false),
      EUW1_2002: mkEncMatch('EUW1_2002', 1700000002000, ['PriorDuo'], false)
    }
  }
});
const fbEnc = encH.getMatchUpdates('FbUser#EUW', {
  fallback: true, gameId: 2003,
  participants: [
    { name: 'PriorDuo', tag: 'EUW', champ: 'LeeSin', team: 100, sameTeam: true },
    { name: 'OncePlayer', tag: 'EUW', champ: 'Lux', team: 100, sameTeam: true }
  ]
});
assert.strictEqual(fbEnc.length, 1, 'fallback debrief must not promote 1g player to recurring');
assert.strictEqual(fbEnc[0].name, 'PriorDuo');
assert.strictEqual(fbEnc[0].withW, 2);
assert.strictEqual(fbEnc[0].withL, 0, 'fallback debrief must not add a fake loss');

// (k) Async bulk load callbacks + insCssHsl prefers body tokens (Default Blitz theme)
const liveBefore = calls.liveHud, hoverBefore = calls.hoverList, postBefore = calls.postGame;
ctx.hoverSheetOpen = true;
ctx.window.__blitzBlockAllInsights({ profiles: {} });
assert.strictEqual(calls.liveHud, liveBefore + 1, '__blitzBlockAllInsights must trigger renderLiveHud');
assert.strictEqual(calls.hoverList, hoverBefore + 1, '__blitzBlockAllInsights must trigger renderHoverList when open');
ctx.window.__blitzBlockAllEncounters({ profiles: {} });
assert.strictEqual(calls.postGame, postBefore + 1, '__blitzBlockAllEncounters must trigger renderPostGameDebrief');
assert.strictEqual(insCssHsl('--primary-hsl', '266deg 100% 79%', 1), 'hsla(354, 100%, 60%, 1)', 'insCssHsl must prefer document.body tokens for Default Blitz theme');
bodyEl._vars['--primary-hsl'] = '';
assert.strictEqual(insCssHsl('--primary-hsl', '266deg 100% 79%', 1), 'hsla(266, 100%, 79%, 1)', 'insCssHsl falls back to documentElement');
'@

$bootFile = Join-Path ([IO.Path]::GetTempPath()) "bb-bootstrap-src-$tag.js"
$bootHarnessFile = Join-Path ([IO.Path]::GetTempPath()) "bb-bootstrap-test-$tag.js"
$bootHarness = @'
const assert = require('assert'), fs = require('fs'), vm = require('vm');
const src = fs.readFileSync(process.argv[2], 'utf8');
const runFadeScenario = (reducedMotion, hasViewTransition = true) => {
  const styles = Object.create(null);
  const vts = [];
  const rootClasses = new Set();
  const rootEl = { classList: { add: (c) => rootClasses.add(c), remove: (c) => rootClasses.delete(c), contains: (c) => rootClasses.has(c) } };
  const bodyEl = { classList: { toggle() {}, add() {}, remove() {}, contains() { return false; } }, append() {}, appendChild() {} };
  const headEl = { append(el) { el.isConnected = true; if (el.id) styles[el.id] = el; } };
  const doc = {
    documentElement: rootEl, body: bodyEl, head: headEl, title: 'Blitz', hidden: false,
    getElementById: (id) => styles[id] || null,
    createElement: (tag) => ({ tagName: tag, id: '', textContent: '', isConnected: false, style: {}, classList: { add() {}, remove() {}, toggle() {}, contains() { return false; } }, setAttribute() {}, querySelector: () => null, querySelectorAll: () => [], addEventListener() {} }),
    querySelector: () => null, querySelectorAll: () => [],
    addEventListener() {}
  };
  // Mock defers the update callback, like the real API (it runs after the old snapshot is captured).
  // finish() ends the fade animation, like the real `finished` promise resolving.
  if (hasViewTransition) doc.startViewTransition = (cb) => { let finish; const finished = new Promise(r => { finish = r; }); vts.push(cb); vts[vts.length - 1].finish = finish; return { ready: Promise.resolve(), finished }; };
  const win = {
    innerWidth: 1280, innerHeight: 800,
    addEventListener() {},
    matchMedia: (q) => ({ matches: reducedMotion && q.includes('reduce') })
  };
  const ctx = {
    window: win, document: doc, location: { origin: 'https://blitzapp.gg', pathname: '/' },
    MutationObserver: class { observe() {} },
    requestAnimationFrame: () => 0,
    setTimeout: () => 0, clearTimeout() {},
    console, Math, Date, Number, String, Boolean, Array, Object, Set, Map, JSON, RegExp, Error, Promise, isFinite, isNaN, encodeURIComponent, decodeURIComponent
  };
  vm.runInNewContext(src, ctx);
  const theme = () => (styles['blitzblock-theme-style'] || {}).textContent;
  return { vts, theme, win, rootClasses };
};
const A = ':root { --shade9: #12090c; }', B = ':root { --shade9: #07101f; }';

// Boot applies instantly; a theme change crossfades via one view transition; rapid switches coalesce; same theme is a no-op.
const s = runFadeScenario(false);
assert.strictEqual(s.vts.length, 0, 'Initial boot must not start a view transition');
assert.strictEqual(s.theme(), ':root { --shade9: #120e1e; }', 'Initial boot applies theme immediately');
s.win.__blitzBlockSync({ themeCss: A, adOnly: false });
assert.strictEqual(s.vts.length, 1, 'Theme switch must start one view transition');
assert.strictEqual(s.rootClasses.has('bb-theme-vt'), true, 'Theme switch must suppress site view-transition names');
assert.strictEqual(s.theme(), ':root { --shade9: #120e1e; }', 'Old theme must stay until the transition snapshot is taken');
s.win.__blitzBlockSync({ themeCss: B, adOnly: false });
assert.strictEqual(s.vts.length, 1, 'Rapid switch while pending must not stack transitions');
assert.strictEqual(s.theme(), ':root { --shade9: #120e1e; }', 'Rapid switch must not apply early');
s.vts[0]();
assert.strictEqual(s.theme(), B, 'Transition callback applies the latest theme');
s.win.__blitzBlockSync({ themeCss: B, adOnly: false });
assert.strictEqual(s.vts.length, 1, 'Unchanged themeCss must not start a transition');

// Reduced motion or no View Transitions API: swap instantly.
for (const r of [runFadeScenario(true), runFadeScenario(false, false)]) {
  r.win.__blitzBlockSync({ themeCss: A, adOnly: false });
  assert.strictEqual(r.vts.length, 0, 'Fallback must not start a view transition');
  assert.strictEqual(r.theme(), A, 'Fallback applies theme immediately');
}

(async () => {
  const tick = () => new Promise(r => setImmediate(r));
  // A change that lands mid-fade waits for that fade, then gets its own crossfade (no skip/jump).
  s.win.__blitzBlockSync({ themeCss: A, adOnly: false });
  assert.strictEqual(s.vts.length, 1, 'Change during a running fade must not skip it with a new transition');
  assert.strictEqual(s.theme(), B, 'Change during a running fade must not apply mid-animation');
  s.vts[0].finish(); await tick();
  assert.strictEqual(s.vts.length, 2, 'Queued change must crossfade once the running fade ends');
  assert.strictEqual(s.rootClasses.has('bb-theme-vt'), true, 'Queued crossfade keeps site view-transition names suppressed');
  s.vts[1](); s.vts[1].finish(); await tick();
  assert.strictEqual(s.theme(), A, 'Queued crossfade applies the latest theme');
  assert.strictEqual(s.rootClasses.has('bb-theme-vt'), false, 'Finished crossfade clears bb-theme-vt');
  assert.strictEqual(s.vts.length, 2, 'No extra transition once settled');

  // Game ends (A -> B) then back to A before the fade ends: settles on A without another fade.
  s.win.__blitzBlockSync({ themeCss: B, adOnly: false });
  s.win.__blitzBlockSync({ themeCss: A, adOnly: false });
  s.vts[2](); s.vts[2].finish(); await tick();
  assert.strictEqual(s.theme(), A, 'Callback applies the latest theme');
  assert.strictEqual(s.vts.length, 3, 'Settled theme needs no follow-up transition');
})().catch(e => { console.error(e); process.exit(1); });
'@
try {
    $utf8NoBom = [Text.UTF8Encoding]::new($false)
    [IO.File]::WriteAllText($scriptFile, "$encJs`n$insJs", $utf8NoBom)
    [IO.File]::WriteAllText($harnessFile, $harness, $utf8NoBom)
    & node --check $scriptFile
    if ($LASTEXITCODE) { throw 'Insights/Encounters JS syntax check failed.' }
    $uiType = $asm.GetType('BlitzBlockUi')
    if ($uiType) {
        $bootMethod = $uiType.GetMethod('BuildBootstrapScript', $flags)
        if ($bootMethod) {
            $bootJs = $bootMethod.Invoke($null, @('{"themeCss":":root { --shade9: #120e1e; }","adOnly":false}'))
            [IO.File]::WriteAllText($bootFile, $bootJs, $utf8NoBom)
            & node --check $bootFile
            if ($LASTEXITCODE) { throw 'BlitzBlockUi bootstrap JS syntax check failed.' }
            [IO.File]::WriteAllText($bootHarnessFile, $bootHarness, $utf8NoBom)
            & node $bootHarnessFile $bootFile
            if ($LASTEXITCODE) { throw 'BlitzBlockUi theme crossfade JS checks failed.' }
        }
    }
    & node $harnessFile $scriptFile
    if ($LASTEXITCODE) { throw 'Insights JS unit checks failed.' }
} finally {
    Remove-Item -LiteralPath $scriptFile, $harnessFile, $bootFile, $bootHarnessFile -Force -ErrorAction SilentlyContinue
}
'Insights JS syntax and aggregation checks passed.'
