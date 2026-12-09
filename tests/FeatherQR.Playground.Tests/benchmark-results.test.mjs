import test from 'node:test';
import assert from 'node:assert/strict';
import { BRANCH_URL, LATEST_URL, readRun } from '../../src/FeatherQR.Playground/wwwroot/benchmark-results.js';

const raw = 'https://raw.githubusercontent.com/guitarrapc/FeatherQR/benchmark-results/';
const github = 'https://github.com/guitarrapc/FeatherQR';

// The fields of latest.json the page reads, as publish-results.sh writes them.
function meta(change = {}) {
  return {
    dir: '2026-12-08-48151019924',
    date: '2026-12-08',
    runId: 48151019924,
    url: 'https://github.com/guitarrapc/FeatherQR/actions/runs/48151019924',
    branch: 'main',
    commit: 'c0386ed279efbda66423c5bbba471ccb91789685',
    featherqr: '2.0.0-rc.2',
    archs: [
      { arch: 'linux-arm64', cpu: 'Neoverse-N2', reports: ['cold.md', 'run.md'] },
      { arch: 'linux-x64', cpu: 'AMD EPYC 9V45 96-Core Processor', reports: ['cold.md', 'run.md'] },
    ],
    ...change,
  };
}

test('the page reads the branch it links', () => {
  assert.equal(LATEST_URL, `${raw}latest.json`);
  assert.equal(BRANCH_URL, `${github}/tree/benchmark-results`);
});

test('a run reads as the page shows it', () => {
  const chart = (arch, name) => `${raw}2026-12-08-48151019924/${arch}/charts/${name}.svg`;
  assert.deepEqual(readRun(meta()), {
    date: '2026-12-08',
    version: '2.0.0-rc.2',
    branch: 'main',
    commit: { text: 'c0386ed', url: `${github}/commit/c0386ed279efbda66423c5bbba471ccb91789685` },
    actions: { text: '48151019924', url: `${github}/actions/runs/48151019924` },
    page: `${github}/blob/benchmark-results/2026-12-08-48151019924/README.md`,
    architectures: [
      {
        heading: 'linux-arm64, Neoverse-N2',
        charts: [
          { src: chart('linux-arm64', 'summary'), alt: 'Time against FeatherQR on linux-arm64, Neoverse-N2: a bar for each library, operation and symbology.' },
          { src: chart('linux-arm64', 'time'), alt: 'Time per call on a URL in a Standard QR code on linux-arm64, Neoverse-N2: a bar for each library and operation.' },
        ],
      },
      {
        heading: 'linux-x64, AMD EPYC 9V45 96-Core Processor',
        charts: [
          { src: chart('linux-x64', 'summary'), alt: 'Time against FeatherQR on linux-x64, AMD EPYC 9V45 96-Core Processor: a bar for each library, operation and symbology.' },
          { src: chart('linux-x64', 'time'), alt: 'Time per call on a URL in a Standard QR code on linux-x64, AMD EPYC 9V45 96-Core Processor: a bar for each library and operation.' },
        ],
      },
    ],
  });
});

test('every address comes from the repository, not from the file', () => {
  // The url field names the run too, but the page builds the address from the run ID.
  const run = readRun(meta({ url: 'https://example.com/run' }));
  const addresses = [run.commit.url, run.actions.url, run.page, ...run.architectures.flatMap(a => a.charts.map(c => c.src))];
  for (const address of addresses) assert.ok(address.startsWith(raw) || address.startsWith(`${github}/`), address);
});

test('an architecture with no report has no charts, so the page leaves it out', () => {
  const run = readRun(meta({ archs: [{ arch: 'linux-arm64', reports: [] }, { arch: 'linux-x64', cpu: 'AMD EPYC', reports: ['run.md'] }] }));
  assert.deepEqual(run.architectures.map(a => a.heading), ['linux-x64, AMD EPYC']);
});

test('a chart is shown when its report is listed', () => {
  const files = reports => readRun(meta({ archs: [{ arch: 'linux-x64', reports }] })).architectures.flatMap(a => a.charts.map(c => c.src.split('/').pop()));
  assert.deepEqual(files(['run.md']), ['summary.svg', 'time.svg']);
  assert.deepEqual(files(['accuracy.md']), ['accuracy.svg']);
  assert.deepEqual(files(['accuracy.md', 'cold.md', 'run.md']), ['summary.svg', 'time.svg', 'accuracy.svg']);
  // Only the run and accuracy reports have a chart the page shows.
  assert.deepEqual(files(['cold.md', 'outside.md']), []);
});

test('the accuracy chart reads as the page shows it', () => {
  const run = readRun(meta({ archs: [{ arch: 'linux-x64', cpu: 'AMD EPYC', reports: ['accuracy.md'] }] }));
  assert.deepEqual(run.architectures, [{
    heading: 'linux-x64, AMD EPYC',
    charts: [{
      src: `${raw}2026-12-08-48151019924/linux-x64/charts/accuracy.svg`,
      alt: 'Images read on linux-x64, AMD EPYC: a bar for each library and image set.',
    }],
  }]);
});

test('a run with no report on any architecture reads with none', () => {
  assert.deepEqual(readRun(meta({ archs: [{ arch: 'linux-x64', reports: [] }] })).architectures, []);
});

test('an architecture with no CPU model is headed by its name', () => {
  for (const cpu of [null, undefined, '']) {
    const run = readRun(meta({ archs: [{ arch: 'linux-x64', cpu, reports: ['run.md'] }] }));
    assert.equal(run.architectures[0].heading, 'linux-x64');
    assert.match(run.architectures[0].charts[0].alt, /^Time against FeatherQR on linux-x64: /);
  }
});

test('a run with no FeatherQR version reads with an empty one', () => {
  for (const featherqr of [null, undefined]) assert.equal(readRun(meta({ featherqr })).version, '');
});

test('a file that does not describe a run reads as none', () => {
  const arch = change => ({ archs: [{ arch: 'linux-x64', cpu: 'AMD EPYC', reports: ['run.md'], ...change }] });
  const cases = [
    ['no object', null],
    ['an array', []],
    ['a string', 'latest'],
    ['no folder', meta({ dir: undefined })],
    ['a folder that leaves the branch', meta({ dir: '../main' })],
    ['a folder with a path', meta({ dir: '2026-12-08-1/x' })],
    ['a folder that is not a date and run', meta({ dir: 'latest' })],
    ['no date', meta({ date: undefined })],
    ['a date that is not one', meta({ date: '12/08/2026' })],
    ['a run ID as text', meta({ runId: '48151019924' })],
    ['a run ID of zero', meta({ runId: 0 })],
    ['a fractional run ID', meta({ runId: 1.5 })],
    ['a short commit', meta({ commit: 'c0386ed' })],
    ['a commit that is not hex', meta({ commit: 'z'.repeat(40) })],
    ['no branch', meta({ branch: '' })],
    ['a version that is not text', meta({ featherqr: 2 })],
    ['no architectures', meta({ archs: undefined })],
    ['architectures that are not a list', meta({ archs: { arch: 'linux-x64' } })],
    ['an architecture that is not an object', meta({ archs: ['linux-x64'] })],
    ['an architecture with a path', meta(arch({ arch: 'linux/x64' }))],
    ['an architecture that leaves the run', meta(arch({ arch: '..' }))],
    ['an architecture in capitals', meta(arch({ arch: 'Linux-x64' }))],
    ['a CPU that is not text', meta(arch({ cpu: 7763 }))],
    ['reports that are not a list', meta(arch({ reports: 'run.md' }))],
  ];
  for (const [name, value] of cases) assert.equal(readRun(value), null, name);
});
