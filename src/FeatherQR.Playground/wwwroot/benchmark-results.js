// What the Benchmarks page shows of the cross-language results on the benchmark-results branch.
// The page reads the branch from outside, so it builds every address itself and takes from the file only names it checked.

const REPOSITORY = 'https://github.com/guitarrapc/FeatherQR';
const RAW = 'https://raw.githubusercontent.com/guitarrapc/FeatherQR/benchmark-results/';

/** The meta.json of the run the branch's index shows, which publish-results.sh writes. */
export const LATEST_URL = `${RAW}latest.json`;
export const BRANCH_URL = `${REPOSITORY}/tree/benchmark-results`;

// Each chart's report, its file, its title, and what a bar stands for.
const CHARTS = [
  ['run.md', 'summary', 'Time against FeatherQR', 'library, operation and symbology'],
  ['run.md', 'time', 'Time per call on a URL in a Standard QR code', 'library and operation'],
  ['accuracy.md', 'accuracy', 'Images read', 'library and image set'],
];

const RUN_FOLDER = /^\d{4}-\d{2}-\d{2}-\d+$/;
const DATE = /^\d{4}-\d{2}-\d{2}$/;
const COMMIT = /^[0-9a-f]{40}$/;
const ARCHITECTURE = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

const isObject = value => typeof value === 'object' && value !== null && !Array.isArray(value);
const isText = value => typeof value === 'string';
const isMissingOrText = value => value === null || value === undefined || isText(value);

/**
 * The run that a latest.json describes, as the page shows it, or null when the file does not describe one.
 * A chart is shown when its report is listed, and an architecture with no chart is left out.
 */
export function readRun(meta) {
  if (!isObject(meta)) return null;
  const { dir, date, runId, branch, commit, featherqr, archs } = meta;
  if (!isText(dir) || !RUN_FOLDER.test(dir) || !isText(date) || !DATE.test(date)) return null;
  if (!Number.isSafeInteger(runId) || runId <= 0 || !isText(commit) || !COMMIT.test(commit)) return null;
  if (!isText(branch) || branch === '' || !isMissingOrText(featherqr) || !Array.isArray(archs)) return null;

  const architectures = [];
  for (const entry of archs) {
    if (!isObject(entry) || !isText(entry.arch) || !ARCHITECTURE.test(entry.arch)) return null;
    if (!isMissingOrText(entry.cpu) || !Array.isArray(entry.reports)) return null;
    const heading = entry.cpu ? `${entry.arch}, ${entry.cpu}` : entry.arch;
    const charts = CHARTS
      .filter(([report]) => entry.reports.includes(report))
      .map(([, name, title, bar]) => ({
        src: `${RAW}${dir}/${entry.arch}/charts/${name}.svg`,
        alt: `${title} on ${heading}: a bar for each ${bar}.`,
      }));
    if (charts.length === 0) continue;
    architectures.push({ heading, charts });
  }

  return {
    date,
    version: featherqr ?? '',
    branch,
    commit: { text: commit.slice(0, 7), url: `${REPOSITORY}/commit/${commit}` },
    actions: { text: String(runId), url: `${REPOSITORY}/actions/runs/${runId}` },
    page: `${REPOSITORY}/blob/benchmark-results/${dir}/README.md`,
    architectures,
  };
}
