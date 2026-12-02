using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using FeatherQR.Internals;
using FeatherQR.Internals.RmQR;

namespace FeatherQR;

/// <summary>
/// Encodes text or bytes into a rectangular rMQR code (ISO/IEC 23941), versions R7x43 to R17x139.
/// </summary>
/// <remarks>
/// Pick a version outright, or let <see cref="RmQRFitStrategy"/> choose among those that hold the content, optionally within one height.
/// The default <see cref="RmQRFitStrategy.MinimizeArea"/> takes the fewest modules, which can mean a taller and narrower code: 12 digits at level M give R11x27 (297 modules) rather than R7x43 (301).
/// Use <see cref="RmQRFitStrategy.MinimizeHeight"/> or a fixed <see cref="RmQRHeight"/> when you want the flattest code instead.
/// Writes Numeric, Alphanumeric and Byte mode, the last with ECI assignment 3 for ISO-8859-1 or 26 for UTF-8, and Kanji mode.
/// Bytes are written as they are, under the ECI assignment the caller names or under none.
/// Kanji mode carries text whose every character is in JIS X 0208 (Japanese, and the Greek, Cyrillic and symbols that table holds) at 13 bits a character with no ECI header. It is written only when the caller sets <see cref="RmQRCodeGeneratorOptions.AllowKanji"/> and the charset is left at <see cref="EciMode.Default"/>.
/// Under <see cref="RmQRSegmentation.Optimal"/> such text with ASCII in it can be written as Kanji runs beside Numeric, Alphanumeric and Byte runs of the ASCII, where that is the smaller symbol.
/// The quiet zone defaults to the 2 modules ISO/IEC 23941 asks for.
/// </remarks>
public static partial class RmQRCodeGenerator
{
    // -----------------------------------------------------
    // rMQR Data Structure
    // -----------------------------------------------------
    //
    // 1. Header
    // ┌─────────────────┬───────────────┬────────────────┐
    // │ ECI (0, 11-27b) │ Mode (3b)     │ Count (per ver)│
    // └─────────────────┴───────────────┴────────────────┘
    //   The ECI header is one bit shorter than Standard QR's: the rMQR mode
    //   indicator is 3 bits wide, so it is 3 + 8, 16 or 24 designator bits.
    // 2. Data
    // ┌──────────────────────────────────────────────────┐
    // │ Encoded data (variable length)                   │
    // └──────────────────────────────────────────────────┘
    // 3. Padding
    // ┌──────┬────────┬──────────────────────────────────┐
    // │ Term │ Align  │ Pad bytes (0xEC, 0x11...)        │
    // │ (3b) │ (0-7b) │ (until dataCapacityBits reached) │
    // └──────┴────────┴──────────────────────────────────┘
    // 4. Final message (what actually reaches the matrix)
    // ┌────────────────────────────────┬─────────────────┐
    // │ Interleaved data + ECC blocks  │ Remainder bits  │
    // └────────────────────────────────┴─────────────────┘

    private const int MaxDataCodewords = 152;   // R17x139-M
    private const int MaxFinalMessageBytes = 233; // R17x139: 232 codewords + remainder byte

    /// <summary>
    /// Encodes text into an rMQR code.
    /// </summary>
    /// <param name="text">The text to encode. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage the rMQR code should survive, M or H.</param>
    /// <param name="options">Version, fit, ECI, quiet zone and segmentation settings. Omit for the defaults.</param>
    /// <returns>The module matrix.</returns>
    /// <exception cref="ArgumentException">Thrown when the content does not fit, when the options contradict each other, or when <see cref="EciMode.Iso8859_1"/> is declared over content that is not Latin-1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for an undefined option value.</exception>
    public static RmQRCodeData Create(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in RmQRCodeGeneratorOptions options = default)
    {
        // rMQR generation process:
        // ------------------------------------------------
        // 1. Validate input parameters (quiet zone size, version/height agreement)
        // 2. Prepare configuration:
        //    - Analyze text to determine the encoding mode and the ECI to declare
        //    - Select the version: a pinned RmQRVersion, or the best fit among those
        //      that hold the content by RmQRFitStrategy, optionally within one RmQRHeight
        // 3. Encode data codewords:
        //    - Write the ECI header (11 to 27 bits) when a charset is declared
        //    - Write the FNC1 indicator (3 bits, 11 in second position) when one is requested
        //    - Write mode indicator (3 bits) and character count indicator
        //    - Write the data bits
        //    - Add padding (terminator, byte alignment, 0xEC/0x11 pattern)
        // 4. Assemble the final message:
        //    - Reed-Solomon per block, then interleave data and ECC codewords
        //    - Append the version's remainder bits
        // 5. Place the symbol:
        //    - Place fixed patterns (finder 7x7 top-left, sub-finder 5x5 bottom-right,
        //      timing on all four edges, corner patterns, vertical timing columns with
        //      their 3x3 alignment patterns)
        //    - Place the final message in the two-column zigzag, walking column pairs
        //      leftward from the right edge
        //    - Apply THE mask: rMQR defines one fixed pattern, dark where
        //      ((row / 2) + (col / 3)) is even, so there is nothing to score or select
        //    - Place both format information copies (finder side and sub-finder side)
        // 6. Return RmQRCodeData (quiet zone handled by RmQRCodeData class)

        var quietZoneSize = options.QuietZoneSize;
        ValidateQuietZone(quietZoneSize);
        // One compare on the field that packs the segmentation and the FNC1 mode, so Single
        // without FNC1 reads no other option on its way in. The planning method validates the values.
        if (!options.TakesSingleRoute)
            return CreatePlanned(text, eccLevel, in options);

        var config = PrepareConfiguration(text, eccLevel, options.EciMode, options.AllowKanji, options.Version, options.FitStrategy, options.Height);
        var result = new RmQRCodeData(config.Version, quietZoneSize);
        var coreWidth = result.GetCoreWidth();
        var coreHeight = result.GetCoreHeight();
        var coreLength = coreWidth * coreHeight;

        // Core matrix up to 17 × 139 = 2,363 bytes: rented, not stack (same policy as
        // the Standard QR generator), returned in finally, never escapes.
        var rented = ArrayPool<byte>.Shared.Rent(coreLength);
        try
        {
            var core = rented.AsSpan(0, coreLength);
            WriteCoreModules(text, in config, core, coreWidth);
            result.SetCoreData(core);
            return result;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }
    }

    /// <summary>
    /// Encodes text into the buffer you provide, without allocating.
    /// </summary>
    /// <remarks>
    /// One byte per module, 0 light and 1 dark, row-major over the full width with the quiet zone included, so the module at (row, col) is <c>destination[row * width + col]</c>.
    /// </remarks>
    /// <param name="text">The text to encode. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage the rMQR code should survive, M or H.</param>
    /// <param name="destination">Where to write the matrix. Needs <see cref="RmQRCodeCalculatedSize.BufferSize"/> bytes, as reported by <see cref="TryGetRequiredBufferSize(ReadOnlySpan{char}, RmQREccLevel, out RmQRCodeCalculatedSize, in RmQRCodeGeneratorOptions)"/>.</param>
    /// <param name="options">Version, fit, ECI, quiet zone and segmentation settings. Size <paramref name="destination"/> with the same options.</param>
    /// <returns>The number of bytes written.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/> is too small, when the content does not fit, when the options contradict each other, or when <see cref="EciMode.Iso8859_1"/> is declared over content that is not Latin-1.</exception>
    public static int Create(ReadOnlySpan<char> text, RmQREccLevel eccLevel, Span<byte> destination, in RmQRCodeGeneratorOptions options = default)
    {
        var quietZoneSize = options.QuietZoneSize;
        ValidateQuietZone(quietZoneSize);
        if (!options.TakesSingleRoute)
            return CreatePlannedTo(text, eccLevel, destination, in options);

        var config = PrepareConfiguration(text, eccLevel, options.EciMode, options.AllowKanji, options.Version, options.FitStrategy, options.Height);
        var coreWidth = RmQRConstants.GetWidth(config.Version);
        var coreHeight = RmQRConstants.GetHeight(config.Version);
        var totalWidth = coreWidth + quietZoneSize * 2;
        var totalHeight = coreHeight + quietZoneSize * 2;
        var requiredSize = totalWidth * totalHeight;
        if (destination.Length < requiredSize)
            throw new ArgumentException($"Destination buffer too small: {requiredSize} bytes required (version {config.Version}, {totalWidth}x{totalHeight} modules), got {destination.Length} bytes. Use {nameof(TryGetRequiredBufferSize)} to calculate the required size.", nameof(destination));

        var target = destination.Slice(0, requiredSize);
        if (quietZoneSize == 0)
        {
            // The placer writes every core module, no clear needed.
            WriteCoreModules(text, in config, target, coreWidth);
            return requiredSize;
        }

        // Quiet zone: light rows above and below, light margins on every core row. The
        // placer writes the core straight into the strided window in between (no
        // intermediate core buffer, no row copies).
        QuietZoneWindow.ClearMargins(target, coreWidth, coreHeight, quietZoneSize);
        WriteCoreModules(text, in config, target.Slice(quietZoneSize * totalWidth + quietZoneSize), totalWidth);

        return requiredSize;
    }

    /// <summary>
    /// Reports how large the rMQR code will be, or <c>false</c> when the content does not fit.
    /// </summary>
    /// <param name="text">The text to size for. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage the rMQR code should survive, M or H.</param>
    /// <param name="size">The size on success, <c>default</c> when the content does not fit.</param>
    /// <param name="options">Version, fit, ECI, quiet zone and segmentation settings.</param>
    /// <returns><c>true</c> when the content fits.</returns>
    /// <remarks>
    /// <para>
    /// <c>false</c> means that and only that. Bad arguments still throw. rMQR holds 5 to 150 bytes, so not fitting is an ordinary answer here, which is why sizing is only offered in this form.
    /// </para>
    /// <para>
    /// Pass the options you will encode with, since segmentation and ECI can pick different versions and a buffer sized for one can be too small for the other.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when <see cref="RmQRCodeGeneratorOptions.Version"/> and <see cref="RmQRCodeGeneratorOptions.Height"/> disagree, or when <see cref="EciMode.Iso8859_1"/> is declared over content that is not Latin-1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for an out-of-range quiet zone, or an undefined level, version, fit strategy, height or segmentation.</exception>
    public static bool TryGetRequiredBufferSize(ReadOnlySpan<char> text, RmQREccLevel eccLevel, out RmQRCodeCalculatedSize size, in RmQRCodeGeneratorOptions options = default)
    {
        size = default;
        var quietZoneSize = options.QuietZoneSize;
        ValidateQuietZone(quietZoneSize);

        bool fits;
        RmQRVersion version;
        if (!options.TakesSingleRoute)
        {
            fits = TryGetRequiredBufferSizePlanned(text, eccLevel, in options, out version);
        }
        else
        {
            ValidateEci(text, options.EciMode);
            var analysis = TextAnalyzer.Analyze(text, options.EciMode, allowKanji: options.AllowKanji);
            fits = RmQRVersionSelector.TrySelect(analysis.EncodingMode, analysis.DataLength, analysis.EciMode, eccLevel, options.Version, options.FitStrategy, options.Height, out version);
        }

        if (!fits)
            return false;

        var totalWidth = RmQRConstants.GetWidth(version) + quietZoneSize * 2;
        var totalHeight = RmQRConstants.GetHeight(version) + quietZoneSize * 2;
        size = new RmQRCodeCalculatedSize(totalWidth * totalHeight, totalWidth, totalHeight, version);
        return true;
    }

    /// <summary>
    /// Mixed-mode fit without the "content is too long" throw.
    /// Mirrors <see cref="PrepareConfigurationOptimal"/>, fallback included, so the version reported here is the version an encode would use.
    /// </summary>
    private static bool TryPlanOptimalVersion(ReadOnlySpan<char> text, RmQREccLevel eccLevel, EciMode eciMode, bool allowKanji, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, RmQRSegmentation segmentation, Fnc1Mode fnc1, out RmQRVersion version)
    {
        ValidateOptimalEntry(text, eciMode, segmentation);

        var analysis = AnalyzeForPlan(text, eciMode, allowKanji, fnc1);
        return TryPlanOptimalVersion(text, eccLevel, in analysis, requestedVersion, fitStrategy, height, fnc1, out version);
    }

    /// <summary>The rest of <see cref="TryPlanOptimalVersion(ReadOnlySpan{char}, RmQREccLevel, EciMode, bool, RmQRVersion?, RmQRFitStrategy, RmQRHeight?, RmQRSegmentation, Fnc1Mode, out RmQRVersion)"/> from the analysis, which bytes input makes its own way.</summary>
    private static bool TryPlanOptimalVersion(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, Fnc1Mode fnc1, out RmQRVersion version)
    {
        byte[]? rentedTable = null;
        var tableLength = fnc1.IsActive ? RmQRSegmentPlanner.Fnc1TableLength(text, in analysis) : RmQRSegmentPlanner.TableLength(text, in analysis);
        Span<byte> table = tableLength == 0
            ? default
            : tableLength <= ModeSegmenter.Fnc1MaxStackParents
                ? stackalloc byte[ModeSegmenter.Fnc1MaxStackParents]
                : (rentedTable = ArrayPool<byte>.Shared.Rent(tableLength));
        try
        {
            bool useSegments, kanjiPlan = false, tableHoldsPlan;
            int tableFinalState, tablePlannedBits;
            if (fnc1.IsActive
                ? !RmQRSegmentPlanner.TrySelectVersionFnc1(text, in analysis, eccLevel, requestedVersion, fitStrategy, height, fnc1, table, out version, out useSegments, out tableHoldsPlan, out tableFinalState, out tablePlannedBits)
                : !RmQRSegmentPlanner.TrySelectVersion(text, in analysis, eccLevel, requestedVersion, fitStrategy, height, table, out version, out useSegments, out kanjiPlan, out tableHoldsPlan, out tableFinalState, out tablePlannedBits))
                return false;

            if (!useSegments)
                return true;

            Span<ModeSegment> plan = stackalloc ModeSegment[RmQRSegmentPlanner.MaxSegments];
            if (TryBuildPlan(text, in analysis, kanjiPlan, version, eccLevel, fnc1, table, tableHoldsPlan, tableFinalState, tablePlannedBits, plan, out _))
                return true;

            return fnc1.IsActive
                ? RmQRVersionSelector.TrySelectFnc1(analysis.EncodingMode, analysis.DataLength, analysis.EciMode, eccLevel, requestedVersion, fitStrategy, height, fnc1.RmQrHeaderBits, out version)
                : RmQRVersionSelector.TrySelect(analysis.EncodingMode, analysis.DataLength, analysis.EciMode, eccLevel, requestedVersion, fitStrategy, height, out version);
        }
        finally
        {
            if (rentedTable is not null)
                ArrayPool<byte>.Shared.Return(rentedTable, clearArray: false);
        }
    }

    /// <summary>The analysis a plan starts from: under FNC1 the FNC1 rule's (which plans no Kanji), otherwise the ordinary one with Kanji plans on.</summary>
    private static TextAnalysisResult AnalyzeForPlan(ReadOnlySpan<char> text, EciMode eciMode, bool allowKanji, Fnc1Mode fnc1)
        => fnc1.IsActive
            ? TextAnalyzer.AnalyzeFnc1(text, eciMode, allowKanji)
            : TextAnalyzer.Analyze(text, eciMode, allowKanji: allowKanji, planKanji: true);

    private static void ValidateQuietZone(int quietZoneSize)
    {
        // (139 + 2·qz) × (17 + 2·qz) must stay far below int.MaxValue. 10000 modules of
        // quiet zone is already absurd, so a simple hard cap keeps the math safe.
        if (quietZoneSize < 0 || quietZoneSize > 10_000)
            throw new ArgumentOutOfRangeException(nameof(quietZoneSize), $"Quiet zone size must be 0-10000, got {quietZoneSize}");
    }

    /// <summary>
    /// Everything the mixed-mode entry points must reject, gathered off the single-mode route so <see cref="RmQRSegmentation.Single"/> pays only one compare.
    /// </summary>
    private static void ValidateOptimalEntry(ReadOnlySpan<char> text, EciMode eciMode, RmQRSegmentation segmentation)
    {
        ValidateOptimalSegmentation(segmentation);
        ValidateEci(text, eciMode);
    }

    private static void ValidateOptimalSegmentation(RmQRSegmentation segmentation)
    {
        if (segmentation != RmQRSegmentation.Optimal)
        {
            throw new ArgumentOutOfRangeException(nameof(segmentation), (int)segmentation > RmQRCodeGeneratorOptions.LargestKeptSegmentation
                ? $"Invalid rMQR segmentation: a value below 0 or above {RmQRCodeGeneratorOptions.LargestKeptSegmentation}"
                : $"Invalid rMQR segmentation: {segmentation}");
        }
    }

    private static void ValidateEci(ReadOnlySpan<char> text, EciMode eciMode)
    {
        if (eciMode is not (EciMode.Default or EciMode.Iso8859_1 or EciMode.Utf8))
            throw new ArgumentOutOfRangeException(nameof(eciMode), $"Unsupported ECI mode for rMQR: {eciMode}");
        if (eciMode == EciMode.Iso8859_1 && !CharacterSets.IsValidISO88591(text))
            throw new ArgumentException("The content contains characters that cannot be represented by ISO-8859-1. Use EciMode.Utf8 or EciMode.Default.", nameof(eciMode));
    }

    /// <summary>Analyzes the text under the requested ECI and selects / validates the version.</summary>
    private static RmQRConfiguration PrepareConfiguration(ReadOnlySpan<char> text, RmQREccLevel eccLevel, EciMode eciMode, bool allowKanji, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height)
    {
        ValidateEci(text, eciMode);

        // Default resolves to no ECI for ASCII, assignment 3 for Latin-1 beyond
        // ASCII, Kanji mode (no ECI) for text JIS X 0208 holds entirely, and
        // assignment 26 for other Unicode. DataLength is the encoded byte count, or
        // the character count in Kanji mode.
        var analysis = TextAnalyzer.Analyze(text, eciMode, allowKanji: allowKanji);
        return PrepareConfiguration(in analysis, eccLevel, requestedVersion, fitStrategy, height);
    }

    /// <summary>Selects / validates the version for an analysis already made.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RmQRConfiguration PrepareConfiguration(in TextAnalysisResult analysis, RmQREccLevel eccLevel, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height)
    {
        var version = analysis.EciMode == EciMode.Default
            ? RmQRVersionSelector.Select(analysis.EncodingMode, analysis.DataLength, eccLevel, requestedVersion, fitStrategy, height)
            : RmQRVersionSelector.Select(analysis.EncodingMode, analysis.DataLength, analysis.EciMode, eccLevel, requestedVersion, fitStrategy, height);
        return new RmQRConfiguration(version, eccLevel, analysis);
    }

    /// <summary>
    /// Runs encode → ECC + interleave → placement into a byte-per-module core window (width × height, rows <paramref name="stride"/> bytes apart, every core module written, and stride == width for a packed core).
    /// Allocation-free: fixed stack budgets.
    /// </summary>
    private static void WriteCoreModules(ReadOnlySpan<char> text, in RmQRConfiguration config, Span<byte> core, int stride)
    {
        // Dispatch on the *resolved* ECI, not the requested one: an explicit
        // Iso8859_1 / Utf8 is carried through analysis verbatim and never collapses to
        // Default, so the no-ECI writer is reached only when no ECI is to be emitted.
        if (config.Analysis.EciMode == EciMode.Default)
            WriteCoreModulesWithoutEci(text, in config, core, stride);
        else
            WriteCoreModulesWithEci(text, in config, core, stride);
    }

    private static void WriteCoreModulesWithoutEci(ReadOnlySpan<char> text, in RmQRConfiguration config, Span<byte> core, int stride)
    {
        Span<byte> dataCodewords = stackalloc byte[MaxDataCodewords];
        var analysis = config.Analysis;
        Debug.Assert(analysis.EciMode == EciMode.Default);
        var dataCount = RmQRBinaryEncoder.EncodeDataCodewordsWithoutEci(text, config.Version, config.EccLevel, in analysis, dataCodewords);

        Span<byte> finalMessage = stackalloc byte[MaxFinalMessageBytes];
        finalMessage = finalMessage.Slice(0, RmQRCodewordEncoder.GetFinalMessageSize(config.Version));
        RmQRCodewordEncoder.AssembleFinalMessage(dataCodewords.Slice(0, dataCount), config.Version, config.EccLevel, finalMessage);

        RmQRModulePlacer.PlaceSymbol(core, stride, config.Version, config.EccLevel, finalMessage);
    }

    private static void WriteCoreModulesWithEci(ReadOnlySpan<char> text, in RmQRConfiguration config, Span<byte> core, int stride)
    {
        Span<byte> dataCodewords = stackalloc byte[MaxDataCodewords];
        var analysis = config.Analysis;
        var dataCount = RmQRBinaryEncoder.EncodeDataCodewords(text, config.Version, config.EccLevel, in analysis, dataCodewords);

        Span<byte> finalMessage = stackalloc byte[MaxFinalMessageBytes];
        finalMessage = finalMessage.Slice(0, RmQRCodewordEncoder.GetFinalMessageSize(config.Version));
        RmQRCodewordEncoder.AssembleFinalMessage(dataCodewords.Slice(0, dataCount), config.Version, config.EccLevel, finalMessage);

        RmQRModulePlacer.PlaceSymbol(core, stride, config.Version, config.EccLevel, finalMessage);
    }

    // Mixed-mode segmentation (RmQRSegmentation.Optimal), in its own non-inlined methods so the
    // single-mode entry points above keep their frame and codegen. The plan buffer lives here and
    // not in the planner, because a plan is a caller-lent Span<ModeSegment> that never escapes.
    // Content no plan can shrink never sets it up (TrySelectUnplanned). The buffer has a method of
    // its own because a buffer allocated under a condition is a dynamic stack allocation, which
    // slows the planned encode.

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static RmQRCodeData CreateOptimal(ReadOnlySpan<char> text, RmQREccLevel eccLevel, EciMode eciMode, bool allowKanji, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, RmQRSegmentation segmentation, Fnc1Mode fnc1)
    {
        ValidateOptimalEntry(text, eciMode, segmentation);
        var analysis = AnalyzeForPlan(text, eciMode, allowKanji, fnc1);
        return CreateOptimalFromAnalysis(text, eccLevel, in analysis, requestedVersion, fitStrategy, height, quietZoneSize, fnc1);
    }

    /// <summary>The rest of <see cref="CreateOptimal(ReadOnlySpan{char}, RmQREccLevel, EciMode, bool, RmQRVersion?, RmQRFitStrategy, RmQRHeight?, int, RmQRSegmentation, Fnc1Mode)"/> from the analysis, which bytes input makes its own way.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static RmQRCodeData CreateOptimal(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, Fnc1Mode fnc1)
        => CreateOptimalFromAnalysis(text, eccLevel, in analysis, requestedVersion, fitStrategy, height, quietZoneSize, fnc1);

    /// <summary>Writes content no plan can shrink without a plan, and plans the rest in <see cref="CreateOptimalPlanned"/>. Inlined, so the text entry reaches the plan buffer in one call.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RmQRCodeData CreateOptimalFromAnalysis(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, Fnc1Mode fnc1)
    {
        if (TrySelectUnplanned(text, in analysis, eccLevel, requestedVersion, fitStrategy, height, fnc1, out var version))
            return CreateFromConfiguration(text, new RmQRConfiguration(version, eccLevel, analysis), analysis.EciMode, segments: default, quietZoneSize, fnc1);

        return CreateOptimalPlanned(text, eccLevel, in analysis, requestedVersion, fitStrategy, height, quietZoneSize, fnc1);
    }

    /// <summary>The plan buffer's frame.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static RmQRCodeData CreateOptimalPlanned(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, Fnc1Mode fnc1)
    {
        Span<ModeSegment> plan = stackalloc ModeSegment[RmQRSegmentPlanner.MaxSegments];
        var config = PrepareConfigurationOptimal(text, eccLevel, in analysis, requestedVersion, fitStrategy, height, fnc1, plan, out var segmentCount, out var planCharset);
        return CreateFromConfiguration(text, in config, planCharset, plan.Slice(0, segmentCount), quietZoneSize, fnc1);
    }

    /// <summary>Writes the symbol <paramref name="config"/> fits: the planned runs, or the single-mode stream when there are none.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RmQRCodeData CreateFromConfiguration(ReadOnlySpan<char> text, in RmQRConfiguration config, EciMode planCharset, ReadOnlySpan<ModeSegment> segments, int quietZoneSize, Fnc1Mode fnc1)
    {
        var result = new RmQRCodeData(config.Version, quietZoneSize);
        var coreWidth = result.GetCoreWidth();
        var coreLength = coreWidth * result.GetCoreHeight();
        var rented = ArrayPool<byte>.Shared.Rent(coreLength);
        try
        {
            var core = rented.AsSpan(0, coreLength);
            WriteCoreModulesPlanned(text, in config, planCharset, segments, fnc1, core, coreWidth);
            result.SetCoreData(core);
            return result;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CreateOptimalTo(ReadOnlySpan<char> text, RmQREccLevel eccLevel, EciMode eciMode, bool allowKanji, Span<byte> destination, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, RmQRSegmentation segmentation, Fnc1Mode fnc1)
    {
        ValidateOptimalEntry(text, eciMode, segmentation);
        var analysis = AnalyzeForPlan(text, eciMode, allowKanji, fnc1);
        return CreateOptimalFromAnalysisTo(text, eccLevel, in analysis, destination, requestedVersion, fitStrategy, height, quietZoneSize, fnc1);
    }

    /// <summary>The rest of <see cref="CreateOptimalTo(ReadOnlySpan{char}, RmQREccLevel, EciMode, bool, Span{byte}, RmQRVersion?, RmQRFitStrategy, RmQRHeight?, int, RmQRSegmentation, Fnc1Mode)"/> from the analysis, which bytes input makes its own way.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CreateOptimalTo(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, Span<byte> destination, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, Fnc1Mode fnc1)
        => CreateOptimalFromAnalysisTo(text, eccLevel, in analysis, destination, requestedVersion, fitStrategy, height, quietZoneSize, fnc1);

    /// <summary>Writes content no plan can shrink without a plan, and plans the rest in <see cref="CreateOptimalPlannedTo"/>. Inlined, so the text entry reaches the plan buffer in one call.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CreateOptimalFromAnalysisTo(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, Span<byte> destination, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, Fnc1Mode fnc1)
    {
        if (TrySelectUnplanned(text, in analysis, eccLevel, requestedVersion, fitStrategy, height, fnc1, out var version))
            return CreateFromConfigurationTo(text, new RmQRConfiguration(version, eccLevel, analysis), analysis.EciMode, segments: default, destination, quietZoneSize, fnc1);

        return CreateOptimalPlannedTo(text, eccLevel, in analysis, destination, requestedVersion, fitStrategy, height, quietZoneSize, fnc1);
    }

    /// <summary>The plan buffer's frame.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CreateOptimalPlannedTo(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, Span<byte> destination, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, int quietZoneSize, Fnc1Mode fnc1)
    {
        Span<ModeSegment> plan = stackalloc ModeSegment[RmQRSegmentPlanner.MaxSegments];
        var config = PrepareConfigurationOptimal(text, eccLevel, in analysis, requestedVersion, fitStrategy, height, fnc1, plan, out var segmentCount, out var planCharset);
        return CreateFromConfigurationTo(text, in config, planCharset, plan.Slice(0, segmentCount), destination, quietZoneSize, fnc1);
    }

    /// <summary>Writes the symbol <paramref name="config"/> fits into <paramref name="destination"/>: the planned runs, or the single-mode stream when there are none.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CreateFromConfigurationTo(ReadOnlySpan<char> text, in RmQRConfiguration config, EciMode planCharset, ReadOnlySpan<ModeSegment> segments, Span<byte> destination, int quietZoneSize, Fnc1Mode fnc1)
    {
        var coreWidth = RmQRConstants.GetWidth(config.Version);
        var coreHeight = RmQRConstants.GetHeight(config.Version);
        var totalWidth = coreWidth + quietZoneSize * 2;
        var totalHeight = coreHeight + quietZoneSize * 2;
        var requiredSize = totalWidth * totalHeight;
        if (destination.Length < requiredSize)
            throw new ArgumentException($"Destination buffer too small: {requiredSize} bytes required (version {config.Version}, {totalWidth}x{totalHeight} modules), got {destination.Length} bytes. Use {nameof(TryGetRequiredBufferSize)} to calculate the required size.", nameof(destination));

        var target = destination.Slice(0, requiredSize);
        if (quietZoneSize == 0)
        {
            WriteCoreModulesPlanned(text, in config, planCharset, segments, fnc1, target, coreWidth);
            return requiredSize;
        }

        QuietZoneWindow.ClearMargins(target, coreWidth, coreHeight, quietZoneSize);
        WriteCoreModulesPlanned(text, in config, planCharset, segments, fnc1, target.Slice(quietZoneSize * totalWidth + quietZoneSize), totalWidth);
        return requiredSize;
    }

    /// <summary>
    /// The version of content no plan can shrink, settled before the plan buffer and the scan's table exist: content the scan never prices (all-Numeric, Kanji, empty or too long) at its single-mode fit, and a requested version the single-mode stream fits.
    /// False leaves the choice to <see cref="PrepareConfigurationOptimal"/>. For the content it settles, it throws what that method throws, in the same order.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TrySelectUnplanned(ReadOnlySpan<char> text, in TextAnalysisResult analysis, RmQREccLevel eccLevel, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, Fnc1Mode fnc1, out RmQRVersion version)
    {
        var tableLength = fnc1.IsActive ? RmQRSegmentPlanner.Fnc1TableLength(text, in analysis) : RmQRSegmentPlanner.TableLength(text, in analysis);
        if (tableLength == 0)
        {
            version = fnc1.IsActive
                ? RmQRSegmentPlanner.SelectSingleFnc1(in analysis, eccLevel, requestedVersion, fitStrategy, height, fnc1)
                : RmQRSegmentPlanner.SelectSingle(in analysis, eccLevel, requestedVersion, fitStrategy, height);
            return true;
        }

        version = default;
        if (requestedVersion is not { } requested)
            return false;

        RmQRVersionSelector.ValidateFitArguments(eccLevel, fitStrategy, height, requestedVersion, analysis.EciMode);
        version = requested;
        return fnc1.IsActive
            ? RmQRVersionSelector.FitsFnc1(requested, eccLevel, analysis.EncodingMode, analysis.DataLength, analysis.EciMode, fnc1.RmQrHeaderBits)
            : RmQRVersionSelector.Fits(requested, eccLevel, analysis.EncodingMode, analysis.DataLength, analysis.EciMode);
    }

    /// <summary>
    /// Analyzes the content, fits a version under mixed-mode segmentation, and writes the plan.
    /// A zero <paramref name="segmentCount"/> means the single-mode stream is what gets emitted, which is the case whenever mixing would not shrink the rMQR code.
    /// <paramref name="planCharset"/> is the charset the plan is written under: none for a Kanji-eligible text's Kanji plan, whose Byte runs hold only ASCII.
    /// </summary>
    private static RmQRConfiguration PrepareConfigurationOptimal(ReadOnlySpan<char> text, RmQREccLevel eccLevel, in TextAnalysisResult analysis, RmQRVersion? requestedVersion, RmQRFitStrategy fitStrategy, RmQRHeight? height, Fnc1Mode fnc1, Span<ModeSegment> plan, out int segmentCount, out EciMode planCharset)
    {
        byte[]? rentedTable = null;
        var tableLength = fnc1.IsActive ? RmQRSegmentPlanner.Fnc1TableLength(text, in analysis) : RmQRSegmentPlanner.TableLength(text, in analysis);
        Span<byte> table = tableLength == 0
            ? default
            : tableLength <= ModeSegmenter.Fnc1MaxStackParents
                ? stackalloc byte[ModeSegmenter.Fnc1MaxStackParents]
                : (rentedTable = ArrayPool<byte>.Shared.Rent(tableLength));
        try
        {
            bool useSegments, kanjiPlan = false, tableHoldsPlan;
            int tableFinalState, tablePlannedBits;
            var version = fnc1.IsActive
                ? RmQRSegmentPlanner.SelectVersionFnc1(text, in analysis, eccLevel, requestedVersion, fitStrategy, height, fnc1, table, out useSegments, out tableHoldsPlan, out tableFinalState, out tablePlannedBits)
                : RmQRSegmentPlanner.SelectVersion(text, in analysis, eccLevel, requestedVersion, fitStrategy, height, table, out useSegments, out kanjiPlan, out tableHoldsPlan, out tableFinalState, out tablePlannedBits);
            segmentCount = 0;
            planCharset = kanjiPlan ? EciMode.Default : analysis.EciMode;

            if (useSegments && !TryBuildPlan(text, in analysis, kanjiPlan, version, eccLevel, fnc1, table, tableHoldsPlan, tableFinalState, tablePlannedBits, plan, out segmentCount))
            {
                // No plan could be built for this version: it needs more runs than the buffer holds, the
                // decoder would misread it, or the exact re-cost disagrees with the dynamic program. The scan
                // accepts a requested version unpriced, so there the content can also be unplannable or too long.
                // Only the single-mode fit is left to emit, and it throws "content is too long" when there is none.
                segmentCount = 0;
                version = fnc1.IsActive
                    ? RmQRSegmentPlanner.SelectSingleFnc1(in analysis, eccLevel, requestedVersion, fitStrategy, height, fnc1)
                    : RmQRSegmentPlanner.SelectSingle(in analysis, eccLevel, requestedVersion, fitStrategy, height);
            }

            return new RmQRConfiguration(version, eccLevel, analysis);
        }
        finally
        {
            if (rentedTable is not null)
                ArrayPool<byte>.Shared.Return(rentedTable, clearArray: false);
        }
    }

    /// <summary>
    /// Builds the plan the version scan chose: a Kanji-eligible text's Kanji plan, the FNC1 program's plan under FNC1, or the plan in the analysis's charset.
    /// The plan comes from the scan's <paramref name="table"/> where <paramref name="tableHoldsPlan"/> says the table is its, and from a run of its own otherwise.
    /// </summary>
    private static bool TryBuildPlan(ReadOnlySpan<char> text, in TextAnalysisResult analysis, bool kanjiPlan, RmQRVersion version, RmQREccLevel eccLevel, Fnc1Mode fnc1, ReadOnlySpan<byte> table, bool tableHoldsPlan, int tableFinalState, int tablePlannedBits, Span<ModeSegment> plan, out int segmentCount)
        => kanjiPlan
            ? tableHoldsPlan
                ? RmQRSegmentPlanner.TryBuildKanjiPlan(text, version, eccLevel, table, tableFinalState, tablePlannedBits, plan, out segmentCount)
                : RmQRSegmentPlanner.TryBuildKanjiPlan(text, version, eccLevel, plan, out segmentCount)
            : fnc1.IsActive
                ? tableHoldsPlan
                    ? RmQRSegmentPlanner.TryBuildPlanFnc1(text, analysis.EciMode, version, eccLevel, fnc1, table, tableFinalState, tablePlannedBits, plan, out segmentCount)
                    : RmQRSegmentPlanner.TryBuildPlanFnc1(text, analysis.EciMode, version, eccLevel, fnc1, plan, out segmentCount)
                : tableHoldsPlan
                    ? RmQRSegmentPlanner.TryBuildPlan(text, analysis.EciMode, version, eccLevel, table, tableFinalState, tablePlannedBits, plan, out segmentCount)
                    : RmQRSegmentPlanner.TryBuildPlan(text, analysis.EciMode, version, eccLevel, plan, out segmentCount);

    private static void WriteCoreModulesPlanned(ReadOnlySpan<char> text, in RmQRConfiguration config, EciMode planCharset, ReadOnlySpan<ModeSegment> segments, Fnc1Mode fnc1, Span<byte> core, int stride)
    {
        if (segments.Length == 0)
        {
            if (fnc1.IsActive)
                WriteCoreModulesFnc1(text, in config, fnc1, core, stride);
            else
                WriteCoreModules(text, in config, core, stride);
            return;
        }

        Span<byte> dataCodewords = stackalloc byte[MaxDataCodewords];
        var dataCount = fnc1.IsActive
            ? RmQRBinaryEncoder.EncodeDataCodewordsSegmentedFnc1(text, config.Version, config.EccLevel, planCharset, fnc1, segments, dataCodewords)
            : RmQRBinaryEncoder.EncodeDataCodewordsSegmented(text, config.Version, config.EccLevel, planCharset, segments, dataCodewords);

        Span<byte> finalMessage = stackalloc byte[MaxFinalMessageBytes];
        finalMessage = finalMessage.Slice(0, RmQRCodewordEncoder.GetFinalMessageSize(config.Version));
        RmQRCodewordEncoder.AssembleFinalMessage(dataCodewords.Slice(0, dataCount), config.Version, config.EccLevel, finalMessage);

        RmQRModulePlacer.PlaceSymbol(core, stride, config.Version, config.EccLevel, finalMessage);
    }

    private readonly record struct RmQRConfiguration(RmQRVersion Version, RmQREccLevel EccLevel, TextAnalysisResult Analysis);
}
