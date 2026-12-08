#!/usr/bin/env bash
# Writes one Cross-language benchmark run into a checkout of the benchmark-results branch and rewrites the branch's index.
# Artifacts and job summaries expire, so the branch keeps every run's reports and data.
#
# Usage: publish-results.sh <artifacts-dir> <results-dir> <run-id>
#   <artifacts-dir> holds the run's xlang-<arch>-<run-id> folders, as `gh run download` and download-artifact write them.
#   <results-dir> is the branch's checkout.
#   GH_REPO names the repository. The run's date, branch and commit come from `gh run view`.
#
# A run lands in <date>-<run-id>/: README.md, meta.json, and per architecture every report's .md and its .json gzipped.
set -euo pipefail
shopt -s nullglob

artifacts=$1
results=$2
run_id=$3
repo=${GH_REPO:?GH_REPO names the repository}

run=$(gh run view "$run_id" --repo "$repo" --json createdAt,headBranch,headSha,url)
dir="$(jq -r '.createdAt[:10]' <<<"$run")-${run_id}"
out="${results}/${dir}"
rm -rf "$out"
mkdir -p "$out"

archs=()
for src in "$artifacts"/xlang-*-"$run_id"; do
  arch=$(basename "$src")
  arch=${arch#xlang-}
  arch=${arch%-"$run_id"}
  mkdir -p "$out/$arch"
  reports=()
  for f in "$src"/*/*.md; do
    cp "$f" "$out/$arch/"
    reports+=("$(basename "$f")")
  done
  # -n leaves out the name and time, so the same data gives the same bytes.
  for f in "$src"/*/*.json; do
    gzip -9nc "$f" >"$out/$arch/$(basename "$f").gz"
  done
  # Every report records the machine. run.json comes first, since its entries and CLIs are the run's.
  machine=""
  for f in "$src"/run/run.json "$src"/*/*.json; do
    if [ -f "$f" ]; then
      machine=$f
      break
    fi
  done
  if [ -z "$machine" ]; then
    archs+=("$(jq -nc --arg arch "$arch" '{arch: $arch, reports: []}')")
    continue
  fi
  archs+=("$(jq -c --arg arch "$arch" --args '
    .Machine as $m
    | {
        arch: $arch,
        cpu: (try ($m.Lscpu | capture("Model name:\\s*(?<v>[^\\n]+)").v) catch null),
        kernel: $m.Kernel,
        runtime: $m.Runtime,
        image: $m.Image,
        featherqr: ([.Results[] | select(.Library == "FeatherQR") | .LibraryVersion][0]),
        entries: ([.Results[].Key] | unique | length),
        clis: ([.Results[].Cli] | unique | length),
        reports: $ARGS.positional
      }' "${reports[@]}" <"$machine")")
done
if [ ${#archs[@]} -eq 0 ]; then
  echo "no xlang-*-${run_id} folder in ${artifacts}" >&2
  exit 1
fi

printf '%s\n' "${archs[@]}" | jq -s --argjson run "$run" --arg dir "$dir" --arg id "$run_id" '{
    dir: $dir,
    date: $run.createdAt[:10],
    runId: ($id | tonumber),
    url: $run.url,
    branch: $run.headBranch,
    commit: $run.headSha,
    featherqr: ([.[].featherqr | select(.)][0]),
    archs: .
  }' >"$out/meta.json"

spec="https://github.com/${repo}/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md"

jq -r --arg repo "$repo" --arg spec "$spec" '
  "# Cross-language benchmark, \(.date)",
  "",
  "FeatherQR \(.featherqr // "?") at [\(.commit[:7])](https://github.com/\($repo)/commit/\(.commit)) on `\(.branch)`, [Actions run \(.runId)](\(.url)). Only ratios within one run are results, as [the spec](\($spec)) explains.",
  "",
  "| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |",
  "|---|---|---:|---:|---|---|---|---|",
  (.archs[] | .arch as $a | "| \($a) | \(.cpu // "") | \(.entries // "") | \(.clis // "") | \(.kernel // "") | \(.runtime // "") | `\((.image // "")[:19])` | \([.reports[] | "[\(.)](\($a)/\(.))"] | join(", ")) |"),
  "",
  "Each architecture folder also holds every report'"'"'s JSON, gzipped. The collector'"'"'s `agree` command reads two `run.json` files."
' "$out/meta.json" >"$out/README.md"

# The index is rebuilt from every run's meta.json, newest first.
metas=("$results"/*/meta.json)
jq -rs --arg spec "$spec" --arg repo "$repo" '
  "# Cross-language benchmark results",
  "",
  "Every run of the `Cross-language benchmark` workflow, newest first. [The spec](\($spec)) describes what is measured and how to read it: only ratios within one run are results, since a hosted runner'"'"'s CPU model changes between jobs.",
  "",
  "| Date | FeatherQR | Commit | Branch | Machines | Actions run |",
  "|---|---|---|---|---|---|",
  (sort_by(.date, .runId) | reverse | .[]
    | "| [\(.date)](\(.dir)/README.md) | \(.featherqr // "") | [\(.commit[:7])](https://github.com/\($repo)/commit/\(.commit)) | `\(.branch)` | \([.archs[] | "\(.arch) \(.cpu // "")"] | join("<br>")) | [\(.runId)](\(.url)) |")
' "${metas[@]}" >"$results/README.md"

echo "wrote ${out} and ${results}/README.md" >&2
