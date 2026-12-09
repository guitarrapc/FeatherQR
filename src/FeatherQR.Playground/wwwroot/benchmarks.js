// The Benchmarks page: the charts of the newest cross-language run on main, read from the benchmark-results branch.
import './theme.js';
import { BRANCH_URL, LATEST_URL, readRun } from './benchmark-results.js';

const status = document.getElementById('benchmarks-status');
const runView = document.getElementById('benchmarks-run');

function link(text, href) {
  const a = document.createElement('a');
  a.href = href;
  a.target = '_blank';
  a.rel = 'noopener noreferrer';
  a.textContent = text;
  return a;
}

function showStatus(text, isError) {
  status.replaceChildren(text, ' The ', link('benchmark-results branch', BRANCH_URL), ' has every run.');
  status.classList.toggle('is-error', isError);
  status.hidden = false;
}

function caption(run) {
  const p = document.createElement('p');
  const version = run.version ? `FeatherQR ${run.version}` : 'FeatherQR';
  p.append(
    `${run.date}, ${version} at `, link(run.commit.text, run.commit.url),
    ` on ${run.branch}, Actions run `, link(run.actions.text, run.actions.url),
    '. ', link('The run\'s page', run.page), ' has a chart for every entry.',
  );
  return p;
}

function chart({ src, alt }) {
  const a = link('', src);
  a.className = 'benchmarks__chart';
  const img = document.createElement('img');
  img.src = src;
  img.alt = alt;
  img.decoding = 'async';
  img.addEventListener('error', () => {
    const note = document.createElement('p');
    note.className = 'status-line is-error';
    note.textContent = `This chart could not be loaded: ${alt}`;
    a.replaceWith(note);
  });
  a.append(img);
  return a;
}

function architecture({ heading, charts }) {
  const section = document.createElement('section');
  section.className = 'panel benchmarks__architecture';
  const h2 = document.createElement('h2');
  h2.textContent = heading;
  section.append(h2, ...charts.map(chart));
  return section;
}

async function load() {
  let run = null;
  try {
    const response = await fetch(LATEST_URL, { cache: 'no-cache' });
    if (response.ok) run = readRun(await response.json());
  } catch {
    run = null;
  }
  if (!run) {
    showStatus('The newest run could not be loaded.', true);
    return;
  }
  if (run.architectures.length === 0) {
    showStatus(`The newest run, ${run.date}, has no charts.`, false);
    return;
  }
  status.hidden = true;
  runView.replaceChildren(caption(run), ...run.architectures.map(architecture));
  runView.hidden = false;
}

load();
