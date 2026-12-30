# SIMD tiers by build

This page lists the SIMD code path (tier) each kernel runs on each kind of build. The tables marked `GENERATED` come from [SimdTiers.cs](../../../src/FeatherQR/Internals/SimdTiers.cs) and are never edited by hand. To change one, change `SimdTiers.cs` and run `SimdTiersDocTest`, which rewrites the tables outside CI and fails in CI when they are out of date. Why the table has this shape, and how CI keeps it accurate, is in the [SIMD tier inventory](qrcode-symbologies.md#simd-tier-inventory).

## Builds

### What .NET gives each build

| Build | SIMD available |
|---|---|
| JIT, x64 | Every instruction set the CPU has. GFNI needs .NET 10 |
| JIT, x64, with `DOTNET_EnableAVX=0` | The same as a default NativeAOT publish |
| NativeAOT, x64, default | Up to SSE4.2, and GFNI, each checked at run time. No AVX, `Avx2`, `Bmi2` and `Vector256` always report false, even on CPUs that have them |
| NativeAOT, x64, `IlcInstructionSet=x86-64-v3` | AVX2 and BMI2 required, GFNI checked at run time. On a CPU without AVX2 the app stops at startup with "The required instruction sets are not supported by the current CPU." |
| NativeAOT, x64, `IlcInstructionSet=x86-64-v2,avx` | AVX required. AVX2, BMI2 and GFNI checked at run time, but `Vector256` always reports false. On a CPU without AVX the app stops at startup |
| JIT or NativeAOT, ARM64 | AdvSimd always available, the dot-product instructions (`Dp`) checked at run time. Cortex-A53 and A72-class cores lack them |
| WebAssembly, interpreted or AOT | 128-bit `PackedSimd` with `WasmEnableSIMD`, on by default. Both modes see the same flags |
| .NET Framework | No hardware intrinsics: `System.Runtime.Intrinsics` starts with .NET Core 3.0 |

Portable `Vector128` code in a default NativeAOT publish is limited to SSE2, because it gets no run-time check. An operation SSE2 lacks, such as a variable shuffle, becomes a slower sequence of SSE2 instructions, even on a CPU with SSSE3.

### How FeatherQR uses them

FeatherQR ships net10.0 and netstandard2.0/2.1 builds. It groups the .NET builds above into four build classes, and `SimdTiers.cs` states the tier each kernel takes in each class.

| Build class | Builds |
|---|---|
| x64 with AVX2 | JIT on an x64 CPU with AVX2, or NativeAOT with `x86-64-v3` |
| x64 without AVX | Default NativeAOT, or JIT with `DOTNET_EnableAVX=0` |
| ARM64 | JIT or NativeAOT |
| WebAssembly | Interpreted or AOT |

- The netstandard2.0/2.1 builds have no SIMD tiers, so every kernel runs scalar on them. .NET Framework, and .NET 9 and earlier, load them.
- Two builds are in none of the classes, and no CI run checks them. They are a JIT on an x64 CPU without AVX2, and NativeAOT with `x86-64-v2,avx`, which runs the `Avx2` tiers but not the `Vector256` ones.

The next table gives the tiers each build class always has and those that depend on the CPU. A tier not listed for a class is never available there. Tiers joined by `+` come together, so a CPU has both or neither.

<!-- BEGIN GENERATED build-classes: SimdTiersDocTest renders it from SimdTiers.cs -->
| Build class | Always available | Depends on the CPU |
|---|---|---|
| x64 without AVX | `Vector128`, `Sse2`, `Ssse3`, `Sse41` | `Gfni` |
| x64 with AVX2 | `Vector128`, `Vector256`, `Sse2`, `Ssse3`, `Sse41`, `Avx2` | `Gfni` + `GfniV256`, `Avx2Pext` |
| ARM64 | `Vector128`, `AdvSimd` | `AdvSimdDp` |
| WebAssembly | `Vector128`, `PackedSimd` | None |
<!-- END GENERATED build-classes -->

## Tiers

A tier is named after the minimum it requires, and some kernels require more. `EccBinaryEncoder`, for example, uses `GfniV256` only when AVX2 is also available. Each kernel's row in `SimdTiers.cs` states what it requires.

| Tier | Requires |
|---|---|
| `Scalar` | Nothing, a plain loop |
| `Vector128` | Portable 128-bit vectors. SSE2 on x64, AdvSimd on ARM64, PackedSimd on WebAssembly |
| `Vector256` | Portable 256-bit vectors. AVX2 on x64 |
| `Sse2` | x64 SSE2 |
| `Ssse3` | x64 SSSE3 |
| `Sse41` | x64 SSE4.1 |
| `Avx2` | x64 AVX2 |
| `Avx2Pext` | x64 AVX2, plus BMI2 PEXT/PDEP running in hardware (not on AMD before Zen 3) |
| `Gfni` | x64 GFNI on 128-bit vectors, .NET 10 and later |
| `GfniV256` | x64 GFNI on 256-bit vectors, .NET 10 and later |
| `AdvSimd` | ARM64 AdvSimd (NEON) |
| `AdvSimdDp` | ARM64 AdvSimd plus the ARMv8.2 dot-product `Dp` instructions |
| `PackedSimd` | WebAssembly SIMD instructions, used where the portable `Vector128` code compiles poorly |

There is no AVX-512 (`Vector512`) tier, because 512-bit versions of the rMQR codeword extraction and the Standard QR mask scoring did not beat the 256-bit tier beyond noise, and a default NativeAOT publish cannot use AVX-512. The JIT on an AVX-512 CPU still uses some AVX-512 instructions inside the 256-bit tiers, such as vector compares through mask registers.

## Kernels

The table gives each kernel's tiers in the order its dispatch tries them, and the tier the dispatch prefers on each build class. Where the CPU decides, the cell lists the options in order. "`Gfni` or `Ssse3`" means `Gfni` if the CPU has it, otherwise `Ssse3`. A cell is the tier the dispatch prefers, not the only one it takes. A lower tier can still finish the tail of an input, or take inputs too small for the preferred tier or inputs it does not pay on. What each kernel does, and why a cell stays scalar or keeps a lower tier, is noted next to its row in `SimdTiers.cs`.

<!-- BEGIN GENERATED kernels: SimdTiersDocTest renders it from SimdTiers.cs -->
| Kernel | Tiers, in dispatch order | x64 without AVX | x64 with AVX2 | ARM64 | WebAssembly |
|---|---|---|---|---|---|
| `TextAnalyzer` | `Avx2`, `Sse2`, `AdvSimd`, `PackedSimd` | `Sse2` | `Avx2` | `AdvSimd` | `PackedSimd` |
| `ModuleBitPacker` | `Avx2`, `Ssse3`, `AdvSimd`, `PackedSimd` | `Ssse3` | `Avx2` | `AdvSimd` | `PackedSimd` |
| `ModeSegmenterLanes` | `Vector256`, `AdvSimd`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Vector256` | `AdvSimd` | `PackedSimd` |
| `ModeSegmenterSixths` | `Avx2`, `Vector128` | `Vector128` | `Avx2` | `Vector128` | `Vector128` |
| `ModeSegmenterCosts` | `Sse41`, `AdvSimd` | `Sse41` | `Sse41` | `AdvSimd` | `Scalar` |
| `EccBinaryEncoder` | `GfniV256`, `Gfni`, `Ssse3`, `AdvSimd`, `PackedSimd` | `Gfni` or `Ssse3` | `GfniV256` or `Ssse3` | `AdvSimd` | `PackedSimd` |
| `EccBinaryDecoder` | `GfniV256`, `AdvSimd`, `Vector128` | `Vector128` | `GfniV256` or `Vector128` | `AdvSimd` | `Vector128` |
| `LuminanceConverter` | `Avx2`, `AdvSimdDp`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Avx2` | `AdvSimdDp` or `Vector128` | `PackedSimd` |
| `LuminanceConverterRgb24` | `Avx2`, `AdvSimdDp`, `Ssse3`, `AdvSimd`, `PackedSimd` | `Ssse3` | `Avx2` | `AdvSimdDp` or `AdvSimd` | `PackedSimd` |
| `LuminanceInverter` | `Vector256`, `Vector128` | `Vector128` | `Vector256` | `Vector128` | `Vector128` |
| `LuminanceHalver` | `Vector256`, `PackedSimd`, `Vector128` | `Vector128` | `Vector256` | `Vector128` | `PackedSimd` |
| `Binarizer` | `Vector256`, `AdvSimd`, `Vector128` | `Vector128` | `Vector256` | `AdvSimd` | `Vector128` |
| `LocalBinarizer` | `Vector256`, `Vector128` | `Vector128` | `Vector256` | `Vector128` | `Vector128` |
| `FinderRowMask` | `Vector256`, `AdvSimd`, `Vector128` | `Vector128` | `Vector256` | `AdvSimd` | `Vector128` |
| `FinderRowEdges` | `Vector256`, `AdvSimd`, `Vector128` | `Vector128` | `Vector256` | `AdvSimd` | `Vector128` |
| `FinderAxisSweep` | `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Sse2` | `Vector128` | `PackedSimd` |
| `PerspectiveGridSampler` | `Vector256`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Vector256` | `Vector128` | `PackedSimd` |
| `CoverageSampler` | `Avx2`, `Vector256`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Avx2` | `Vector128` | `PackedSimd` |
| `ConcentricCentroid` | `Vector128` | `Vector128` | `Vector128` | `Vector128` | `Vector128` |
| `PngStartMarks` | `Vector256`, `Vector128` | `Vector128` | `Vector256` | `Vector128` | `Vector128` |
| `ModulePlacerExpandBits` | `AdvSimd`, `Avx2`, `Ssse3` | `Ssse3` | `Avx2` | `AdvSimd` | `Scalar` |
| `ModulePlacerMaskCode` | `Avx2`, `AdvSimd`, `Ssse3`, `PackedSimd`, `Vector128` | `Ssse3` | `Avx2` | `AdvSimd` | `PackedSimd` |
| `QRAlphanumericWriter` | `Sse41`, `AdvSimd`, `PackedSimd` | `Sse41` | `Sse41` | `AdvSimd` | `PackedSimd` |
| `QRNumericWriter` | `Ssse3`, `AdvSimd` | `Ssse3` | `Ssse3` | `AdvSimd` | `Scalar` |
| `AlignmentRowMask` | `Vector256`, `AdvSimd`, `Vector128` | `Vector128` | `Vector256` | `AdvSimd` | `Vector128` |
| `QRSampleGridPiecewise` | `Avx2`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Avx2` | `Vector128` | `PackedSimd` |
| `QRModuleLevels` | `Avx2`, `Vector256`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Avx2` | `Vector128` | `PackedSimd` |
| `StructuredAppendLanes` | `Vector256`, `AdvSimd`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Vector256` | `AdvSimd` | `PackedSimd` |
| `StructuredAppendParity` | `AdvSimd` | `Scalar` | `Scalar` | `AdvSimd` | `Scalar` |
| `StructuredAppendScanner` | `AdvSimd` | `Scalar` | `Scalar` | `AdvSimd` | `Scalar` |
| `MicroQRByteSegment` | `AdvSimd`, `Sse2` | `Sse2` | `Sse2` | `AdvSimd` | `Scalar` |
| `MicroQRModulePlacer` | `Avx2Pext`, `Ssse3`, `AdvSimd` | `Ssse3` | `Avx2Pext` or `Ssse3` | `AdvSimd` | `Scalar` |
| `MicroQRSampleGrid` | `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Sse2` | `Vector128` | `PackedSimd` |
| `RmQRValueSegments` | `Sse41` | `Sse41` | `Sse41` | `Scalar` | `Scalar` |
| `RmQRLatin1Segment` | `Sse2`, `Vector128` | `Sse2` | `Sse2` | `Vector128` | `Vector128` |
| `RmQRModulePlacer` | `Avx2`, `Ssse3`, `AdvSimd`, `PackedSimd` | `Ssse3` | `Avx2` | `AdvSimd` | `PackedSimd` |
| `RmQRExtractCodewords` | `Avx2Pext`, `AdvSimd`, `PackedSimd`, `Vector128` | `Vector128` | `Avx2Pext` or `Vector128` | `AdvSimd` | `PackedSimd` |
| `RmQRSubFinderLattice` | `Avx2`, `Vector256`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Avx2` | `Vector128` | `PackedSimd` |
| `RmQRSampleGrid` | `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Sse2` | `Vector128` | `PackedSimd` |
| `RmQRPerspectiveScreen` | `Avx2`, `Vector256`, `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Avx2` | `Vector128` | `PackedSimd` |
| `RmQREdgeTiming` | `Sse2`, `PackedSimd`, `Vector128` | `Sse2` | `Sse2` | `Vector128` | `PackedSimd` |
<!-- END GENERATED kernels -->
