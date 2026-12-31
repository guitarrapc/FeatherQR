# Cross-Language Benchmark

This record covers `tools/CrossLanguageBenchmark/`, which times this library against readers and writers outside .NET and in it, on the same machine and inputs, and counts the real images each reader reads, and the `Cross-language benchmark` workflow that runs it on hosted runners. `FeatherQR.Benchmark` compares this library with other .NET libraries under BenchmarkDotNet. The most widely used libraries are not .NET, so this harness gives every library, the benchmark project's .NET ones included, a small CLI that speaks one protocol, times the calls inside the process with the same loop in every language, and computes every statistic in one collector. What NativeAOT's instruction-set target costs this library is part of the [SIMD tier inventory](qrcode-symbologies.md#nativeaots-instruction-set-target), from measurements this harness made.

## What

### What it measures

| Measured | Not measured |
|---|---|
| Speed of encode (payload to module matrix) and decode (matrix to text, and 8-bit grey image to text), single thread, steady state | Read rates on generated renders, blurred, turned or drawn small. They stay with `tools/QRImageDecodeSweep` ([qrcode-test-fixtures.md](qrcode-test-fixtures.md)) |
| Images read: how many of zxing-cpp's sample images and BoofCV's photographs each image reader reads, and in a local build a held-out set of photographs, through the call the run times | Reading with options the timed call does not use, such as ZXing's `TRY_HARDER` |
| The cold first call: process start to first result, minus the same CLI started with nothing to do | Rendering to PNG or SVG, file decoding and colour conversion. Every library draws differently, and none of it is QR work |
| FeatherQR under the JIT, the JIT without AVX, NativeAOT for the default target and NativeAOT for `x86-64-v3`, and its Standard QR image decode at `ImageDecodeEffort.Fast` | Multi-threaded throughput |
| linux-x64 and linux-arm64, from one Docker image built for both | Windows and macOS as platforms. Docker Desktop runs the Linux image in a VM there, and an amd64 image on Apple silicon is emulated |

The corpus holds the payloads and symbols of the benchmark project's `Simple*` classes other than the two `SimpleCorpus*` ones. These are five Standard QR payloads (numeric, alphanumeric, a URL, Unicode text and a Wi-Fi string), three Micro QR and three rMQR. Each is encoded, decoded as a matrix and decoded as an image, 33 entries in all. FeatherQR writes the inputs, and the corpus command fails if FeatherQR cannot read its own inputs back.

The accuracy pass reads two sets of real images, which no library in the run drew, and a local build adds a third that is held out:

| Set | Images | Expected text | Source |
|---|---|---|---|
| zxing-cpp's sample sets | Every Standard QR, Micro QR and rMQR sample with a text file, read upright and at the three other right angles: 548, 64 and 12 reads | The sample's text file | `tests/FeatherQR.Tests/Fixtures/RealImages/zxing-cpp-samples`, committed |
| BoofCV's photographs | 536 Standard QR photographs in 16 categories, such as blurred, glare, curved and lots | None. The labels hold corners | `qrcodes_v3.zip` from boofcv.org, downloaded when the image is built and checked against its SHA-256. It is never committed, since the set states no licence |
| Photographs of codes on surfaces, held out | 92 photographs of one version 7 Standard QR symbol: on flat paper under perspective (42), rolled into a cylinder (36) and on bent surfaces (14) | The symbol's text, from the set's own files | `qr_codes_in_surfaces.zip` from Mendeley Data (Benito-Altamirano and Martínez-Carpena, Universitat de Barcelona, CC BY 4.0, doi:10.17632/m6mfwc52vk.1), downloaded by hand into `.references/holdout/`, checked against its SHA-256 and handed to a local build. The set's synthetic images are left out |

Every reader gets the same grey pixels. SkiaSharp decodes the file and draws it onto a white 8-bit grey canvas, as the image decode sweep does, and a turn moves the grey pixels. Each reader is told the symbology and makes the call `run` times, once, with no retry.

- A sample-set read counts when its text equals the sample's text file. Any other text is "another text". On these samples it was never a misread: it was Shift_JIS text without an ECI decoded in another character set, zxing-cpp's default text format (GS1 fields in brackets, control characters as `<SOH>`), or the other symbol of an image that holds two. A caller gets that text, so it is not counted.
- A text from BoofCV's set counts when the set holds it at least twice among every reader's reads: another library read it from the same photograph, or any library read it from another one. The ZXingCpp package wraps the zxing-cpp build, a library's builds share its code, and FeatherQR Fast is FeatherQR's decoder at another effort, so none of them confirms another's read of the same photograph. The rest are "unconfirmed". A correct read that nothing confirms is left out, so the count is a floor.
- A read from the held-out set counts when its text equals the symbol's text.

### Libraries

| Language | Library | Pinned |
|---|---|---|
| .NET | FeatherQR | This repository |
| C++ | zxing-cpp | v3.2.3, the commit the ZXingCpp package 0.5.7 ships |
| C | libzint | 2.16.0, the submodule zxing-cpp bundles as its writer |
| .NET | ZXingCpp package | 0.5.7 |
| .NET | ZXing.Net | 0.16.11 |
| .NET | QRCoder | 1.10.0 |
| .NET | QR Code generator for .NET (Net.Codecrete.QrCodeGenerator) | 3.2.1 |
| .NET | CodeGlyphX | 3.2.0 |
| C | quirc | v1.2 |
| C | zbar | 0.23.93, Ubuntu noble's package |
| C | libqrencode | 4.1.1, Ubuntu noble's package |
| Rust | rqrr | 0.11.0 |
| Rust | fast_qr | 0.15.0 |
| Rust | qrcode | 0.15.0 |
| Java | BoofCV | 1.6.0 |
| Java | ZXing | 3.6.0 |
| Go | gozxing | 0.1.1 |
| Go | go-qrcode (skip2) | Its last commit, da1b656 |
| Go | go-qr (piglig) | v2.7.0 |

The .NET packages are the versions `Directory.Packages.props` pins for the whole repository, so the benchmark project measures the same ones.

Native libraries are built twice on x64, at the toolchain's default target and at `x86-64-v3`. For C, C++, Rust and Go the default is baseline x86-64, as a user's release build gets it. The .NET JIT and the JVM pick instructions on the host, and a distribution's package is built once by the distribution, so each of those has one build. FeatherQR also runs on the JIT with `DOTNET_EnableAVX=0` on x64, and on the JIT at `ImageDecodeEffort.Fast`, the effort for camera frames. At `Fast` it offers only the Standard QR image decode, the one operation that effort changes, and names itself FeatherQR Fast, so the accuracy pass and the charts give it a row of its own. The ZXingCpp package runs as shipped and with its `libZXing.so` replaced by one built from the same commit and flags as the default zxing-cpp build. The other .NET libraries run on the JIT with FeatherQR's runtime settings. The JVM CLIs run on JRE 25, and the Go CLIs are built with Go 1.27.5.

Each library answers a question:

- zxing-cpp is the usual reference reader and the accuracy yardstick, and libzint is one of few Micro QR and rMQR writers. zxing-cpp writes through the libzint it bundles, so libzint measured alone separates the two.
- The ZXingCpp package is zxing-cpp behind a .NET wrapper, and its two builds separate the wrapper's cost from the native library's.
- rqrr ports quirc, so quirc separates rqrr's method from its port.
- zbar and libqrencode are the reader and writer Linux distributions ship, so they are linked against Ubuntu's packages rather than built here.
- fast_qr is a speed-focused writer, and qrcode is the most downloaded Rust QR crate.
- BoofCV is a strong reader, and ZXing is the original, widely deployed one. Both run on a JIT, as this library does.
- Go is garbage collected and compiled ahead of time. gozxing ports ZXing, so against ZXing it separates the language from the code, and go-qrcode is a widely used Go writer. go-qr is a Go reader built for photographs, whose documentation puts it beside zxing-cpp on real photographs.
- ZXing.Net, QRCoder, QR Code generator for .NET and CodeGlyphX are the .NET libraries the benchmark project compares, here on the same machine, loop and inputs as the rest. ZXing.Net ports ZXing, so against ZXing it separates the runtime from the code.

Each library is called as its own documentation or tests call it, at default options:

- Multi-format readers are restricted to the symbology under test, as this library's decoders are per symbology. The ZXingCpp package's reader is also held to one symbol, as the native single-symbol call is.
- zxing-cpp decodes a matrix through `QRCode::Decode`, the decoder behind its image reader, because its public API reads only images.
- BoofCV's detector, zbar's image scanner and quirc's `struct quirc` are made once and reused, as a caller reading frames reuses them. quirc takes no caller buffer, so each call copies the pixels into quirc's.
- ZXing and ZXing.Net write text that ISO-8859-1 cannot hold as UTF-8 with an ECI, as a caller sets it. libzint, QR Code generator for .NET and CodeGlyphX insert an ECI where the text needs one. gozxing, libqrencode, fast_qr, qrcode, go-qrcode, go-qr and QRCoder write the UTF-8 bytes with no ECI.
- ZXing's, ZXing.Net's and gozxing's matrix decoders unmask the matrix they are given in place, so each call decodes its own copy.
- QR Code generator for .NET's `EncodeText` only calls `EncodeTextAdvanced`, which raises the level where the version has room. Its CLI calls `EncodeTextAdvanced` with the level kept and the version as both bounds.
- go-qr's `Encode` also raises the level into spare room, so its CLI passes `WithoutECCBoost` and the version as both bounds of `WithVersionRange`, as its encoding guide pins both. Its public API decodes only images, so it has no matrix decode entry.
- CodeGlyphX's Micro QR encoder has an entry per mode, so its CLI picks numeric, alphanumeric or text, as a caller would for the payload. Its pixel decoders reject every pixel format narrower than 4 bytes, Gray8 included, so its CLI expands the grey image to RGBA before timing.
- QRCoder's data object is disposed in every call, as its README does.
- A writer's whole call is timed as a caller writes it, such as libzint's create, encode and delete, or go-qrcode's constructor and `Bitmap`, where it adds the error correction and picks the mask.
- libzint keeps the level it is given. libqrencode takes the version as a minimum and would grow it for text that does not fit, which verification would reject.

### Protocol

Every CLI is called as `<cli> <mode> <op> <symbology> <input> [--ecc E] [--version V]` and prints one JSON object. [Protocol.cs](../../../tools/CrossLanguageBenchmark/dotnet/cli/Protocol.cs) is the reference implementation, and its comments carry the details. `rust/src/lib.rs`, `cpp/protocol.hpp`, `jvm/src/main/java/xlang/Protocol.java` and `go/protocol/protocol.go` port it.

- The unit of work is the same for every library. Decode starts from bytes in memory, either a module matrix or an 8-bit grey image drawn at 8 pixels per module inside the symbology's quiet zone. Both are read from a binary PGM before timing, since every language reads PGM in a few lines and no image library enters the loop. Encode starts from the payload's UTF-8 bytes and ends at a module matrix, pinned to the case's version and level. Each library chooses its own segments and mask.
- `run` makes one call and prints its result for verification. A call that fails is reported and not timed. Otherwise `run` warms up for 3 s and at least 3 calls, sizes a batch to 20 ms from the warmup's second half, and times 30 batches with a monotonic clock. A CLI may raise the warmup and the batch length to floors of its own, as the JVM CLIs do (10 s and 100 ms).
- `fixed` makes N calls and prints only the checksum, for the outside check. `cold` makes one call and prints its result, and `noop` loads the input and makes no call.
- `read` takes a file of input paths, one a line, makes one call on each and prints one line per input as it goes, with the input's index and the result `run` would verify. A call that throws prints `error`. One process reads hundreds of photographs this way, and a crash costs only the image it was on.
- Every call's result is folded into the printed checksum through its content (the text's length and last character, or the matrix size and its centre module), so no compiler can drop the work. A fold is 0 only when the call fails, so `run` and `fixed` count those calls as `failedCalls`.
- The timed call must not let the compiler treat the input as constant. The JVM CLIs read it through a volatile field, since C2 can inline the call into the loop. The C++ CLIs pass it through an empty `asm` barrier, Rust through `black_box`, and Go calls through a func value, which its compiler does not inline into the loop.
- A result's status is `ok`, `failed` (no decode, or the encoder refused) or `unsupported` (the library has no such operation). A decode prints its text as UTF-8 in hex, so no CLI needs a JSON string escaper. An encode prints its matrix as rows of 0 and 1 with whatever quiet zone the library returns.
- Every result names the library, its version, the runtime and the build. FeatherQR's CLI also prints the instruction sets its code sees, so every run repeats the NativeAOT probe on the machine it ran on.

### Collector

The collector computes every statistic, so every row uses the same formula:

- `corpus` writes the inputs and `manifest.tsv`.
- `run` launches one process per entry, CLI and round, and rotates which CLI goes first in each round. It rejects a process whose verification fails or any of whose timed calls failed. A decode must print the payload. An encoded matrix, cut to its dark modules' bounding box, must decode through FeatherQR's matrix decoder to the payload in the pinned version and level. A process's per-call times are its batches' times over their calls, and an entry's median is the median of its process medians. `run.md` tables every CLI against the first one listed.
- `outside` is the check that trusts no timing code in a CLI. It checks that three `fixed` calls succeed, then times whole processes of N and 2N calls with hyperfine, with no shell and the order alternating between rounds. T(2N) minus T(N) is N calls with everything fixed cancelled (process start, runtime start, corpus load, JIT), provided N contains the warmup. N is sized to one second of calls, or to the CLI's whole warmup where the CLI raised it. A measurement is disturbed, and taken again up to three attempts in all, when its per-call time is not positive, when its range (the quartiles of T(2N) against those of T(N)) exceeds 20 % of the call, or when its fixed cost is below zero by more than 3 % of T(N).
- `compare` holds a run's medians against the outside check and against BenchmarkDotNet over the same calls. The reference project in `dotnet/reference` compiles the CLIs' own sources over the same corpus files, so a disagreement can come only from the loop or the statistics. The `Simple*` rows of `FeatherQR.Benchmark` are not used, because their image rows convert an RGBA bitmap to grey inside the timed call and they need SkiaSharp's native library, which the image does not carry. A CLI passes when every entry is within 7 % of its outside check and the signed median of those disagreements is within 2 %. The first bound catches a broken loop on one entry and the second a bias over all entries, such as a cost per call. An entry whose `fixed` mode failed fails the verdict. An entry still disturbed after its attempts stays out of it, which makes the verdict inconclusive.
- `agree` holds two runs against each other on ratios, each CLI's median over FeatherQR's entry by entry, under the same tolerance, and says when the runs differ in commit or CPU model.
- `cold` verifies each entry's `cold` output, then times the `cold` and `noop` processes with hyperfine, interleaved and with their order alternating, after untimed runs that leave the binary and the input in the page cache.
- `photos` unpacks BoofCV's photographs from the downloaded zip when the image is built.
- `surfaces` unpacks the held-out photographs that an annotation of the set names, by the annotation's deformation, each beside its symbol's text, when a local build hands in the zip.
- `accuracy` writes every image's grey pixels as PGM, then has each library that decodes images read every set through its first CLI in `clis.tsv`, its default build, or through every CLI `--cli` names. A reader gets 60 s per image. A crash, a timeout or a call that throws costs that image, and the collector starts the reader again from the next one, since a process that ran out of memory went on failing the images after it. After five starts in a row with no result, or 60 minutes on one set, the rest of the set is "skipped". `accuracy.md` tables each set's outcomes per library and per category, and names the images another library read and FeatherQR did not, except in the held-out set. `accuracy.json` keeps every image's outcome, never a decoded text.

### Environment

- One image holds every CLI, the collector, the corpus and the accuracy pass's image sets. It is built from toolchains and base images pinned by digest and from libraries pinned by version, commit, lock file or package version. It builds for linux-x64 and linux-arm64, and on arm64 the `x86-64-v3` builds are absent and skipped.
- The container gets two CPUs (`--cpuset-cpus`), so the runtimes' background compiler and GC threads do not take the measured thread's CPU, and 4 GB of memory.
- .NET runs workstation non-concurrent GC with a 1 GiB heap limit and a 32 MiB generation 0 budget, and the JVM runs G1 with a fixed 1 GiB heap. Both are set because both runtimes size their collector from the container's limits (the JVM picks SerialGC on one CPU) or from the CPU's cache. Go keeps its defaults (`GOGC=100`, `GOMAXPROCS` from the container's CPUs), since it does not size its collector from the container's memory.
- Every result records the image ID, the commit, `lscpu`, the kernel and the .NET settings.
- The `Cross-language benchmark` workflow runs on `workflow_dispatch` only, on ubuntu-24.04 and ubuntu-24.04-arm. It builds the image in every run and uploads the results as an artifact, with `run.md` and `accuracy.md` in the job summary. Its inputs choose the CLIs, the entries, the rounds, the cold first call, the accuracy pass and the outside check. The CLIs input narrows the accuracy pass too, and the entries input does not. A last job adds the run to the `benchmark-results` branch with `publish-results.sh`, which draws the charts with `charts.cs`.

### Results

Every run is on the [`benchmark-results` branch](https://github.com/guitarrapc/FeatherQR/tree/benchmark-results), newest first in its README, which shows the newest run on main as charts. Each architecture's per-entry charts come first, since a blank or rejected cell shows which entries a library does, and the summary, time and accuracy charts follow. `latest.json` at the branch's root is that run's `meta.json`, and the Playground's Benchmarks page reads it to show the same run's summary, time and accuracy charts. `latest/<arch>/` holds the accuracy charts of the newest run on main that has them, at a path that does not change, for this repository's README. A run's folder holds each architecture's reports as Markdown, their JSON gzipped and their charts, with the commit, the CPU model and the image it ran. Results are read as ratios within one run under the limits in Lessons learned.

`charts.cs` draws each architecture's charts as SVG:

- The summary has a panel per operation and symbology, and in it a bar per library: the geometric mean of the library's median per call over FeatherQR's, on the entries both pass, with their count. A mean over every symbology would hold a different mix of symbologies for each library, since most libraries write or read Standard QR only. A library can still pass fewer entries than another, so a bar compares its library with FeatherQR, not with the bar beside it.
- The time chart gives each library's median per call on `qr-url`, a URL in a Standard QR code, which every library reads and writes. It names the entry's version, size, level and payload, and the image's size. A time needs one entry, since a mean over different payloads is not a time any call takes, and it holds for the run's CPU only.
- A chart per operation gives that ratio for every entry, and FeatherQR's own median per call. Each column names its symbology, payload, version and level.
- The accuracy chart has a panel per image set and symbology, and in it a bar per library: the share of the set's images it read, on a linear axis from 0 to 100 %, with the count and any reads that were not counted. Its caption says which libraries test or were developed against which set.
- The BoofCV chart gives each library's reads in each of the set's categories.
- A library is drawn by its first CLI in `clis.tsv`, its default build. FeatherQR Fast names itself a library, so it is drawn beside FeatherQR. The other builds and the wrapper variants stay in the reports.
- `charts.cs` holds the corpus cases' versions, levels, sizes and payloads, since a run's results keep only the entry's ID. A case's ID names its content, so a changed case takes a new ID and the table holds for every run kept.

`publish-results.sh` draws every run again each time, so a change to the charts reaches every run.

## Why

### Why a CLI per library with the clock inside

Each language's benchmark framework computes a different statistic, so their numbers do not compare, and timing a whole process lets process start, runtime start and JIT outweigh a decode of tens of microseconds. So each library keeps a CLI, the clock moves inside it, and the loop and the statistics are shared.

### Why an outside check

A CLI's own loop can be wrong, through a batch too short for the clock, a warmup that ends before tiering does, or work the compiler removed. The difference of two whole-process times needs no timing code in the CLI and cancels everything fixed, so it checks the loop without trusting it.

### Why one Docker image

Toolchains, library versions and build flags are then the same wherever it runs. C++ is avoided for test oracles because its builds depend on the machine, which does not apply inside an image that builds once from a pinned base and pinned commits.

### Why only ratios within one run

Hosted runners change CPU model between jobs, and a machine drifts by several percent between runs. Libraries run interleaved in one container on one CPU set, so a ratio between two of them in one run sees the same machine, and absolute times and ratios from different runs are compared only on the same CPU model and the same commit.

### Why the version and level are pinned

A writer that picked another version would be timing another symbol. So every writer is held to the version and level FeatherQR chose, and each library still chooses its own segments and mask.

### Why each CLI may raise its warmup

A JVM library's warmup is a property of the library, not of the JVM, and some libraries settle seconds later than others. A fixed warmup for every CLI is either too short for the slowest or too long for the rest, and a 10 s warmup for every CLI would multiply a run's length.

## Decisions

| Decision | Choice | Revisit when |
|---|---|---|
| Naming other libraries in code | Allowed in `tools/CrossLanguageBenchmark/` only, because every CLI in the folder wraps one. Code and XML docs elsewhere never name other libraries | - |
| Inputs per entry | One input per entry, as the BenchmarkDotNet projects use. Rotating many inputs in random order would make a branch on the data cost what it does on real input, but it would change every number. A gap on a single entry is worth one run with the inputs rotated before it is read as code generation | - |
| The tolerance | Every entry within 7 % of its outside check and the signed median within 2 %, set from the first measurement's spread. The second test is the signed median, not the median of the disagreements' sizes, because the sizes measure noise rather than bias | - |
| A disturbed outside measurement | Taken again, up to three attempts, on a range above 20 % or a fixed cost below −3 % of T(N). A fixed cost cannot be negative, so a negative one beyond the noise means the longer runs caught more of the load | - |
| JVM settings | G1 with a fixed 1 GiB heap, a 10 s warmup floor and a 100 ms batch floor, for the JVM CLIs only. G1 is what a server JVM runs by default. ParallelGC swung less, but every collector showed the same warmup drop | - |
| zbar and libqrencode | Ubuntu's packages, one build, so they are measured as distributions ship them. A source build would give an `x86-64-v3` column of a build nobody runs | - |
| Go | Static binaries without cgo, with Go's GC defaults, because Go does not size its collector from the container | - |
| The image in CI | Built in every run, neither cached nor published. The build takes minutes against hours of measuring, and every result records the image ID it ran | - |
| CI workflow | Manual dispatch only, the outside check off by default, the accuracy pass on by default, a failed verification a warning, and only a failure to measure fails the job. A full run takes hours, a run answers a question rather than gating a change, and the ZXingCpp package's Unicode encode always fails verification. The accuracy pass adds about half an hour on two CPUs, most of it one library running out of memory on large photographs | - |
| Comparisons with other libraries | Kept on the `benchmark-results` branch. The README links to it and shows none of its ratios, since the README states what the library does and a ratio holds for one CPU model. It shows the accuracy chart from `latest/`, since how many real images a decoder reads is what it does, and a count does not depend on the CPU's speed. The Playground's Benchmarks page shows the newest run on main from the branch, with its date, commit and CPU model. What NativeAOT's target costs this library is in the README, since the application chooses the target | - |
| Accuracy image sets | zxing-cpp's sample sets and BoofCV's photographs, photographs rather than renders, so no library's own drawing is read. ZXing's 179 photographs are left out, because 115 of them are zxing-cpp samples under the same names. Generated renders stay with the image decode sweep, which already reads them by the thousand | A new set of real photographs is published |
| Developed against the sets | Said in the chart. This library's tests read the sample sets and its development measured both. zxing-cpp tests against its sample sets, BoofCV against its photographs, and go-qr tuned its decoder's thresholds on BoofCV's photographs. The sets are what the readers had to read, not a draw from the images users take | - |
| Reads by the timed call | A library is counted on the call the run times, with the same options. A harder mode, such as ZXing's `TRY_HARDER`, reads more for more time, and a count without its time would compare a slower call | A library's documentation makes a harder mode its default call |
| BoofCV's labels | Corners, not texts, so a read counts by agreement: two reads in the set with the same text. A read nothing confirms is left out: a library that alone reads a photograph is counted only when another photograph holds the same text. The rule needs no text this harness would have to invent and publish | BoofCV's set gains texts |
| BoofCV's set in the image | Downloaded when the image is built, checked against a pinned SHA-256 and never committed, since the set states no licence. Results keep outcomes and file names, never a decoded text | The set states a licence |
| The held-out set | Read only in a local build, which hands in the zip as a build context in place of an empty stage. Its host answers a script with a browser check, so the image build cannot download it, and it is not copied anywhere else. The other sets were developed against, by this library and by others. This one was not, so its count is the check on that. The report gives its counts and names none of its photographs, and a photograph looked into for a fix belongs to the development sets from then on. Its 92 photographs hold one symbol, printed and photographed once, so it tests the surface a code lies on, not light, print or blur | A wider held-out set is found, or the host lets a script download |
| The Benchmarks page | Reads `latest.json` and the charts from the branch when it opens, rather than a copy built into the Playground. The Playground deploys only from a release tag and a run is dispatched apart from releases, so a copy would show an old run until the next release, and it would put other libraries' names in the Playground's source. raw.githubusercontent.com serves the branch to any origin. An SVG image follows its page's color scheme, so the page sets `color-scheme` from its chosen theme | The branch moves, or raw.githubusercontent.com stops allowing other origins |
| Where runs are kept | A branch of their own, written by the workflow. Artifacts and job summaries expire after 90 days. main takes changes only through pull requests with required checks, which a pull request opened by a workflow does not start. A run's data, about 1.4 MB gzipped, does not belong in the code's history either | - |
| Chart axis | Linear from 0, so a bar's length is its ratio or its time, and FeatherQR's bar is 1× or its own time. A log axis would fit the range from 1× to 200× better, but its bars would start at an arbitrary value and their lengths would not be the ratios | - |
| Chart format | SVG with no package, in the viewer's light or dark scheme. GitHub shows it in the branch's Markdown, and a chart stays text that the next commit can diff | - |

## Lessons learned

### Measuring

- One process is not a measurement. One entry's process medians can lie far apart, while the median over several processes reproduces.
- The warmup has to outlast tiering. A warmup that ends while the code still tiers sizes batches from slow calls, and the timed batches then fall far short of their target.
- The outside check flags load on its 2N runs, which shows as a negative fixed cost. Load on its N runs reads low with a fixed cost above the CLI's true one, which the check does not know, so that side is not flagged.
- The minimum of the process times is not used, because a JIT process's speed varies from process to process and minima pair a fast N process with a fast 2N one.
- The outside check's offset from the self-timed median is drift between the two measurements. So the check is held against the run nearest in time, or against the geometric mean of the runs on either side of it.
- Verifying one call does not verify the timed ones. A library can change its input, as ZXing's matrix decoder unmasks the matrix in place, and the later calls then time a failure path with plausible numbers.
- A benchmark that repeats one input lets the branch predictor learn a branch on the data. It can understate that branch's cost several times over and show a gap between two builds that real input does not have, as Micro QR's codeword extraction did ([microqr-decoder.md](microqr-decoder.md)).
- A native binary's time depends on where its code lands, and rebuilding moves it even when the library's code does not change. So runs are held against each other only on the same commit, and a difference under about 10 % between two native libraries, or two builds of one, on a few entries is not a result.
- A ratio is a property of the CPU as well as of the libraries. Two CPU generations can put the same entry's ratio far apart, in either direction.
- A library's own speed can switch between levels for a few hundred milliseconds at a time, as the qrcode crate's Standard QR encode does. Neither the self-timed median nor the outside check then resolves it to the tolerance, and its rows carry the width of the switch.

### Runtimes

- The JVM keeps getting faster for seconds after a .NET or native CLI is steady. ZXing's image decode can still drop by about 10 % past its 10 s warmup floor, so it may read up to about 10 % slow. A 20 s floor would clear the drop but add hours to the outside check, so it is not set.
- `-p:PublishAot=true` on the command line reaches the library's netstandard2.0 build as a global property and fails it (NETSDK1207), so the CLI switches NativeAOT on through a property of its own.

### Libraries and wrappers

- Verification finds defects a benchmark would hide, and it keeps the affected entries out of the timing. The ZXingCpp package passes a string's UTF-16 length as its UTF-8 byte count, so its writer cuts the Unicode payload short, and its byte overload writes UTF-8 as binary data (ECI 899). The qrcode crate's segment optimiser takes byte pairs in Shift JIS's double-byte ranges for Kanji, so it writes UTF-8 Chinese and Japanese as Kanji. Its M3-L symbol for `HELLO WORLD 14` decodes in neither zxing-cpp nor FeatherQR.
- CodeGlyphX's pixel call runs out of memory on BoofCV's 12-megapixel photographs, with a 3 GiB heap as with the run's 1 GiB, after 12 to 25 s. Its errors in the accuracy pass are its own, not the heap limit's. Before the collector restarted a reader after a call that threw, the same process went on to fail photographs it reads when started fresh.
- A library's default text is not always the encoded text. ZXing.Net on .NET has no Shift_JIS unless the caller registers a code-page provider, quirc returns the bytes with no character set, and zxing-cpp's default text mode writes GS1 fields in brackets and control characters as `<SOH>`.

### Machines

- A machine's noise has to be measured on that machine before its per-entry ratios are read. An Apple M2 under Docker Desktop measured several times noisier than a desktop under Docker Desktop's WSL2 VM, and there only ratios over many entries and large gaps were results. Hosted runners measured as quietly as that desktop or more.
- Running anything on the measured CPUs during a run contaminates it, and the run has to be repeated.
- Stopping the shell that ran `docker run` leaves its container running on the measured CPUs, so the measuring scripts name their container.
- Through Docker Desktop's Windows bind mount (virtiofs), a file written a moment before was intermittently read back as zero bytes, a copied file arrived with bytes changed, and a source file just saved on the host was read with NUL bytes. So results leave a named volume through a container's standard output (`tar cf -`), and sources enter through standard input. Linux runners mount natively.
- One run of every CLI takes hours, and the outside check takes under a minute per entry and CLI, or minutes for a JVM CLI's entry. So in CI the outside check runs narrowed to the CLIs in question.
- The image is built in every run with no layer cache, so every run fetches every Maven artifact. Maven Central answered a hosted runner with HTTP 429 once, which failed that architecture's build, so the jvm stage tries the build three times, waiting longer each time.
