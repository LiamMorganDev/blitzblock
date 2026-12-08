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
const mkEl = (tag) => ({
  tagName: tag, id: '', innerHTML: '', textContent: '', style: {}, dataset: {},
  classList: { add() {}, remove() {}, toggle() {}, contains() { return false; } },
  setAttribute() {}, getAttribute() { return null; },
  querySelector() { return null; }, querySelectorAll() { return []; },
  addEventListener() {}, remove() { if (this.id) delete els[this.id]; },
  append() {}, appendChild(c) { if (c && c.id) els[c.id] = c; return c; }
});
const nav = Object.assign(mkEl('nav'), { parentElement: {}, insertAdjacentElement(_p, el) { if (el && el.id) els[el.id] = el; } });
const ctx = {
  console, Math, Date, Number, String, Boolean, Array, Object, Set, Map, JSON, RegExp, Error,
  isFinite, isNaN, encodeURIComponent, decodeURIComponent,
  state: { adOnly: false }, sendAction: () => {},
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
vm.runInNewContext(src + '\n;globalThis.__api = { insExtractRecord, insNeedsBackfill, insAggregate, renderInsightsPanel, insUi, insGetBucket };', ctx);
const { insExtractRecord, insNeedsBackfill, insAggregate, renderInsightsPanel, insUi, insGetBucket } = ctx.__api;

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
