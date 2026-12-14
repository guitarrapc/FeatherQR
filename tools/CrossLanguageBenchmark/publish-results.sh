#!/usr/bin/env bash
# Writes Cross-language benchmark runs into a checkout of the benchmark-results branch.
# Artifacts and job summaries expire, so the branch keeps every run's reports and data.
#
# Usage: publish-results.sh <results-dir> [<artifacts-dir> <run-id>]
#   <results-dir> is the branch's checkout.
#   With <artifacts-dir> and <run-id>, the run's xlang-<arch>-<run-id> folders, as `gh run download` and download-artifact write
#   them, are added first. The run's date, branch and commit come from `gh run view`.
#   Every run's charts and README and the index are then written again, so a change to them reaches every run.
#   GH_REPO names the repository. charts.cs runs with `dotnet run`.
#
# A run lands in <date>-<run-id>/: README.md, meta.json, and per architecture every report's .md, its .json gzipped and charts/.
# The branch's README.md is the index, and latest.json is the meta.json of the run the index shows.
# latest/<arch>/ holds the newest accuracy charts at a path that does not change, for the repository's README.
set -euo pipefail
shopt -s nullglob

results=$1
repo=${GH_REPO:?GH_REPO names the repository}
here=$(cd "$(dirname "$0")" && pwd)
spec="https://github.com/${repo}/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md"

if [ $# -ge 3 ]; then
  artifacts=$2
  run_id=$3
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
          featherqr: ([(.Results // [])[], (.Readers // [])[] | select(.Library == "FeatherQR") | .LibraryVersion][0]),
          entries: (if .Results then [.Results[].Key] | unique | length else null end),
          clis: (if .Results then [.Results[].Cli] | unique | length else null end),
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
fi

metas=("$results"/*/meta.json)
if [ ${#metas[@]} -eq 0 ]; then
  echo "no run in ${results}" >&2
  exit 1
fi
dirs=()
for meta in "${metas[@]}"; do
  dirs+=("$(dirname "$meta")")
done
dotnet run "$here/charts.cs" -- "${dirs[@]}"

# Writes the named charts of one architecture that exist, as Markdown images.
charts() {
  local folder=$1 path=$2 arch=$3
  shift 3
  local name
  for name in "$@"; do
    if [ -f "${folder}/${arch}/charts/${name}.svg" ]; then
      echo ""
      echo "![${arch} ${name}](${path}${arch}/charts/${name}.svg)"
    fi
  done
}

for folder in "${dirs[@]}"; do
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
  ' "$folder/meta.json" >"$folder/README.md"
  while IFS=$'\t' read -r arch cpu; do
    if [ -d "$folder/$arch/charts" ]; then
      {
        echo ""
        echo "## ${arch}${cpu:+, ${cpu}}"
        charts "$folder" "" "$arch" encode decode-matrix decode-image summary time accuracy accuracy-boofcv
      } >>"$folder/README.md"
    fi
  done < <(jq -r '.archs[] | [.arch, .cpu // ""] | @tsv' "$folder/meta.json")
done

# The index shows the newest run on main, or the newest run when none is on main, then lists every run, newest first.
# The per-entry charts come first: they show which entries each library does.
latest=$(jq -rs 'sort_by(.date, .runId) | reverse | (map(select(.branch == "main")) + .)[0].dir' "${metas[@]}")
# The Playground's Benchmarks page reads it to show the same run.
cp "$results/$latest/meta.json" "$results/latest.json"

# Per architecture, the newest run on main that has accuracy charts, or the newest run when none on main has them. A run started
# without the accuracy pass so leaves the charts of the run before it.
rm -rf "${results:?}/latest"
while IFS= read -r dir; do
  for chart in "$results/$dir"/*/charts/accuracy.svg; do
    charts_dir=$(dirname "$chart")
    arch=$(basename "$(dirname "$charts_dir")")
    if [ ! -d "$results/latest/$arch" ]; then
      mkdir -p "$results/latest/$arch"
      cp "$charts_dir"/accuracy*.svg "$results/latest/$arch/"
    fi
  done
done < <(jq -rs 'sort_by(.date, .runId) | reverse | (map(select(.branch == "main")) + .) | .[].dir' "${metas[@]}")
{
  jq -rn --arg spec "$spec" '
    "# Cross-language benchmark results",
    "",
    "Every run of the `Cross-language benchmark` workflow, newest first. [The spec](\($spec)) describes what is measured and how to read it: only ratios within one run are results, since a hosted runner'"'"'s CPU model changes between jobs."'
  jq -r '"", "## \(.date): FeatherQR \(.featherqr // "?") on `\(.branch)`", "", "[The run](\(.dir)/README.md) has the reports these charts are drawn from."' "$results/$latest/meta.json"
  while IFS=$'\t' read -r arch cpu; do
    echo ""
    echo "### ${arch}${cpu:+, ${cpu}}"
    charts "$results/$latest" "${latest}/" "$arch" encode decode-matrix decode-image summary time accuracy
  done < <(jq -r '.archs[] | [.arch, .cpu // ""] | @tsv' "$results/$latest/meta.json")
  jq -rs --arg repo "$repo" '
    "",
    "## Runs",
    "",
    "| Date | FeatherQR | Commit | Branch | Machines | Actions run |",
    "|---|---|---|---|---|---|",
    (sort_by(.date, .runId) | reverse | .[]
      | "| [\(.date)](\(.dir)/README.md) | \(.featherqr // "") | [\(.commit[:7])](https://github.com/\($repo)/commit/\(.commit)) | `\(.branch)` | \([.archs[] | "\(.arch) \(.cpu // "")"] | join("<br>")) | [\(.runId)](\(.url)) |")
  ' "${metas[@]}"
} >"$results/README.md"

echo "wrote ${#dirs[@]} runs and ${results}/README.md" >&2
