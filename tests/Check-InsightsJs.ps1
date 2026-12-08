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
const ctx = {
  console, Math, Date, Number, String, Boolean, Array, Object, Set, Map, JSON, RegExp, Error,
  isFinite, isNaN, encodeURIComponent, decodeURIComponent, parseProfilePath,
  state: { adOnly: false }, sendAction: (a, v) => { actions.push([a, v]); },
  esc: (s) => String(s || '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c])),
  location: { pathname: '/lol/profile/euw1/TestUser-EUW' },
  window: { innerWidth: 1280, innerHeight: 800, addEventListener() {} },
  document: {
    body: { appendChild(c) { if (c && c.id) els[c.id] = c; return c; } },
    getElementById: (id) => els[id] || null,
    querySelector: (sel) => (sel === 'nav.page-tabs' ? nav : null),
    querySelectorAll: () => [], createElement: mkEl, addEventListener() {}
  }
};
ctx.globalThis = ctx;
vm.runInNewContext(src + '\n;globalThis.__api = { insExtractRecord, insNeedsBackfill, insAggregate, renderInsightsPanel, insUi, insGetBucket, encGetBucket, ensureEncountersTab, ensureInsightsTab, bbTabHtml };', ctx);
const { insExtractRecord, insNeedsBackfill, insAggregate, renderInsightsPanel, insUi, insGetBucket, encGetBucket, ensureEncountersTab, ensureInsightsTab, bbTabHtml } = ctx.__api;

// (a) insExtractRecord: SR & ARAM
const mkRaw = (qId, mode, pos, oppChamp, firstDrag) => ({
  info: {
    queueId: qId, gameMode: mode, gameCreation: 1700000000000, gameDuration: 1800,
    teams: [{ teamId: 100, objectives: { dragon: { first: firstDrag, kills: firstDrag ? 2 : 0 } } }],
    participants: [
      { riotIdGameName: 'TestUser', riotIdTagline: 'EUW', teamId: 100, teamPosition: pos, championName: 'Ahri', win: true,
        kills: 8, deaths: 2, assists: 6, totalMinionsKilled: 210, neutralMinionsKilled: 30, goldEarned: 13500, totalDamageDealtToChampions: 25000 },
      { riotIdGameName: 'Enemy', riotIdTagline: 'EUW', teamId: 200, teamPosition: pos, championName: oppChamp, win: false,
        kills: 2, deaths: 8, assists: 1, totalDamageDealtToChampions: 12000 }
    ]
  }
});
const sr = insExtractRecord('EUW1_SR', mkRaw(420, 'CLASSIC', 'MIDDLE', 'Orianna', true), 'TestUser', 'EUW');
assert.strictEqual(sr.cs, 8); assert.strictEqual(sr.gpm, 450); assert.strictEqual(sr.opp, 'Orianna'); assert.strictEqual(sr.fd, true);
const aram = insExtractRecord('EUW1_AR', mkRaw(450, 'ARAM', '', 'Lux', false), 'TestUser', 'EUW');
assert.strictEqual(aram.opp, ''); assert.strictEqual(aram.fd, false);
assert.strictEqual(typeof aram.cs, 'number'); assert.strictEqual(typeof aram.gpm, 'number');

// (b) insNeedsBackfill
assert.strictEqual(insNeedsBackfill({ rm: true }), false);
assert.strictEqual(insNeedsBackfill({ rm: false, cs: 4.5, gpm: 480, opp: '', fd: false }), false);
for (const k of ['cs', 'gpm', 'opp', 'fd']) {
  const mNull = { rm: false, cs: 7, gpm: 400, opp: 'Zed', fd: true, [k]: null };
  const mMiss = { rm: false, cs: 7, gpm: 400, opp: 'Zed', fd: true }; delete mMiss[k];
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
'@

try {
    $utf8NoBom = [Text.UTF8Encoding]::new($false)
    [IO.File]::WriteAllText($scriptFile, "$encJs`n$insJs", $utf8NoBom)
    [IO.File]::WriteAllText($harnessFile, $harness, $utf8NoBom)
    & node --check $scriptFile
    if ($LASTEXITCODE) { throw 'Insights/Encounters JS syntax check failed.' }
    & node $harnessFile $scriptFile
    if ($LASTEXITCODE) { throw 'Insights JS unit checks failed.' }
} finally {
    Remove-Item -LiteralPath $scriptFile, $harnessFile -Force -ErrorAction SilentlyContinue
}
'Insights JS syntax and aggregation checks passed.'
