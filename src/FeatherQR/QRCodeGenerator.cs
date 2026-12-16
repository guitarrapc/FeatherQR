using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using FeatherQR.Internals;
using FeatherQR.Internals.BinaryEncoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR;

/// <summary>
/// Encodes text or bytes into a Standard QR code (ISO/IEC 18004), versions 1 to 40.
/// </summary>
/// <remarks>
/// Writes Numeric, Alphanumeric and Byte mode, the last as ISO-8859-1 or UTF-8 with an ECI header, and Kanji mode.
/// Bytes are written as they are, under the ECI assignment the caller names or under none.
/// Kanji mode carries text whose every character is in JIS X 0208 (Japanese, and the Greek, Cyrillic and symbols that table holds) at 13 bits a character with no ECI header, where UTF-8 would take 16 or 24. It is written only when the caller sets <see cref="QRCodeGeneratorOptions.AllowKanji"/>, the charset is left at <see cref="EciMode.Default"/> and no byte order mark is asked for, and that option is off by default for reader compatibility.
/// Under <see cref="QRSegmentation.Optimal"/> such text with ASCII in it can be written as Kanji runs beside Numeric, Alphanumeric and Byte runs of the ASCII, where that is the smaller symbol.
/// A Structured Append set of such text is written in Kanji mode too, with the XOR of the text's Shift_JIS bytes as its parity: under both segmentations when every character is in the table, and under <see cref="QRSegmentation.Optimal"/> with ASCII in it where that set needs fewer symbols than the UTF-8 set, or as many at a lower version.
/// </remarks>
public static partial class QRCodeGenerator
{
    // -----------------------------------------------------
    // QR Code Data Structure
    // -----------------------------------------------------
    //
    // 1. Header
    // ┌─────────────────┬───────────────┬────────────────┐
    // │ ECI (0, 12-28b) │ Mode (4b)     │ Count (8-16b)  │
    // └─────────────────┴───────────────┴────────────────┘
    // 2. Data
    // ┌──────────────────────────────────────────────────┐
    // │ Encoded data (variable length)                   │
    // └──────────────────────────────────────────────────┘
    // 3. Padding
    // ┌──────┬────────┬──────────────────────────────────┐
    // │ Term │ Align  │ Pad bytes (0xEC, 0x11...)        │
    // │ (4b) │ (0-7b) │ (until dataCapacityBits reached) │
    // └──────┴────────┴──────────────────────────────────┘

    private const int ModeIndicatorBits = 4;

    /// <summary>The internal mask-pattern value meaning "select the lowest-penalty pattern".</summary>
    private const int AutomaticMask = -1;

    /// <summary>Symbols of a Structured Append set planned in one pass, <c>ModeSegmenter.Lanes</c> where that exists.</summary>
    private const int MaxPlanLanes = 8;

    /// <summary>Whether the analysis may resolve to Kanji mode: the caller asked for it, and no byte order mark asks for UTF-8 instead.</summary>
    private static bool AllowsKanji(in QRCodeGeneratorOptions options) => options.AllowKanji && !options.Utf8Bom;

    /// <summary>
    /// The single-mode path when nothing narrows the version and nothing boosts the level: the smallest version that holds the content is picked from the one analysis.
    /// </summary>
    private static QRCodeData CreateAutomatic(ReadOnlySpan<char> text, QREccLevel eccLevel, bool utf8BOM, EciMode eciMode, bool allowKanji, int quietZoneSize, int maskPattern)
    {
        // QR code generation process:
        // ------------------------------------------------
        // 1. Validate input parameters (quiet zone size, ECI, ECC level)
        // 2. Prepare configuration:
        //    - Analyze text to determine optimal encoding mode (Numeric/Alphanumeric/Byte)
        //    - Select QR code version based on data length and ECC level
        //      (a narrowed range or a boost resolves it in ResolveConfiguration instead,
        //      from the same single analysis)
        //    - Get error correction info for the selected version
        // 3. Calculate buffer sizes (data capacity, ECC capacity, interleaved size)
        // 4. Encode data:
        //    - Write mode indicator (4 bits) and character count indicator
        //    - Write actual data content
        //    - Add padding to fill code word capacity (terminator + alignment + 0xEC/0x11 pattern)
        // 5. Calculate error correction codewords using Reed-Solomon (per block)
        // 6. Interleave data and ECC codewords (according to QR code specification)
        // 7. Write QR matrix:
        //    - Place fixed patterns (finder, separators, alignment, timing, dark module)
        //    - Reserve areas for format and version information
        //    - Take the version's cached function-pattern template and blocked-module bitmask
        //    - Place data modules in zigzag pattern
        //    - Apply optimal mask pattern (test all 8 patterns, select best)
        //    - Place version information (version 7+ only, and the stream form of automatic
        //      selection writes it with the winner, see WriteQRMatrix)
        //    - Place format information (ECC level + mask pattern)
        // 8. Return QRCodeData (quiet zone handled by QRCodeData class)

        ValidateQuietZoneSize(quietZoneSize);
        ValidateEciMode(text, eciMode);
        ValidateEccLevel(eccLevel);

        var config = PrepareConfiguration(text, eccLevel, utf8BOM, eciMode, allowKanji);
        return CreateCore(text, in config, quietZoneSize, maskPattern);
    }

    /// <summary>
    /// Writes the symbol a prepared configuration describes. The arguments it came from were validated by whoever prepared it.
    /// </summary>
    private static QRCodeData CreateCore(ReadOnlySpan<char> text, in QRConfiguration config, int quietZoneSize, int maskPattern)
    {
        var result = new QRCodeData(config.Version, quietZoneSize);
        var coreSize = result.GetCoreSize();
        var dataLength = coreSize * coreSize;

        byte[]? rentedWorkBuffer = null;

        try
        {
            rentedWorkBuffer = ArrayPool<byte>.Shared.Rent(dataLength);
            // No clear: the placement template covers every core module.
            var workBuffer = rentedWorkBuffer.AsSpan(0, dataLength);

            WriteCoreModules(text, config, workBuffer, coreSize, maskPattern);

            result.SetCoreData(workBuffer);

            return result;
        }
        finally
        {
            if (rentedWorkBuffer is not null)
                ArrayPool<byte>.Shared.Return(rentedWorkBuffer, clearArray: false);
        }
    }

    /// <summary>The automatic single-mode path into <paramref name="destination"/>. See <see cref="CreateAutomatic(ReadOnlySpan{char}, QREccLevel, bool, EciMode, bool, int, int)"/>.</summary>
    private static int CreateAutomatic(ReadOnlySpan<char> text, QREccLevel eccLevel, Span<byte> destination, bool utf8BOM, EciMode eciMode, bool allowKanji, int quietZoneSize, int maskPattern)
    {
        ValidateQuietZoneSize(quietZoneSize);
        ValidateEciMode(text, eciMode);
        ValidateEccLevel(eccLevel);

        var config = PrepareConfiguration(text, eccLevel, utf8BOM, eciMode, allowKanji);
        return CreateCore(text, in config, destination, quietZoneSize, maskPattern);
    }

    /// <summary>
    /// Writes the symbol a prepared configuration describes into <paramref name="destination"/>. The arguments it came from were validated by whoever prepared it.
    /// </summary>
    private static int CreateCore(ReadOnlySpan<char> text, in QRConfiguration config, Span<byte> destination, int quietZoneSize, int maskPattern)
    {
        var coreSize = QRCodeData.SizeFromVersion(config.Version);
        var (totalSize, requiredSize) = CalculateMatrixSize(coreSize, quietZoneSize);
        if (destination.Length < requiredSize)
            throw new ArgumentException($"Destination buffer too small: {requiredSize} bytes required (version {config.Version}, {totalSize}x{totalSize} modules), got {destination.Length} bytes. Use {nameof(TryGetRequiredBufferSize)} to calculate the required size.", nameof(destination));

        // The placement template covers every core module, so only the quiet zone
        // needs zeroed memory.
        var target = destination.Slice(0, requiredSize);

        if (quietZoneSize == 0)
        {
            WriteCoreModules(text, config, target, coreSize, maskPattern);
        }
        else
        {
            // The placement pipeline needs a contiguous coreSize-stride matrix.
#if NETSTANDARD2_1_OR_GREATER || NET5_0_OR_GREATER
            // It is built at the start of the destination and moved into the quiet zone's window there, with only the margins cleared.
            WriteCoreModules(text, config, target.Slice(0, coreSize * coreSize), coreSize, maskPattern);
            QuietZoneWindow.CenterCore(target, coreSize, coreSize, quietZoneSize);
#else
            target.Clear();
            var rented = ArrayPool<byte>.Shared.Rent(coreSize * coreSize);
            try
            {
                var core = rented.AsSpan(0, coreSize * coreSize);
                WriteCoreModules(text, config, core, coreSize, maskPattern);
                CopyIntoWindow(core, target, coreSize, quietZoneSize);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
#endif
        }

        return requiredSize;
    }

#if !NETSTANDARD2_1_OR_GREATER && !NET5_0_OR_GREATER
    /// <summary>
    /// Copies the rows of the contiguous <paramref name="core"/> into the window the quiet zone leaves in <paramref name="target"/>,
    /// which the caller cleared before building the core. netstandard2.0 takes this path and not the move in place: on .NET Framework,
    /// the runtime that loads it, the move is the slower of the two. netstandard2.1 moves the core in place, which is no slower on .NET 6 and 7.
    /// </summary>
    private static void CopyIntoWindow(ReadOnlySpan<byte> core, Span<byte> target, int coreSize, int quietZoneSize)
    {
        var totalSize = coreSize + 2 * quietZoneSize;
        for (var row = 0; row < coreSize; row++)
            core.Slice(row * coreSize, coreSize).CopyTo(target.Slice((row + quietZoneSize) * totalSize + quietZoneSize, coreSize));
    }
#endif

    /// <summary>
    /// Runs the encode → ECC → interleave → module placement pipeline and writes the core module matrix (one byte per module, no quiet zone) into <paramref name="coreBuffer"/>.
    /// </summary>
    /// <param name="text">The text to encode.</param>
    /// <param name="config">Prepared QR configuration.</param>
    /// <param name="coreBuffer">Output buffer of coreSize × coreSize bytes (every module is written, so no zeroing is required).</param>
    /// <param name="coreSize">Module count per side without quiet zone.</param>
    /// <param name="maskPattern">Pinned mask pattern (0-7), or <see cref="AutomaticMask"/> for penalty-scored selection.</param>
    private static void WriteCoreModules(ReadOnlySpan<char> text, in QRConfiguration config, Span<byte> coreBuffer, int coreSize, int maskPattern)
    {
        var dataCapacity = CalculateMaxBitStringLength(config.Version, config.EccLevel, config.Encoding);
        var dataBufferSize = (dataCapacity + 7) / 8; // bits to bytes, rounded up
        var totalBlocks = config.EccInfo.BlocksInGroup1 + config.EccInfo.BlocksInGroup2;
        var eccBufferSize = totalBlocks * config.EccInfo.ECCPerBlock;
        var interleavedSize = BinaryInterleaver.CalculateInterleavedSize(config.EccInfo, QRCodeConstants.GetRemainderBits(config.Version));

        Span<byte> dataBuffer = stackalloc byte[dataBufferSize];
        Span<byte> eccBuffer = stackalloc byte[eccBufferSize];
        Span<byte> interleavedBuffer = stackalloc byte[interleavedSize];

        var encodedLength = EncodeData(text, config, dataBuffer);
        var encodedData = dataBuffer.Slice(0, encodedLength);

        CalculateErrorCorrection(encodedData, config.EccInfo, eccBuffer);
        InterleaveCodewords(encodedData, eccBuffer, config.EccInfo, config.Version, interleavedBuffer);
        WriteQRMatrix(coreBuffer, coreSize, config.Version, interleavedBuffer, config.EccLevel, maskPattern);
    }

    // ---- the Create surface -----------------------------------------------------------
    //
    // No string overloads: string converts to ReadOnlySpan<char>, so Create("text", ecc) binds. On the
    // netstandard2.0 asset the span comes from the System.Memory package, and only C# 14 synthesizes
    // that conversion there. Older compilers write Create(text.AsSpan(), ecc).
    //
    // No throwing sizing method beside TryGetRequiredBufferSize: "does not fit" is an answer about the
    // data, not a defect.

    /// <summary>
    /// Encodes text into a QR code.
    /// </summary>
    /// <param name="text">The text to encode. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage the QR code should survive: L recovers 7% of it, M 15%, Q 25% and H 30%.</param>
    /// <param name="options">Encoding, version, quiet zone and segmentation settings. Omit for the defaults.</param>
    /// <returns>The module matrix.</returns>
    /// <exception cref="ArgumentException">Thrown when the content does not fit any version <see cref="QRCodeGeneratorOptions.Version"/> allows, when the options contradict each other, or when <see cref="EciMode.Iso8859_1"/> is declared over content that is not Latin-1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for an undefined level or option value, or a quiet zone outside 0 to 10,000.</exception>
    public static QRCodeData Create(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options = default)
    {
        // One compare on the field that packs the segmentation and the FNC1 mode, so Single
        // without FNC1 reads no other option on its way in. The planning method validates the values.
        if (!options.TakesSingleRoute)
            return CreateOptimal(text, eccLevel, in options);

        if (options.Version.IsAny && !options.BoostEccLevel)
            return CreateAutomatic(text, eccLevel, options.Utf8Bom, options.EciMode, options.AllowKanji, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);

        return CreateResolved(text, eccLevel, in options);
    }

    /// <summary>
    /// Encodes text into the buffer you provide, without allocating.
    /// </summary>
    /// <remarks>
    /// One byte per module, 0 light and 1 dark, row-major with the quiet zone included, so the module at (row, col) is <c>destination[row * size + col]</c>.
    /// Every byte up to <see cref="QRCodeCalculatedSize.BufferSize"/> is written, so a dirty pooled buffer is fine, and anything past that is left alone.
    /// <code>
    /// if (!QRCodeGenerator.TryGetRequiredBufferSize(text, QREccLevel.M, out var calculated))
    ///     return; // does not fit version 40 at this level
    /// var buffer = ArrayPool&lt;byte&gt;.Shared.Rent(calculated.BufferSize);
    /// var written = QRCodeGenerator.Create(text, QREccLevel.M, buffer);
    /// // ... consume buffer.AsSpan(0, written) ...
    /// ArrayPool&lt;byte&gt;.Shared.Return(buffer);
    /// </code>
    /// </remarks>
    /// <param name="text">The text to encode. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage the QR code should survive: L recovers 7% of it, M 15%, Q 25% and H 30%.</param>
    /// <param name="destination">Where to write the matrix. Needs <see cref="QRCodeCalculatedSize.BufferSize"/> bytes, as reported by <see cref="TryGetRequiredBufferSize(ReadOnlySpan{char}, QREccLevel, out QRCodeCalculatedSize, in QRCodeGeneratorOptions)"/>.</param>
    /// <param name="options">Encoding, version, quiet zone and segmentation settings. Size <paramref name="destination"/> with the same options.</param>
    /// <returns>The number of bytes written.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/> is too small, when the content does not fit any version <see cref="QRCodeGeneratorOptions.Version"/> allows, when the options contradict each other, or when <see cref="EciMode.Iso8859_1"/> is declared over content that is not Latin-1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for an undefined level or option value, or a quiet zone outside 0 to 10,000.</exception>
    public static int Create(ReadOnlySpan<char> text, QREccLevel eccLevel, Span<byte> destination, in QRCodeGeneratorOptions options = default)
    {
        if (!options.TakesSingleRoute)
            return CreateOptimalTo(text, eccLevel, destination, in options);

        if (options.Version.IsAny && !options.BoostEccLevel)
            return CreateAutomatic(text, eccLevel, destination, options.Utf8Bom, options.EciMode, options.AllowKanji, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);

        return CreateResolvedTo(text, eccLevel, destination, in options);
    }

    /// <summary>
    /// Reports how large the QR code will be, or <c>false</c> when the content does not fit.
    /// </summary>
    /// <remarks>
    /// <c>false</c> means that and only that. Bad arguments still throw.
    /// With a narrowed <see cref="QRCodeGeneratorOptions.Version"/> it means no version in that range holds the content, not that it exceeds version 40. Pass the options you will encode with, since segmentation and ECI can pick different versions and a buffer sized for one can be too small for the other.
    /// <see cref="QRCodeGeneratorOptions.BoostEccLevel"/> makes no difference here, as the boost never changes the version.
    /// </remarks>
    /// <param name="text">The text to size for. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage the QR code should survive.</param>
    /// <param name="size">The size on success, <c>default</c> when the content does not fit.</param>
    /// <param name="options">Encoding, version, quiet zone and segmentation settings.</param>
    /// <returns><c>true</c> when the content fits.</returns>
    /// <exception cref="ArgumentException">Thrown when <see cref="EciMode.Iso8859_1"/> is declared over content that is not Latin-1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for a quiet zone outside 0 to 10,000, or an undefined level, ECI or segmentation.</exception>
    public static bool TryGetRequiredBufferSize(ReadOnlySpan<char> text, QREccLevel eccLevel, out QRCodeCalculatedSize size, in QRCodeGeneratorOptions options = default)
    {
        if (!options.TakesSingleRoute)
            return TryGetRequiredBufferSizePlanned(text, eccLevel, out size, in options);

        size = default;
        ValidateQuietZoneSize(options.QuietZoneSize);
        ValidateEciMode(text, options.EciMode);
        ValidateEccLevel(eccLevel);

        var analysisResult = TextAnalyzer.Analyze(text, options.EciMode, allowKanji: AllowsKanji(in options));
        if (!TryGetVersionInRange(analysisResult.DataLength, analysisResult.EncodingMode, eccLevel, analysisResult.EciMode, options.Utf8Bom, options.Version.Min, options.Version.Max, out var version))
            return false;

        var (totalSize, bufferSize) = CalculateMatrixSize(QRCodeData.SizeFromVersion(version), options.QuietZoneSize);
        size = new QRCodeCalculatedSize(bufferSize, totalSize, version);
        return true;
    }

    /// <summary>Sizing under <see cref="QRSegmentation.Optimal"/>, FNC1, or both: the entry points' validation order, then the version the encode with the same options would use.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryGetRequiredBufferSizePlanned(ReadOnlySpan<char> text, QREccLevel eccLevel, out QRCodeCalculatedSize size, in QRCodeGeneratorOptions options)
    {
        size = default;
        ValidateQuietZoneSize(options.QuietZoneSize);
        ValidateOptimalEntry(options.Segmentation);
        ValidateEciMode(text, options.EciMode);
        ValidateEccLevel(eccLevel);

        var optimal = options.Segmentation != QRSegmentation.Single;
        var analysisResult = options.Fnc1.IsActive
            ? TextAnalyzer.AnalyzeFnc1(text, options.EciMode, AllowsKanji(in options))
            : TextAnalyzer.Analyze(text, options.EciMode, allowKanji: AllowsKanji(in options), planKanji: optimal);
        if (!TryResolveVersion(text, eccLevel, in analysisResult, in options, optimal, out var version))
            return false;

        var (totalSize, bufferSize) = CalculateMatrixSize(QRCodeData.SizeFromVersion(version), options.QuietZoneSize);
        size = new QRCodeCalculatedSize(bufferSize, totalSize, version);
        return true;
    }

    /// <summary>
    /// The version an encode of this text with these options uses, or <c>false</c> when no version of the range holds it: what <see cref="Create(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/> decides before it writes anything, the matrix and its quiet zone left out.
    /// </summary>
    private static bool TryResolveVersion(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, bool optimal, out int version)
    {
        if (optimal && !(options.Utf8Bom && analysis.EciMode == EciMode.Utf8 && analysis.EncodingMode == EncodingMode.Byte))
        {
            // Mirrors the encode path (SelectOptimalVersion + BuildPlanOrFallback),
            // single-mode fallback included, so the version reported here is the
            // version an encode with the same options would use.
            return TryPlanOptimalVersion(text, eccLevel, in analysis, in options, out version);
        }

        return TryGetVersionInRangeFnc1(analysis.DataLength, analysis.EncodingMode, eccLevel, analysis.EciMode, options.Utf8Bom, options.Fnc1.StandardQrHeaderBits, options.Version.Min, options.Version.Max, out version);
    }

    /// <summary>
    /// Encodes text as a Structured Append set: up to sixteen QR codes that a reader reassembles into one message.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The symbol count comes from <see cref="QRCodeGeneratorOptions.Version"/>: the text is split across the fewest symbols whose version stays within the range, so <c>QRVersionRange.AtMost(n)</c> is how to say how large a symbol may be. Every symbol of the set shares one version, and the split is balanced so the fullest symbol is as empty as it can be, rather than filling each symbol and leaving the remainder to the last one.
    /// Text that fits one symbol within the range returns that one symbol, exactly as <see cref="Create(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/> would, with no Structured Append header.
    /// An FNC1 mode in <see cref="QRCodeGeneratorOptions.Fnc1"/> is refused, for text that fits one symbol too, since no reader is known to read FNC1 across a set.
    /// </para>
    /// <para>
    /// The charset is decided once for the whole text and declared in every symbol, and the parity every symbol carries is the XOR of the whole text's bytes in that charset. With <see cref="QRCodeGeneratorOptions.AllowKanji"/>, text that Kanji mode carries (see the class remarks) makes a Kanji set instead: no symbol declares a charset, a chunk is one Kanji segment under <see cref="QRSegmentation.Single"/> or its mix of Kanji and ASCII runs under <see cref="QRSegmentation.Optimal"/>, and the parity is the XOR of the whole text's Shift_JIS bytes. With ASCII in the text the set is a Kanji set only under <see cref="QRSegmentation.Optimal"/>, and only where it needs fewer symbols than the UTF-8 set, or as many at a lower version. <see cref="EciMode.Utf8"/> keeps the UTF-8 set. A byte order mark, when <see cref="QRCodeGeneratorOptions.Utf8Bom"/> asks for one, is written in the first symbol only, and only when that symbol is in Byte mode: the mark heads the byte stream, and a first symbol of digits or alphanumerics has none to head, so the set then carries no mark and the parity counts none. <see cref="QRCodeGeneratorOptions.BoostEccLevel"/> raises the whole set to the level every symbol can take. Splits never fall inside a surrogate pair, nor, in UTF-8, before a U+FEFF: a reader takes one at the head of a symbol for a byte order mark and drops it, which is also what becomes of one at the head of the text, as it does in a single symbol.
    /// Reassembly is described on <see cref="QRStructuredAppend"/>. Each symbol decodes to its own part of the text.
    /// </para>
    /// </remarks>
    /// <param name="text">The text to encode. A <see cref="string"/> converts implicitly, except on the netstandard2.0 asset below C# 14, where <c>text.AsSpan()</c> is needed.</param>
    /// <param name="eccLevel">How much damage each QR code should survive, the same level for every symbol of the set.</param>
    /// <param name="options">Encoding, version, quiet zone and segmentation settings. The version range bounds the size of every symbol.</param>
    /// <returns>The symbols in set order: one when the text fits a single symbol, otherwise two to sixteen.</returns>
    /// <exception cref="ArgumentException">Thrown when the text does not fit sixteen symbols of the largest version in the range, which includes a run of U+FEFF that no symbol holds together with the character ahead of it (no symbol after the first may begin with that character), when the options contradict each other, when they carry an FNC1 mode, or when they declare <see cref="EciMode.Iso8859_1"/> over content that is not Latin-1.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for an undefined level or option value, or a quiet zone outside 0 to 10,000.</exception>
    public static QRCodeData[] CreateStructuredAppend(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options = default)
        => CreateStructuredAppend(text, eccLevel, in options, planTogether: true);

    /// <summary>
    /// <see cref="CreateStructuredAppend(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/> with the choice of planning the symbols of the set together left to the caller. The set is the same either way, which is what <c>StructuredAppendWriterPlanTest</c> holds it to.
    /// </summary>
    internal static QRCodeData[] CreateStructuredAppend(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options, bool planTogether)
    {
        ValidateQuietZoneSize(options.QuietZoneSize);
        if (options.Segmentation != QRSegmentation.Single)
            ValidateOptimalEntry(options.Segmentation);
        ValidateEciMode(text, options.EciMode);
        ValidateEccLevel(eccLevel);
        if (options.Fnc1.IsActive)
            throw new ArgumentException("A Structured Append set cannot carry FNC1: no reader is known to read FNC1 across a set. Write the content as one symbol, or without FNC1.", nameof(options));

        // The charset is decided once, from the whole text: "the bytes of the whole input" has to
        // name one byte sequence, and every symbol then declares it. The analysis is Create's, so a
        // Kanji-eligible text can be a Kanji set: no ECI header in any symbol, and the parity of the
        // text's Shift_JIS bytes (standardqr-encoder.md, "A Kanji-eligible text can be a Kanji set").
        var wholeText = TextAnalyzer.Analyze(text, options.EciMode, allowKanji: AllowsKanji(in options), planKanji: options.Segmentation != QRSegmentation.Single);
        return CreateStructuredAppend(text, eccLevel, in wholeText, in options, planTogether, bytes: false);
    }

    /// <summary>
    /// The rest of <see cref="CreateStructuredAppend(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions, bool)"/> from the whole content's analysis.
    /// With <paramref name="bytes"/> the content is bytes widened one to a char, and every chunk is analyzed the way the whole was, under its charset.
    /// </summary>
    private static QRCodeData[] CreateStructuredAppend(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult wholeText, in QRCodeGeneratorOptions options, bool planTogether, bool bytes)
    {
        Span<int> chunkEnds = stackalloc int[StructuredAppendPlanner.MaxSymbols];
        if (!TryPlanSetOrSymbol(text, eccLevel, in wholeText, in options, chunkEnds, out var count, out var version, out var oneRunPlans, out var kanjiSet))
            throw new ArgumentException(DoesNotFitSetMessage(text, in wholeText, eccLevel, in options), nameof(options));

        if (count == 1)
            return [bytes ? CreateFromBytesAnalysis(text, eccLevel, in wholeText, in options) : Create(text, eccLevel, options)];

        if (kanjiSet)
            return CreateKanjiSet(text, eccLevel, in options, chunkEnds.Slice(0, count), version);

        var charset = wholeText.EciMode;

        // The boost is decided for the set: the level every symbol can take at the shared
        // version. A chunk's cost does not depend on the level, so the set is priced once and
        // each level compares its capacity against the fullest chunk. Only a boost pays for it.
        var level = eccLevel;
        if (options.BoostEccLevel && level < QREccLevel.H)
        {
            var fullest = FullestChunkBits(text, chunkEnds.Slice(0, count), charset, version, options.Segmentation, options.Utf8Bom);
            while (level < QREccLevel.H && fullest <= StructuredAppendPlanner.Capacity(version, level + 1))
                level += 1;
        }

        // One analysis per symbol, taken up front: the mode, the charset it declares and the units
        // its count indicator carries all come from it, and so does which symbols take a plan.
        Span<TextAnalysisResult> analyses = stackalloc TextAnalysisResult[StructuredAppendPlanner.MaxSymbols];
        for (int i = 0, from = 0; i < count; from = chunkEnds[i], i++)
        {
            var chunk = text.Slice(from, chunkEnds[i] - from);
            analyses[i] = bytes ? TextAnalyzer.AnalyzeBytes(chunk, charset) : TextAnalyzer.Analyze(chunk, charset);
        }

        var bomWritten = options.Utf8Bom && charset == EciMode.Utf8 && analyses[0].EncodingMode == EncodingMode.Byte;
        var parity = StructuredAppendPlanner.Parity(text, charset, bomWritten);

        // Every symbol shares the version, so they share the size of the matrix they are
        // written through and the room a plan for the longest of them needs: both are taken
        // once for the set rather than per symbol. Under the planner's word that every plan is
        // one Byte run, only a chunk with no character outside the alphanumeric alphabet is
        // planned, and the stack holds the longest such chunk there can be.
        var coreSize = QRCodeData.SizeFromVersion(version);
        var longestChunk = LongestChunk(chunkEnds.Slice(0, count));
        var symbols = new QRCodeData[count];
        byte[]? rentedWorkBuffer = null;
        ModeSegment[]? rentedPlan = null;
        byte[]? rentedLaneTable = null;
        Span<ModeSegment> plan = options.Segmentation != QRSegmentation.Optimal
            ? default
            : oneRunPlans || longestChunk <= QRSegmentPlanner.MaxStackSegments
                ? stackalloc ModeSegment[QRSegmentPlanner.MaxStackSegments]
                : (rentedPlan = ArrayPool<ModeSegment>.Shared.Rent(longestChunk));
        try
        {
            rentedWorkBuffer = ArrayPool<byte>.Shared.Rent(coreSize * coreSize);
            var workBuffer = rentedWorkBuffer.AsSpan(0, coreSize * coreSize);

            // The lane each symbol was given in the pass that planned it with its neighbours, or -1
            // for one that plans alone or not at all.
            Span<int> laneOf = stackalloc int[StructuredAppendPlanner.MaxSymbols];
            Span<int> laneStarts = stackalloc int[MaxPlanLanes];
            Span<int> laneLengths = stackalloc int[MaxPlanLanes];
            Span<int> laneBits = stackalloc int[MaxPlanLanes];
            Span<int> laneStates = stackalloc int[MaxPlanLanes];
            laneOf.Fill(-1);
            var lanesToWrite = 0;

            var start = 0;
            for (var i = 0; i < count; i++)
            {
#if NET8_0_OR_GREATER
                // The plans of the next symbols, taken together: their programs have nothing to do
                // with each other, so they run side by side, a vector lane each. Only symbols that
                // take a plan get a lane. A lane of digits would be the longest and keep the rest waiting.
                if (lanesToWrite == 0 && planTogether && options.Segmentation == QRSegmentation.Optimal && !oneRunPlans && ModeSegmenter.LanesAccelerated)
                {
                    var lanes = 0;
                    for (int k = i, from = start; k < count && lanes < MaxPlanLanes; from = chunkEnds[k], k++)
                    {
                        if (!TakesPlan(in analyses[k], options.Segmentation, k == 0 && bomWritten, oneRunPlans))
                            continue;
                        laneOf[k] = lanes;
                        laneStarts[lanes] = from;
                        laneLengths[lanes] = chunkEnds[k] - from;
                        lanes++;
                    }

                    if (lanes >= QRSegmentPlanner.MinLaneChunks)
                    {
                        rentedLaneTable ??= ArrayPool<byte>.Shared.Rent(longestChunk * ModeSegmenter.LaneTableBytesPerChar);
                        QRSegmentPlanner.PlanChunks(text, laneStarts.Slice(0, lanes), laneLengths.Slice(0, lanes), charset, version, rentedLaneTable, laneBits, laneStates);
                        lanesToWrite = lanes;
                    }
                    else
                    {
                        // Too few are left to share a pass, here and from every later symbol.
                        laneOf.Slice(i).Fill(-1);
                        planTogether = false;
                    }
                }
#endif
                var lane = laneOf[i];
                if (lane >= 0)
                    lanesToWrite--;
                ReadOnlySpan<byte> laneTable = lane >= 0 ? rentedLaneTable : default;
                var chunk = text.Slice(start, chunkEnds[i] - start);
                symbols[i] = CreateSymbol(chunk, in analyses[i], level, i == 0 && options.Utf8Bom, charset, version, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask, options.Segmentation, oneRunPlans, new QRStructuredAppend(i, count, parity), workBuffer, plan, laneTable, lane, lane >= 0 ? laneBits[lane] : 0, lane >= 0 ? laneStates[lane] : 0);
                start = chunkEnds[i];
            }
        }
        finally
        {
            if (rentedWorkBuffer is not null)
                ArrayPool<byte>.Shared.Return(rentedWorkBuffer, clearArray: false);
            if (rentedPlan is not null)
                ArrayPool<ModeSegment>.Shared.Return(rentedPlan, clearArray: false);
            if (rentedLaneTable is not null)
                ArrayPool<byte>.Shared.Return(rentedLaneTable, clearArray: false);
        }

        return symbols;
    }

    /// <summary>
    /// The split of the text, or a count of one for a text that is not a set. False when neither sixteen symbols nor one hold it.
    /// </summary>
    /// <remarks>
    /// The planner prices every chunk with the set header, so a text it splits or refuses may still be one that a single symbol holds without it, and such a text is not a set.
    /// The planner says which texts that could be, by the measure its search ran on, and of those the question is asked the way <c>Create</c> asks it.
    /// </remarks>
    private static bool TryPlanSetOrSymbol(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult wholeText, in QRCodeGeneratorOptions options, Span<int> chunkEnds, out int count, out int version, out bool oneRunPlans, out bool kanjiSet)
    {
        bool planned, mayBeOneSymbol;
        if (wholeText.EncodingMode == EncodingMode.Kanji || wholeText.KanjiPlannable)
        {
            planned = TryPlanKanjiSetOrUtf8Set(text, eccLevel, in wholeText, in options, chunkEnds, out count, out version, out oneRunPlans, out mayBeOneSymbol, out kanjiSet);
        }
        else
        {
            kanjiSet = false;
            planned = StructuredAppendPlanner.TryPlan(text, eccLevel, wholeText.EciMode, wholeText.EncodingMode, options.Utf8Bom, options.Segmentation, options.Version.Min, options.Version.Max, chunkEnds, out count, out version, out _, out oneRunPlans, out mayBeOneSymbol, allowLanes: true);
        }

        if ((planned && count == 1) || !mayBeOneSymbol)
            return planned;
        if (!TryResolveVersion(text, eccLevel, in wholeText, in options, options.Segmentation != QRSegmentation.Single, out _))
            return planned;

        count = 1;
        kanjiSet = false;
        return true;
    }

    /// <summary>
    /// The set of a Kanji-eligible text: the Kanji set, and for a text with ASCII in it (under Optimal, since under Single it is not one segment a chunk) the UTF-8 set beside it.
    /// The Kanji set is taken unless the UTF-8 set needs fewer symbols, or as many at a version no larger.
    /// </summary>
    /// <remarks>
    /// Text whose every character has a cell is a Kanji set under both segmentations, as <c>Create</c> writes it in Kanji mode under both: character for character 13 bits against 16 or 24 as UTF-8, and no ECI header, so any split of its UTF-8 set is a split of its Kanji set too, and the Kanji set is never larger.
    /// A text with ASCII in it pays a header a run where its characters change kind, so there the UTF-8 set can be the smaller. Comparing the two the way <c>Create</c> compares a plan with the single stream keeps <c>Optimal</c> from growing a set, and leaves the UTF-8 set where the Kanji one is no smaller.
    /// Each set has a floor, the fewest symbols of the largest version its characters at their cheapest rate could fill, and for the Kanji set a run for every stretch of cells and of ASCII (<see cref="StructuredAppendPlanner.CanHoldKanji"/>).
    /// The set with the lower floor is planned first, and the other only where its floor says it could still win: a Kanji set planned only to lose costs a walk of the eight-state program, which is more than the UTF-8 set it loses to.
    /// </remarks>
    private static bool TryPlanKanjiSetOrUtf8Set(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult wholeText, in QRCodeGeneratorOptions options, Span<int> chunkEnds, out int count, out int version, out bool oneRunPlans, out bool mayBeOneSymbol, out bool kanjiSet)
    {
        oneRunPlans = false;
        if (wholeText.EncodingMode == EncodingMode.Kanji)
            return kanjiSet = PlanKanjiSet(text, eccLevel, in options, chunkEnds, out count, out version, out mayBeOneSymbol);

        var kanjiSixths = ModeSegmenter.CheapestSixthsKanji(text, out var utf8Sixths, out var cellRuns, out var asciiRuns);
        var kanjiCheapest = (kanjiSixths + 5) / 6;
        var utf8Cheapest = (utf8Sixths + 5) / 6;
        var stretches = cellRuns + asciiRuns;
        var largest = StructuredAppendPlanner.Capacity(options.Version.Max, eccLevel);
        var kanjiFloor = StructuredAppendPlanner.FewestSymbolsKanji(largest, kanjiCheapest, stretches);
        var utf8Floor = StructuredAppendPlanner.FewestSymbols(largest, utf8Cheapest, EciMode.Utf8);
        Span<int> otherEnds = stackalloc int[StructuredAppendPlanner.MaxSymbols];

        if (kanjiFloor <= utf8Floor)
        {
            var kanjiPlanned = PlanKanjiSet(text, eccLevel, in options, chunkEnds, out count, out version, out mayBeOneSymbol);
            kanjiSet = kanjiPlanned;

            // The UTF-8 set wins with fewer symbols, or as many at a version no larger. Where its floor rules out both it is not planned, and it cannot be one symbol either.
            if (kanjiPlanned && (count == 1 || utf8Floor > count
                || (utf8Floor == count && !StructuredAppendPlanner.CanHold(StructuredAppendPlanner.Capacity(version, eccLevel), count, utf8Cheapest, EciMode.Utf8))))
                return true;

            var utf8Planned = PlanUtf8Set(text, eccLevel, in wholeText, in options, otherEnds, out var utf8Count, out var utf8Version, out var utf8OneRunPlans, out var utf8MayBeOneSymbol);
            mayBeOneSymbol |= utf8MayBeOneSymbol;
            if (!utf8Planned || (kanjiPlanned && (count < utf8Count || (count == utf8Count && version < utf8Version))))
                return kanjiPlanned;

            otherEnds.Slice(0, utf8Count).CopyTo(chunkEnds);
            count = utf8Count;
            version = utf8Version;
            oneRunPlans = utf8OneRunPlans;
            kanjiSet = false;
            return true;
        }
        else
        {
            var utf8Planned = PlanUtf8Set(text, eccLevel, in wholeText, in options, chunkEnds, out count, out version, out oneRunPlans, out mayBeOneSymbol);
            kanjiSet = false;

            // The Kanji set wins with fewer symbols, or as many at a lower version. Where its floor rules out both it is not planned, but it may still be one symbol without the set header, which its floor at one symbol given the header's bits back says.
            if (utf8Planned && (count == 1 || kanjiFloor > count
                || (kanjiFloor == count && (version == options.Version.Min || !StructuredAppendPlanner.CanHoldKanji(StructuredAppendPlanner.Capacity(version - 1, eccLevel), count, kanjiCheapest, stretches)))))
            {
                mayBeOneSymbol |= StructuredAppendPlanner.CanHoldKanji(largest + StructuredAppendPlanner.HeaderBits, 1, kanjiCheapest, stretches);
                return true;
            }

            var kanjiPlanned = PlanKanjiSet(text, eccLevel, in options, otherEnds, out var kanjiCount, out var kanjiVersion, out var kanjiMayBeOneSymbol);
            mayBeOneSymbol |= kanjiMayBeOneSymbol;
            if (!kanjiPlanned || (utf8Planned && (count < kanjiCount || (count == kanjiCount && version <= kanjiVersion))))
                return utf8Planned;

            otherEnds.Slice(0, kanjiCount).CopyTo(chunkEnds);
            count = kanjiCount;
            version = kanjiVersion;
            oneRunPlans = false;
            kanjiSet = true;
            return true;
        }
    }

    private static bool PlanKanjiSet(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options, Span<int> chunkEnds, out int count, out int version, out bool mayBeOneSymbol)
    {
        return StructuredAppendPlanner.TryPlanKanji(text, eccLevel, options.Segmentation, options.Version.Min, options.Version.Max, chunkEnds, out count, out version, out _, out mayBeOneSymbol);
    }

    private static bool PlanUtf8Set(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult wholeText, in QRCodeGeneratorOptions options, Span<int> chunkEnds, out int count, out int version, out bool oneRunPlans, out bool mayBeOneSymbol)
    {
        return StructuredAppendPlanner.TryPlan(text, eccLevel, wholeText.EciMode, wholeText.EncodingMode, options.Utf8Bom, options.Segmentation, options.Version.Min, options.Version.Max, chunkEnds, out count, out version, out _, out oneRunPlans, out mayBeOneSymbol, allowLanes: true);
    }

    /// <summary>
    /// Writes the Kanji set the planner split: every symbol at the shared version, behind the header and with no ECI header, carrying the parity of the whole text's Shift_JIS bytes.
    /// A chunk is one Kanji segment under <see cref="QRSegmentation.Single"/> (every character has a cell) and its Kanji plan under <see cref="QRSegmentation.Optimal"/>, with no UTF-8 fallback, since the set carries one charset.
    /// </summary>
    /// <remarks>The chunks' plans run one by one: Kanji sets take the scalar program, not the lanes (standardqr-encoder.md, "The lanes").</remarks>
    private static QRCodeData[] CreateKanjiSet(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options, ReadOnlySpan<int> chunkEnds, int version)
    {
        var count = chunkEnds.Length;
        var segmentation = options.Segmentation;

        // The boost is decided for the set, from its fullest chunk, as for any set.
        var level = eccLevel;
        if (options.BoostEccLevel && level < QREccLevel.H)
        {
            var fullest = 0;
            for (int i = 0, from = 0; i < count; from = chunkEnds[i], i++)
                fullest = Math.Max(fullest, StructuredAppendPlanner.ChunkBitsKanji(text.Slice(from, chunkEnds[i] - from), version, segmentation));
            while (level < QREccLevel.H && fullest <= StructuredAppendPlanner.Capacity(version, level + 1))
                level += 1;
        }

        var parity = StructuredAppendPlanner.ParityKanji(text);
        var eccInfo = QRCodeConstants.GetEccInfo(version, level);
        var capacity = eccInfo.TotalDataCodewords * 8;
        var maskPattern = options.MaskPattern ?? AutomaticMask;
        var coreSize = QRCodeData.SizeFromVersion(version);
        var longestChunk = LongestChunk(chunkEnds);
        var symbols = new QRCodeData[count];
        byte[]? rentedWorkBuffer = null;
        ModeSegment[]? rentedPlan = null;
        Span<ModeSegment> plan = segmentation != QRSegmentation.Optimal
            ? default
            : longestChunk <= QRSegmentPlanner.MaxStackSegments
                ? stackalloc ModeSegment[QRSegmentPlanner.MaxStackSegments]
                : (rentedPlan = ArrayPool<ModeSegment>.Shared.Rent(longestChunk));
        try
        {
            rentedWorkBuffer = ArrayPool<byte>.Shared.Rent(coreSize * coreSize);
            var workBuffer = rentedWorkBuffer.AsSpan(0, coreSize * coreSize);

            var start = 0;
            for (var i = 0; i < count; i++)
            {
                var chunk = text.Slice(start, chunkEnds[i] - start);
                var header = new QRStructuredAppend(i, count, parity);
                if (segmentation == QRSegmentation.Optimal)
                {
                    if (!QRSegmentPlanner.TryBuildKanjiPlan(chunk, version, level, plan, out var segmentCount, out var planBits) || planBits + StructuredAppendPlanner.HeaderBits > capacity)
                        throw new InvalidOperationException($"A Structured Append chunk of {chunk.Length} characters does not fit version {version} at ECC level {level} after planning.");
                    var planned = new QRConfiguration(version, level, EncodingMode.Kanji, EciMode.Default, false, eccInfo, chunk.Length, header);
                    WriteCoreModulesPlanned(chunk, in planned, default, plan.Slice(0, segmentCount), workBuffer, coreSize, maskPattern);
                }
                else
                {
                    if (StructuredAppendPlanner.ChunkBitsKanji(chunk, version, QRSegmentation.Single) > capacity)
                        throw new InvalidOperationException($"A Structured Append chunk of {chunk.Length} characters does not fit version {version} at ECC level {level} after planning.");
                    var config = new QRConfiguration(version, level, EncodingMode.Kanji, EciMode.Default, false, eccInfo, chunk.Length, header);
                    WriteCoreModules(chunk, in config, workBuffer, coreSize, maskPattern);
                }

                var result = new QRCodeData(version, options.QuietZoneSize);
                result.SetCoreData(workBuffer);
                symbols[i] = result;
                start = chunkEnds[i];
            }
        }
        finally
        {
            if (rentedWorkBuffer is not null)
                ArrayPool<byte>.Shared.Return(rentedWorkBuffer, clearArray: false);
            if (rentedPlan is not null)
                ArrayPool<ModeSegment>.Shared.Return(rentedPlan, clearArray: false);
        }

        return symbols;
    }

    /// <summary>
    /// The refusal of a text sixteen symbols do not hold, advising only what would make them hold it, which is found by planning it that way: each single change that does, or when none does the fewest changes that do together, and of the levels below the highest that does.
    /// Off the hot path, so it may plan the text again, a change that is not open to the caller included, which fails as the text did.
    /// </summary>
    private static string DoesNotFitSetMessage(ReadOnlySpan<char> text, in TextAnalysisResult analysis, QREccLevel eccLevel, in QRCodeGeneratorOptions options)
    {
        const int Widen = 1, Lower = 2, Plan = 4;
        var message = $"Content does not fit {StructuredAppendPlanner.MaxSymbols} Structured Append symbols of version {options.Version.Max} at ECC level {eccLevel} " +
            $"(mode: {analysis.EncodingMode}, ECI: {analysis.EciMode.Describe()}, {analysis.DataLength} data units).";

        // Marks are refused however short the text is, which the size of the set does not explain: a run no symbol holds
        // with the character ahead of it, or cuts kept off them until sixteen symbols are not enough, which the same text
        // with an ordinary character of the same width in their place shows.
        if (StructuredAppendPlanner.HoldsMarkRunNoSymbolHolds(text, analysis.EciMode, options.Version.Max, eccLevel, options.Utf8Bom))
            message += " The text holds a run of U+FEFF that no symbol holds together with the character ahead of it, and no symbol after the first may begin with that character.";
        // The stand-in is as wide as the mark, so a text past what any split holds is past it with the marks replaced too,
        // and is not copied to be told so.
        else if (analysis.EciMode == EciMode.Utf8 && text.Length > 1 && text.Slice(1).IndexOf(ModeSegmenter.ByteOrderMark) >= 0
            && StructuredAppendPlanner.CanHold(StructuredAppendPlanner.Capacity(options.Version.Max, eccLevel), StructuredAppendPlanner.MaxSymbols, StructuredAppendPlanner.CheapestPayloadBits(text, analysis.EciMode), analysis.EciMode)
            && FitsSet(WithoutMarks(text), in analysis, in options, eccLevel, options.Segmentation, options.Version.Max))
            message += " The text holds U+FEFF, which no symbol after the first may begin with; with those characters replaced it would fit.";

        // Single changes are alternatives. A larger set is advice only when no smaller one is.
        var advice = "";
        ReadOnlySpan<int> changes = [Widen, Lower, Plan, Widen | Lower, Widen | Plan, Lower | Plan, Widen | Lower | Plan];
        for (var i = 0; i < changes.Length && (i < 3 || advice.Length == 0); i++)
        {
            var change = changes[i];
            if ((change & Plan) != 0 && options.Segmentation == QRSegmentation.Optimal)
                continue; // the plan is in use already, so this change is one of the others
            var maxVersion = (change & Widen) != 0 ? QRVersionRange.MaxVersion : options.Version.Max;
            var segmentation = (change & Plan) != 0 ? QRSegmentation.Optimal : options.Segmentation;
            var level = eccLevel;
            var fits = false;
            if ((change & Lower) == 0)
                fits = FitsSet(text, in analysis, in options, level, segmentation, maxVersion);
            else
                while (!fits && level > QREccLevel.L)
                    fits = FitsSet(text, in analysis, in options, --level, segmentation, maxVersion);

            if (fits)
                advice = advice.Length == 0 ? Described(change, level, i < 3 ? "" : " and ") : advice + "|" + Described(change, level, "");
        }

        if (advice.Length == 0)
            return message;

        // "a", "a or b", "a, b or c".
        var last = advice.LastIndexOf('|');
        if (last >= 0)
            advice = advice.Substring(0, last).Replace("|", ", ") + " or " + advice.Substring(last + 1);
        return message + " " + char.ToUpperInvariant(advice[0]) + advice.Substring(1) + ".";

        static string Described(int change, QREccLevel level, string and)
        {
            var text = (change & Widen) != 0 ? "widen the version range" : "";
            if ((change & Lower) != 0)
                text += (text.Length == 0 ? "" : (change & Plan) != 0 ? ", " : and) + $"lower the ECC level to {level}";
            if ((change & Plan) != 0)
                text += (text.Length == 0 ? "" : and) + "use QRSegmentation.Optimal";
            return text;
        }
    }

    /// <summary>The text with every U+FEFF past the first character replaced by a character of the same width in every charset that has the mark.</summary>
    private static string WithoutMarks(ReadOnlySpan<char> text)
    {
        var chars = text.ToArray();
        for (var i = 1; i < chars.Length; i++)
        {
            if (chars[i] == ModeSegmenter.ByteOrderMark)
                chars[i] = '\u3042';
        }
        return new string(chars);
    }

    /// <summary>Whether the text would be encoded with these changes made, as a set or as the one symbol, which is what the caller would get.</summary>
    private static bool FitsSet(ReadOnlySpan<char> text, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, QREccLevel eccLevel, QRSegmentation segmentation, int maxVersion)
    {
        Span<int> ends = stackalloc int[StructuredAppendPlanner.MaxSymbols];
        var changed = options with { Version = new QRVersionRange(options.Version.Min, maxVersion), Segmentation = segmentation };

        // The segmentation decides whether a text with ASCII in it may be a Kanji set, so a change of it is planned from the analysis it would get.
        // Without Kanji the analysis does not depend on it, and bytes have their own.
        var changedAnalysis = segmentation == options.Segmentation || !AllowsKanji(in options)
            ? analysis
            : TextAnalyzer.Analyze(text, options.EciMode, allowKanji: AllowsKanji(in options), planKanji: segmentation != QRSegmentation.Single);
        return TryPlanSetOrSymbol(text, eccLevel, in changedAnalysis, in changed, ends, out _, out _, out _, out _);
    }

    /// <summary>The cost of the chunk that needs the most bits, which is what decides whether a level holds the whole set.</summary>
    private static int FullestChunkBits(ReadOnlySpan<char> text, ReadOnlySpan<int> chunkEnds, EciMode charset, int version, QRSegmentation segmentation, bool utf8Bom)
    {
        var fullest = 0;
        var start = 0;
        for (var i = 0; i < chunkEnds.Length; i++)
        {
            var bits = StructuredAppendPlanner.ChunkBits(text.Slice(start, chunkEnds[i] - start), charset, version, segmentation, utf8Bom && i == 0);
            if (bits > fullest)
                fullest = bits;
            start = chunkEnds[i];
        }
        return fullest;
    }

    private static int LongestChunk(ReadOnlySpan<int> chunkEnds)
    {
        var longest = 0;
        var start = 0;
        for (var i = 0; i < chunkEnds.Length; i++)
        {
            if (chunkEnds[i] - start > longest)
                longest = chunkEnds[i] - start;
            start = chunkEnds[i];
        }
        return longest;
    }

    /// <summary>
    /// Whether a symbol of a set is written from a plan of its own: under <see cref="QRSegmentation.Optimal"/>, with no byte order mark ahead of its stream, in a mode a plan can beat.
    /// Byte content whose plan the planner settled as one Byte run is planned already. That plan is its single-mode stream.
    /// </summary>
    private static bool TakesPlan(in TextAnalysisResult analysis, QRSegmentation segmentation, bool bomApplies, bool oneRunPlans)
        => segmentation == QRSegmentation.Optimal && !bomApplies && QRSegmentPlanner.CanPlanBeatSingleMode(analysis.EncodingMode)
            && !(oneRunPlans && analysis.EncodingMode == EncodingMode.Byte);

    /// <summary>
    /// One symbol of a Structured Append set at a version the planner already fitted: the header first, then the same stream <see cref="Create(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/> would write for the chunk alone.
    /// <paramref name="laneTable"/> is not empty when the set planned this chunk together with its neighbours, as lane <paramref name="lane"/>, at <paramref name="laneBits"/> ending in <paramref name="laneState"/>.
    /// </summary>
    private static QRCodeData CreateSymbol(ReadOnlySpan<char> chunk, in TextAnalysisResult analysis, QREccLevel eccLevel, bool utf8Bom, EciMode charset, int version, int quietZoneSize, int maskPattern, QRSegmentation segmentation, bool oneRunPlans, in QRStructuredAppend header, Span<byte> workBuffer, Span<ModeSegment> plan, ReadOnlySpan<byte> laneTable, int lane, int laneBits, int laneState)
    {
        var bomApplies = utf8Bom && charset == EciMode.Utf8 && analysis.EncodingMode == EncodingMode.Byte;
        var eccInfo = QRCodeConstants.GetEccInfo(version, eccLevel);
        var capacity = eccInfo.TotalDataCodewords * 8;

        var result = new QRCodeData(version, quietZoneSize);
        var coreSize = result.GetCoreSize();
        if (TakesPlan(in analysis, segmentation, bomApplies, oneRunPlans))
        {
            int segmentCount, planBits;
#if NET8_0_OR_GREATER
            var built = laneTable.IsEmpty
                ? QRSegmentPlanner.TryBuildPlan(chunk, charset, version, eccLevel, plan, out segmentCount, out planBits)
                : QRSegmentPlanner.TryBuildPlanFromLane(chunk, charset, version, eccLevel, laneTable, lane, laneState, laneBits, plan, out segmentCount, out planBits);
#else
            var built = QRSegmentPlanner.TryBuildPlan(chunk, charset, version, eccLevel, plan, out segmentCount, out planBits);
#endif
            if (built && planBits + charset.GetStandardQrHeaderBits() + StructuredAppendPlanner.HeaderBits <= capacity)
            {
                var planned = new QRConfiguration(version, eccLevel, analysis.EncodingMode, charset, false, eccInfo, analysis.DataLength, header);
                WriteCoreModulesPlanned(chunk, in planned, default, plan.Slice(0, segmentCount), workBuffer, coreSize, maskPattern);
                result.SetCoreData(workBuffer);
                return result;
            }
        }

        // The planner fitted this chunk by its single-mode cost: every plan it prices a chunk by is
        // one the builder accepts.
        if (StructuredAppendPlanner.SingleModeChunkBits(in analysis, charset, version, bomApplies) > capacity)
            throw new InvalidOperationException($"A Structured Append chunk of {chunk.Length} characters does not fit version {version} at ECC level {eccLevel} after planning.");

        // The byte order mark is three more Byte-mode units, as it is for a single symbol.
        var config = new QRConfiguration(version, eccLevel, analysis.EncodingMode, analysis.EciMode, utf8Bom, eccInfo, analysis.DataLength + (bomApplies ? 3 : 0), header);
        WriteCoreModules(chunk, in config, workBuffer, coreSize, maskPattern);
        result.SetCoreData(workBuffer);
        return result;
    }

    private static string DoesNotFitMessage(QRVersionRange range, QREccLevel eccLevel, in TextAnalysisResult analysis, int fnc1HeaderBits = 0)
        => $"Content does not fit {(range.IsExact ? $"a version {range.Min}" : $"any version in {range}")} QR code at ECC level {eccLevel} " +
           $"(mode: {analysis.EncodingMode}, ECI: {analysis.EciMode.Describe()}, {(fnc1HeaderBits > 0 ? $"FNC1: {fnc1HeaderBits} bits, " : "")}{analysis.DataLength} data units). " +
           $"Widen the version range, lower the ECC level, or leave it at QRVersionRange.Any for automatic selection.";

    /// <summary>
    /// A narrowed <see cref="QRCodeGeneratorOptions.Version"/> or a boost: the symbol is written from the analysis that resolved its version and level.
    /// Kept off the entry point, like <see cref="CreateOptimal(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/>, so the automatic single-mode path keeps its frame.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static QRCodeData CreateResolved(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options)
    {
        var config = ResolveConfiguration(text, eccLevel, in options);
        return CreateCore(text, in config, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);
    }

    /// <summary><see cref="CreateResolved"/> into <paramref name="destination"/>.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CreateResolvedTo(ReadOnlySpan<char> text, QREccLevel eccLevel, Span<byte> destination, in QRCodeGeneratorOptions options)
    {
        var config = ResolveConfiguration(text, eccLevel, in options);
        return CreateCore(text, in config, destination, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);
    }

    /// <summary>
    /// Validates the arguments, analyzes the text once, and resolves the version and level from that analysis into the configuration the symbol is written from.
    /// </summary>
    /// <remarks>
    /// The analysis is the one the automatic single-mode path makes in <see cref="PrepareConfiguration(ReadOnlySpan{char}, QREccLevel, bool, EciMode, bool)"/>: Kanji only where no byte order mark asks for UTF-8 (<see cref="AllowsKanji"/>), and no Kanji planning.
    /// </remarks>
    private static QRConfiguration ResolveConfiguration(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options)
    {
        ValidateQuietZoneSize(options.QuietZoneSize);
        ValidateEciMode(text, options.EciMode);
        ValidateEccLevel(eccLevel);

        var analysisResult = TextAnalyzer.Analyze(text, options.EciMode, allowKanji: AllowsKanji(in options));
        var (version, resolvedEcc) = ResolveVersionAndEcc(in analysisResult, eccLevel, in options);
        return PrepareConfiguration(in analysisResult, resolvedEcc, options.Utf8Bom, version);
    }

    /// <summary>
    /// The smallest version in the range that holds the analyzed content, and the error correction level after an optional boost.
    /// Over an unconstrained range the scan is the automatic one, so the version and the overflow exception are the automatic path's.
    /// </summary>
    /// <remarks>
    /// The boost never changes the version: the version is chosen for the requested (minimum) level first, then the level is raised while the next one still fits that version.
    /// Content that fits no version keeps the exact exception of the boost-free path, unconstrained overflow included, so turning boost on cannot reclassify an error.
    /// </remarks>
    private static (int Version, QREccLevel EccLevel) ResolveVersionAndEcc(in TextAnalysisResult analysisResult, QREccLevel eccLevel, in QRCodeGeneratorOptions options)
    {
        if (!TryGetVersionInRange(analysisResult.DataLength, analysisResult.EncodingMode, eccLevel, analysisResult.EciMode, options.Utf8Bom, options.Version.Min, options.Version.Max, out var version))
        {
            if (options.Version.IsAny)
                throw ContentTooLong(analysisResult.DataLength, analysisResult.EncodingMode, eccLevel, analysisResult.EciMode, options.Utf8Bom);
            throw new ArgumentException(DoesNotFitMessage(options.Version, eccLevel, analysisResult), nameof(options));
        }

        while (options.BoostEccLevel && eccLevel < QREccLevel.H
            && FitsVersion(analysisResult.DataLength, analysisResult.EncodingMode, eccLevel + 1, analysisResult.EciMode, options.Utf8Bom, version))
        {
            eccLevel += 1;
        }

        return (version, eccLevel);
    }

    private static void ValidateQuietZoneSize(int quietZoneSize)
    {
        // The bound Micro QR and rMQR use. The largest side squared stays below int.MaxValue.
        if (quietZoneSize < 0 || quietZoneSize > 10_000)
            throw new ArgumentOutOfRangeException(nameof(quietZoneSize), $"Quiet zone size must be 0-10000, got {quietZoneSize}");
    }

    private static void ValidateEciMode(ReadOnlySpan<char> text, EciMode eciMode)
    {
        // An undefined value would otherwise reach the header of Numeric or Alphanumeric text as written
        if (eciMode is not (EciMode.Default or EciMode.Iso8859_1 or EciMode.Utf8))
            throw new ArgumentOutOfRangeException(nameof(eciMode), $"Unsupported ECI mode for QR: {eciMode}");
        // Written anyway, such text would read back as another text.
        if (eciMode == EciMode.Iso8859_1 && !CharacterSets.IsValidISO88591(text))
            throw new ArgumentException("The content contains characters that cannot be represented by ISO-8859-1. Use EciMode.Utf8 or EciMode.Default.", nameof(eciMode));
    }

    private static void ValidateEccLevel(QREccLevel eccLevel)
    {
        if ((uint)eccLevel > (uint)QREccLevel.H)
            throw new ArgumentOutOfRangeException(nameof(eccLevel), $"Invalid QR ECC level: {eccLevel}");
    }

    /// <summary>
    /// The matrix side length (core + quiet zone) and the byte-per-module buffer size, for a quiet zone <see cref="ValidateQuietZoneSize"/> accepted.
    /// </summary>
    private static (int TotalSize, int BufferSize) CalculateMatrixSize(int coreSize, int quietZoneSize)
    {
        var totalSize = coreSize + 2 * quietZoneSize;
        return (totalSize, totalSize * totalSize);
    }

    /// <summary>
    /// Prepares QR configuration by determining encoding, ECI mode, and version.
    /// </summary>
    /// <param name="text">The text to encode.</param>
    /// <param name="eccLevel">How much damage the QR code can survive.</param>
    /// <param name="utf8BOM">Whether a UTF-8 byte order mark precedes the content. It costs three bytes of capacity, and only in Byte mode with UTF-8 ECI.</param>
    /// <param name="eciMode">The character encoding to declare, or <see cref="EciMode.Default"/> to choose one from the text.</param>
    /// <param name="allowKanji">Whether the caller asked for Kanji mode (<see cref="QRCodeGeneratorOptions.AllowKanji"/>). A byte order mark overrides it.</param>
    /// <returns>The smallest version that holds the text, and the encoding mode, ECI mode and error correction layout to encode with.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static QRConfiguration PrepareConfiguration(ReadOnlySpan<char> text, QREccLevel eccLevel, bool utf8BOM, EciMode eciMode, bool allowKanji)
    {
        var analysisResult = TextAnalyzer.Analyze(text, eciMode, allowKanji: allowKanji && !utf8BOM);
        var version = GetVersion(analysisResult.DataLength, analysisResult.EncodingMode, eccLevel, analysisResult.EciMode, utf8BOM);
        return PrepareConfiguration(in analysisResult, eccLevel, utf8BOM, version);
    }

    /// <summary>
    /// The configuration that writes an analyzed text's single-mode stream at a version already chosen.
    /// </summary>
    /// <remarks>
    /// Only the analysis's mode, charset and length are read, so a mixed-mode analysis serves too: it differs from the single-mode one only in <see cref="TextAnalysisResult.KanjiPlannable"/>.
    /// </remarks>
    /// <param name="analysisResult">The text's analysis, made with Kanji allowed only where <paramref name="utf8BOM"/> is off.</param>
    /// <param name="eccLevel">The level to write, after any boost.</param>
    /// <param name="utf8BOM">Whether a UTF-8 byte order mark precedes the content. It costs three bytes of capacity, and only in Byte mode with UTF-8 ECI.</param>
    /// <param name="version">The version to write (1 to 40), one the stream fits: every caller has it from a fit, so it is not checked again.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static QRConfiguration PrepareConfiguration(in TextAnalysisResult analysisResult, QREccLevel eccLevel, bool utf8BOM, int version)
    {
        Debug.Assert(FitsVersion(analysisResult.DataLength, analysisResult.EncodingMode, eccLevel, analysisResult.EciMode, utf8BOM, version), "The version comes from a fit.");

        var eccInfo = QRCodeConstants.GetEccInfo(version, eccLevel);

        // UTF-8 BOM bytes ([0xEF, 0xBB, 0xBF]) are written into the Byte-mode data stream,
        // so the character count indicator must include them (ISO/IEC 18004 7.4.5)
        var dataLength = analysisResult.DataLength;
        if (utf8BOM && analysisResult.EncodingMode == EncodingMode.Byte && analysisResult.EciMode == EciMode.Utf8)
        {
            dataLength += 3;
        }

        return new QRConfiguration(version, eccLevel, analysisResult.EncodingMode, analysisResult.EciMode, utf8BOM, eccInfo, dataLength);
    }

    /// <summary>
    /// Encodes the input text into a binary format and writes it to the provided buffer.
    /// </summary>
    /// <param name="text"></param>
    /// <param name="config"></param>
    /// <param name="buffer">Output buffer for encoded data.</param>
    /// <returns>Number of bytes written to the buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int EncodeData(ReadOnlySpan<char> text, in QRConfiguration config, Span<byte> buffer)
    {
        var encoder = new QRBinaryEncoder(buffer);

        if (!config.StructuredAppend.IsEmpty)
            encoder.WriteStructuredAppend(config.StructuredAppend);
        encoder.WriteMode(config.Encoding, config.EciMode);
        encoder.WriteCharacterCount(config.DataLength, config.Encoding.GetCountIndicatorLength(config.Version));
        encoder.WriteData(text, config.Encoding, config.EciMode, config.Utf8Bom);
        encoder.WritePadding(config.EccInfo.TotalDataCodewords * 8);

        return encoder.ByteCount;
    }

    /// <summary>
    /// Calculates Reed-Solomon error correction codewords and writes them to the provided ECC buffer.
    /// </summary>
    /// <param name="encodedBytes">The byte representing the encoded QR code data.</param>
    /// <param name="eccInfo">Error correction information for the QR code version and ECC level.</param>
    /// <param name="eccBuffer">Output buffer for ECC codewords <c>(eccInfo.BlocksInGroup1 + eccInfo.BlocksInGroup2) * eccInfo.ECCPerBlock</c> bytes.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CalculateErrorCorrection(ReadOnlySpan<byte> encodedBytes, in ECCInfo eccInfo, Span<byte> eccBuffer)
        => EccBinaryEncoder.CalculateECCBlocks(encodedBytes, eccBuffer, eccInfo);

    /// <summary>
    /// Interleaves data and error correction codewords according to QR code specification.
    /// </summary>
    /// <param name="dataBuffer">The buffer containing encoded data codewords</param>
    /// <param name="eccBuffer">The buffer containing error correction codewords</param>
    /// <param name="eccInfo">Error correction information for the QR code version and ECC level</param>
    /// <param name="version">The QR code version (1-40)</param>
    /// <param name="output">Output buffer to write interleaved codewords</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void InterleaveCodewords(ReadOnlySpan<byte> dataBuffer, ReadOnlySpan<byte> eccBuffer, in ECCInfo eccInfo, int version, Span<byte> output)
    {
        BinaryInterleaver.InterleaveCodewords(dataBuffer, eccBuffer, output, eccInfo);
    }

    /// <summary>
    /// Writes the QR code matrix (as a 1D byte array) into the provided buffer by placing patterns, data, applying mask, and adding format/version information.
    /// </summary>
    /// <param name="buffer">The buffer to write the QR code matrix into.</param>
    /// <param name="size">The size of the QR code matrix (number of modules per side).</param>
    /// <param name="version">The QR code version (1-40) to generate.</param>
    /// <param name="interleavedData">The encoded and interleaved data bytes to be placed in the QR code.</param>
    /// <param name="eccLevel">The error correction level to use for the QR code.</param>
    /// <param name="maskPattern">Pinned mask pattern (0-7), or <see cref="AutomaticMask"/> for penalty-scored selection.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteQRMatrix(Span<byte> buffer, int size, int version, ReadOnlySpan<byte> interleavedData, QREccLevel eccLevel, int maskPattern)
    {
        // With AVX2, from version 12, automatic selection takes the interleaved stream into its own bit planes and writes every module, the version information included and the format modules light.
        // Otherwise the template copy paints every function module and zeros the rest, and the data placement writes only the stream bits.
        int maskVersion;
        if (maskPattern != AutomaticMask || !ModulePlacer.TryMaskCodeFromStream(buffer, version, interleavedData, eccLevel, out maskVersion))
        {
            var layout = ModulePlacer.GetLayout(version);
            layout.Template.AsSpan().CopyTo(buffer);

            ModulePlacer.PlaceDataWords(buffer, layout, interleavedData);

            if (maskPattern != AutomaticMask)
            {
                ModulePlacer.ApplyMaskPattern(buffer, size, layout.BlockedMask, maskPattern);
                maskVersion = maskPattern;
            }
            else
            {
                maskVersion = ModulePlacer.MaskCode(buffer, size, version, layout.BlockedMask, eccLevel);
            }

            if (version >= 7)
            {
                var versionBits = QRCodeConstants.GetVersionBits(version);
                ModulePlacer.PlaceVersion(buffer, size, versionBits);
            }
        }
        var formatBit = QRCodeConstants.GetFormatBits(eccLevel, maskVersion);
        ModulePlacer.PlaceFormat(buffer, size, formatBit);
    }

    /// <summary>
    /// Places all function patterns (finder, separators, alignment, timing, dark module) into <paramref name="buffer"/> and builds the blocked-module bitmask covering them plus the reserved format/version areas.
    /// </summary>
    /// <remarks>
    /// Fast path: copies the version's cached template and bitmask (<see cref="ModulePlacer.GetLayout"/>), which are built once by <see cref="PlaceFunctionModulesReference"/>.
    /// The same tables serve the encoder (WriteQRMatrix) and the decoder (QRMatrixDecoder reads the cached bitmask), so both sides always agree on the exact blocked region layout.
    /// The template covers the whole core, so <paramref name="buffer"/> need not be zeroed. The data modules are written as 0.
    /// </remarks>
    /// <param name="buffer">Core matrix buffer (size × size bytes) to place patterns into.</param>
    /// <param name="size">Matrix size in modules (no quiet zone).</param>
    /// <param name="version">QR code version (1-40).</param>
    /// <param name="blockedMask">Output bitmask buffer of at least (size*size+7)/8 bytes, overwritten with the version's cached blocked-module mask.</param>

    internal static void PlaceFunctionModules(Span<byte> buffer, int size, int version, Span<byte> blockedMask)
    {
        var layout = ModulePlacer.GetLayout(version);
        if (size != layout.Size)
            throw new ArgumentException($"size {size} does not match version {version} ({layout.Size} modules)", nameof(size));
        layout.Template.AsSpan().CopyTo(buffer);
        layout.BlockedMask.AsSpan().CopyTo(blockedMask);
    }

    /// <summary>
    /// Reference (per-module) function-pattern placement: the source of truth that builds the cached tables and that the parity tests hold the fast path to.
    /// </summary>
    internal static void PlaceFunctionModulesReference(Span<byte> buffer, int size, int version, Span<byte> blockedMask)
    {
        // Versions 1-16 take their rectangles on the stack. Larger versions rent.
        const int StackAllocThreshold = 16;
        const int StackAllocSize = 40; // Sufficient for version 16 (33 rectangles needed)

        Rectangle[]? rentedBlockedModules = null;

        try
        {
            var blockedModulesSize = CalculateBlockedModulesSize(version);
            Span<Rectangle> blockedModulesBuffer = version > StackAllocThreshold
                ? (rentedBlockedModules = ArrayPool<Rectangle>.Shared.Rent(blockedModulesSize)).AsSpan(0, blockedModulesSize)
                : stackalloc Rectangle[StackAllocSize];
            blockedModulesBuffer.Clear();
            var blockedCount = 0;

            var alignmentPatternLocations = GetAlignmentPatternPositions(version);
            ModulePlacer.PlaceFinderPatterns(buffer, size, blockedModulesBuffer, ref blockedCount);
            ModulePlacer.ReserveSeparatorAreas(size, blockedModulesBuffer, ref blockedCount);
            ModulePlacer.PlaceAlignmentPatterns(buffer, size, alignmentPatternLocations, blockedModulesBuffer, ref blockedCount);
            ModulePlacer.PlaceTimingPatterns(buffer, size, blockedModulesBuffer, ref blockedCount);
            ModulePlacer.PlaceDarkModule(buffer, size, version, blockedModulesBuffer, ref blockedCount);
            ModulePlacer.ReserveVersionAreas(size, version, blockedModulesBuffer, ref blockedCount);

            blockedMask.Clear();
            BuildBlockedMask(blockedMask, size, blockedModulesBuffer.Slice(0, blockedCount));
        }
        finally
        {
            if (rentedBlockedModules is not null)
                ArrayPool<Rectangle>.Shared.Return(rentedBlockedModules, clearArray: false);
        }
    }

    /// <summary>
    /// Builds a bitmask from blocked module rectangles for O(1) lookup.
    /// Each bit in the mask represents whether a module is blocked (1) or free (0).
    /// </summary>
    /// <param name="mask">Output bitmask buffer</param>
    /// <param name="size">The size of the QR code matrix</param>
    /// <param name="blockedModules">List of rectangular areas</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void BuildBlockedMask(Span<byte> mask, int size, ReadOnlySpan<Rectangle> blockedModules)
    {
        foreach (var rect in blockedModules)
        {
            for (var y = rect.Y; y < rect.Y + rect.Height; y++)
            {
                var rowOffset = y * size;
                for (var x = rect.X; x < rect.X + rect.Width; x++)
                {
                    var bitIndex = rowOffset + x;
                    mask[bitIndex >> 3] |= (byte)(1 << (bitIndex & 7));
                }
            }
        }
    }

    /// <summary>
    /// Retrieves alignment pattern positions for the specified version.
    /// </summary>
    /// <param name="version">The QR code version for which to retrieve alignment pattern positions.</param>
    /// <returns>A list of alignment pattern positions as points for the specified QR code version.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static List<Point> GetAlignmentPatternPositions(int version)
    {
        var table = QRCodeConstants.AlignmentPatternTable;
        for (var i = 0; i < table.Count; i++)
        {
            var item = table[i];
            if (item.Version == version)
                return item.PatternPositions;
        }

        throw new InvalidOperationException($"Alignment pattern positions not found for version {version}");
    }

    /// <summary>
    /// The length in bits of the padded data stream of a version at an ECC level, which is its data capacity. Sizes the data buffer.
    /// </summary>
    /// <param name="version">QR code version (1-40).</param>
    /// <param name="eccLevel">Error correction level.</param>
    /// <param name="encoding">Encoding mode (Numeric, Alphanumeric, Byte, Kanji). The capacity does not depend on it.</param>
    /// <returns>The data capacity in bits.</returns>
    internal static int CalculateMaxBitStringLength(int version, QREccLevel eccLevel, EncodingMode encoding)
    {
        if (version is < 1 or > 40)
            throw new ArgumentOutOfRangeException(nameof(version), $"Version must be 1-40, but was {version}");

        // QR codes are always padded to full capacity with 0xEC/0x11 bytes
        // So the final bit string length = data capacity in bits
        // ECCInfo contains the actual byte capacity (TotalDataCodewords)
        var eccInfo = QRCodeConstants.GetEccInfo(version, eccLevel);
        return eccInfo.TotalDataCodewords * 8; // Convert bytes to bits
    }

    /// <summary>
    /// Calculates the number of blocked modules (reserved areas) for the given version.
    /// </summary>
    /// <param name="version">The QR code version (1-40)</param>
    /// <returns>The number of <see cref="Rectangle"/> elements needed to store all blocked module areas.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CalculateBlockedModulesSize(int version)
    {
        // One rectangle a reserved area: 3 finder patterns, 6 separator strips, 2 timing patterns and the
        // dark module make 12. The format information takes 6 and the version information, from version 7,
        // 2 more. The rest are the alignment patterns.
        const int basePatterns = 12;
        var formatVersionAreas = version >= 7 ? 8 : 6;
        var alignmentPatternCount = CalculateAlignmentPatternCount(version);
        return basePatterns + formatVersionAreas + alignmentPatternCount;
    }

    /// <summary>
    /// The number of alignment patterns a version places, which sizes the buffer of blocked rectangles.
    /// </summary>
    /// <param name="version">The QR code version (1-40)</param>
    /// <returns>The number of alignment patterns the version places.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CalculateAlignmentPatternCount(int version)
    {
        // Version 1 has no alignment pattern. From version 2 the list holds every grid point, and the
        // three under the finder patterns are never placed.
        if (version == 1) return 0;
        return GetAlignmentPatternPositions(version).Count - 3;
    }

    /// <summary>
    /// Determines the minimum QR code version required for given data length.
    /// Searches capacity table for smallest version that can hold the data.
    /// </summary>
    /// <param name="length">Data length (in characters or bytes).</param>
    /// <param name="encoding">Encoding mode being used.</param>
    /// <param name="eccLevel">Error correction level.</param>
    /// <param name="eciMode">The character encoding declared in the QR code. Anything other than Default adds a header of 12 bits, or up to 28 for bytes under an assignment, leaving less room for the content.</param>
    /// <param name="utf8BOM">Whether a UTF-8 byte order mark precedes the content. It costs three bytes of capacity, and only in Byte mode with UTF-8 ECI.</param>
    /// <returns>Version number (1-40).</returns>
    private static int GetVersion(int length, EncodingMode encoding, QREccLevel eccLevel, EciMode eciMode, bool utf8BOM)
    {
        if (TryGetVersion(length, encoding, eccLevel, eciMode, utf8BOM, out var version))
            return version;

        throw ContentTooLong(length, encoding, eccLevel, eciMode, utf8BOM);
    }

    /// <summary>
    /// Content that fits no version when no option narrowed the versions. No argument is wrong, so the error names no parameter.
    /// </summary>
    internal static ArgumentException ContentTooLong(int length, EncodingMode encoding, QREccLevel eccLevel, EciMode eciMode, bool utf8BOM, int fnc1HeaderBits = 0)
    {
        // Failure path only: the longest content version 40 holds, by bisection over the fit the encode used. The fit is monotone in the length.
        var max = 0;
        var high = length;
        while (max < high)
        {
            // Rounded up without adding to the difference, which is int.MaxValue for a saturated length
            var mid = max + 1 + (high - max - 1) / 2;
            if (TryGetVersionInRangeFnc1(mid, encoding, eccLevel, eciMode, utf8BOM, fnc1HeaderBits, QRVersionRange.MaxVersion, QRVersionRange.MaxVersion, out _))
                max = mid;
            else
                high = mid - 1;
        }

        return new ArgumentException(
            $"Content is too long for QR code: {length} data units in {encoding} mode (ECI: {eciMode.Describe()}{(fnc1HeaderBits > 0 ? $", FNC1: {fnc1HeaderBits} bits" : "")}), " +
            $"but ECC level {eccLevel} fits at most {max} (version 40). " +
            "Shorten the content, lower the ECC level, or split it across symbols with CreateStructuredAppend.");
    }

    /// <summary>
    /// <see cref="GetVersion"/> without the throw. <c>false</c> means no version holds the content at this ECC level.
    /// </summary>
    /// <remarks>
    /// Calculates required bits including:
    /// - ECI header (0 bits, or 12 to 28 bits)
    /// - Mode indicator (4 bits)
    /// - Character count indicator (8-16 bits, version-dependent)
    /// - Data (variable)
    /// </remarks>
    internal static bool TryGetVersion(int length, EncodingMode encoding, QREccLevel eccLevel, EciMode eciMode, bool utf8BOM, out int selectedVersion)
        => TryGetVersionInRange(length, encoding, eccLevel, eciMode, utf8BOM, QRVersionRange.MinVersion, QRVersionRange.MaxVersion, out selectedVersion);

    /// <summary>
    /// Whether the content fits the given version at this ECC level.
    /// Exposed for the monotonicity check the version range relies on being able to state.
    /// </summary>
    internal static bool FitsVersion(int length, EncodingMode encoding, QREccLevel eccLevel, EciMode eciMode, bool utf8BOM, int version)
        => TryGetVersionInRange(length, encoding, eccLevel, eciMode, utf8BOM, version, version, out _);

    /// <summary>
    /// <see cref="TryGetVersion"/> restricted to <paramref name="minVersion"/> through <paramref name="maxVersion"/>: the smallest version in that window that holds the content, or <c>false</c> when none does.
    /// </summary>
    /// <remarks>
    /// Scanning the window rather than comparing against the overall minimum keeps this correct without depending on the fit predicate being monotone in the version.
    /// It is monotone in practice (the capacity growth between adjacent versions dwarfs the character count indicator widening at versions 10 and 27), and <c>VersionRangeTest.StandardQr_FitsIsMonotoneInVersion</c> keeps that a checked fact rather than an assumption, but the search does not need it.
    /// </remarks>
    internal static bool TryGetVersionInRange(int length, EncodingMode encoding, QREccLevel eccLevel, EciMode eciMode, bool utf8BOM, int minVersion, int maxVersion, out int selectedVersion)
    {
        selectedVersion = 0;

        var eciHeaderBits = eciMode.GetStandardQrHeaderBits();
        var modeIndicatorBits = ModeIndicatorBits;

        // UTF-8 BOM overhead ([0xEF, 0xBB, 0xBF] = 3 bytes = 24 bits) if specified.
        // Widened before the addition, not after: length + 3 wraps on its own near
        // int.MaxValue, and the later multiply would then price a maximal payload as tiny.
        long effectiveLength = length;
        if (utf8BOM && encoding == EncodingMode.Byte && eciMode == EciMode.Utf8)
        {
            effectiveLength += 3;
        }

        // Data bits (already in length for Byte mode as byte count), the same at every version.
        // Priced in long: 8 × effectiveLength wraps int past ~268M bytes and would read as a
        // fit, and an early length guard here would skip the ECC level's validation below.
        long dataBits = encoding switch
        {
            EncodingMode.Numeric => CalculateNumericBits(length),
            EncodingMode.Alphanumeric => CalculateAlphanumericBits(length),
            EncodingMode.Byte => effectiveLength * 8L,
            EncodingMode.Kanji => length * 13L,
            _ => throw new ArgumentOutOfRangeException(nameof(encoding), $"Unsupported encoding mode: {encoding}")
        };

        // The character count indicator widens at versions 10 and 27
        for (var version = minVersion; version <= maxVersion; version++)
        {
            var countIndicatorBits = encoding.GetCountIndicatorLength(version);

            var totalRequiredBits = eciHeaderBits + modeIndicatorBits + countIndicatorBits + dataBits;

            // Actual capacity for this version and ECC level (an index into the ECC table)
            var capacityBits = QRCodeConstants.GetEccInfo(version, eccLevel).TotalDataCodewords * 8; // convert bytes to bits

            if (capacityBits >= totalRequiredBits)
            {
                selectedVersion = version;
                return true;
            }
        }

        return false;

        // 3 digits → 10 bits, 2 digits → 7 bits, 1 digit → 4 bits.
        static long CalculateNumericBits(int length)
        {
            var bits = length / 3 * 10L; // Groups of 3
            var remainder = length % 3;

            if (remainder == 2)
                bits += 7;
            else if (remainder == 1)
                bits += 4;

            return bits;
        }

        // 2 characters → 11 bits, 1 character → 6 bits.
        static long CalculateAlphanumericBits(int length)
        {
            var bits = length / 2 * 11L; // Groups of 2

            if (length % 2 == 1)
                bits += 6; // Remaining 1 character

            return bits;
        }
    }

    // Mixed-mode segmentation (QRSegmentation.Optimal), in its own non-inlined methods so the single-mode
    // entry points above keep their frame and codegen. The plan buffer lives here and not in the planner,
    // because a plan is a caller-lent Span<ModeSegment> that never escapes: stack for short content, pooled
    // for long. A plan never holds more runs than the content has characters, so a text-length buffer suffices.

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static QRCodeData CreateOptimal(ReadOnlySpan<char> text, QREccLevel eccLevel, in QRCodeGeneratorOptions options)
    {
        // The planning route: Optimal segmentation, an FNC1 mode, or both. Quiet zone,
        // segmentation, ECI, then level: the same precedence as TryGetRequiredBufferSize
        // and the rMQR generator (Micro QR has no ECI), so every surface reports the same
        // error first for the same broken arguments.
        ValidateQuietZoneSize(options.QuietZoneSize);
        ValidateOptimalEntry(options.Segmentation);
        ValidateEciMode(text, options.EciMode);
        ValidateEccLevel(eccLevel);
        if (options.Segmentation == QRSegmentation.Single)
            return CreateFnc1(text, eccLevel, in options);

        var analysis = AnalyzeForPlan(text, in options);
        return CreateOptimal(text, eccLevel, in analysis, in options);
    }

    /// <summary>The rest of <see cref="CreateOptimal(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/> from the analysis, which bytes input makes its own way.</summary>
    private static QRCodeData CreateOptimal(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options)
    {
        var fnc1 = options.Fnc1;

        // The BOM is a stream-level prefix written only into UTF-8 Byte-mode streams:
        // a split would relocate it into the middle of the decoded text, so that
        // combination emits the single-mode stream. Content whose single mode is
        // Numeric or Alphanumeric never carries a BOM, so it still splits. The mark rules
        // Kanji out, so this analysis planned nothing and is the single mode's own.
        if (options.Utf8Bom && analysis.EciMode == EciMode.Utf8 && analysis.EncodingMode == EncodingMode.Byte)
        {
            var (bomVersion, bomEcc) = ResolveVersionAndEccFnc1(in analysis, eccLevel, in options, fnc1.StandardQrHeaderBits);
            return CreateSingleModeCore(text, PrepareConfiguration(in analysis, bomEcc, options.Utf8Bom, bomVersion), fnc1, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);
        }

        byte[]? rentedTable = null;
        var tableLength = PlanTableLength(text, in analysis, fnc1);

        // Content whose scan keeps no table and plans no Kanji ends at the single-mode fit anyway. Writing it here spares the planned route's two frames and the scan call.
        if (tableLength == 0 && !analysis.KanjiPlannable)
        {
            var single = SelectSingleVersion(eccLevel, in analysis, in options, fnc1);
            return CreateSingleModeCore(text, PrepareConfiguration(in analysis, ResolveSingleLevel(in analysis, eccLevel, single, options.BoostEccLevel, fnc1.StandardQrHeaderBits), options.Utf8Bom, single), fnc1, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);
        }

        Span<byte> table = tableLength == 0
            ? default
            : tableLength <= ModeSegmenter.MaxStackParents
                ? stackalloc byte[ModeSegmenter.MaxStackParents]
                : tableLength <= ModeSegmenter.Fnc1MaxStackParents
                    ? stackalloc byte[ModeSegmenter.Fnc1MaxStackParents]
                    : (rentedTable = ArrayPool<byte>.Shared.Rent(tableLength));
        try
        {
            return CreateOptimalPlanned(text, eccLevel, in analysis, in options, table);
        }
        finally
        {
            if (rentedTable is not null)
                ArrayPool<byte>.Shared.Return(rentedTable, clearArray: false);
        }
    }

    /// <summary>The rest of <see cref="CreateOptimal(ReadOnlySpan{char}, QREccLevel, in TextAnalysisResult, in QRCodeGeneratorOptions)"/>, with the plan's table held (empty for a text whose scan keeps none).</summary>
    private static QRCodeData CreateOptimalPlanned(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, Span<byte> table)
    {
        var fnc1 = options.Fnc1;
        var version = SelectOptimalVersion(text, eccLevel, in analysis, in options, table, out var useSegments, out var kanjiPlan, out var tableFinalState, out var tablePlannedBits);
        var planLevel = eccLevel;
        if (!useSegments && !(options.BoostEccLevel && TryBoostPastSingleMode(text, in analysis, fnc1, version, table, ref planLevel, out kanjiPlan, out tableFinalState, out tablePlannedBits)))
            return CreateSingleModeCore(text, PrepareConfiguration(in analysis, planLevel, options.Utf8Bom, version), fnc1, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);

        // The plan buffer is acquired only once a split is known to pay: content no
        // split can help (all-Numeric included) never rents it.
        ModeSegment[]? rentedPlan = null;
        Span<ModeSegment> plan = text.Length <= QRSegmentPlanner.MaxStackSegments
            ? stackalloc ModeSegment[QRSegmentPlanner.MaxStackSegments]
            : (rentedPlan = ArrayPool<ModeSegment>.Shared.Rent(text.Length));
        try
        {
            var resolvedEcc = BuildPlanOrFallback(text, eccLevel, planLevel, in analysis, in options, ref kanjiPlan, table, tableFinalState, tablePlannedBits, plan, ref version, out var segmentCount);
            if (segmentCount == 0)
                return CreateSingleModeCore(text, PrepareConfiguration(in analysis, resolvedEcc, options.Utf8Bom, version), fnc1, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);

            var config = new QRConfiguration(version, resolvedEcc, analysis.EncodingMode, PlanCharset(in analysis, kanjiPlan), false, QRCodeConstants.GetEccInfo(version, resolvedEcc), analysis.DataLength);
            var result = new QRCodeData(version, options.QuietZoneSize);
            var coreSize = result.GetCoreSize();
            var dataLength = coreSize * coreSize;
            byte[]? rentedWorkBuffer = null;
            try
            {
                rentedWorkBuffer = ArrayPool<byte>.Shared.Rent(dataLength);
                var workBuffer = rentedWorkBuffer.AsSpan(0, dataLength);
                WriteCoreModulesPlanned(text, in config, fnc1, plan.Slice(0, segmentCount), workBuffer, coreSize, options.MaskPattern ?? AutomaticMask);
                result.SetCoreData(workBuffer);
                return result;
            }
            finally
            {
                if (rentedWorkBuffer is not null)
                    ArrayPool<byte>.Shared.Return(rentedWorkBuffer, clearArray: false);
            }
        }
        finally
        {
            if (rentedPlan is not null)
                ArrayPool<ModeSegment>.Shared.Return(rentedPlan, clearArray: false);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CreateOptimalTo(ReadOnlySpan<char> text, QREccLevel eccLevel, Span<byte> destination, in QRCodeGeneratorOptions options)
    {
        ValidateQuietZoneSize(options.QuietZoneSize);
        ValidateOptimalEntry(options.Segmentation);
        ValidateEciMode(text, options.EciMode);
        ValidateEccLevel(eccLevel);
        if (options.Segmentation == QRSegmentation.Single)
            return CreateFnc1To(text, eccLevel, destination, in options);

        var analysis = AnalyzeForPlan(text, in options);
        return CreateOptimalTo(text, eccLevel, destination, in analysis, in options);
    }

    /// <summary>The rest of <see cref="CreateOptimalTo(ReadOnlySpan{char}, QREccLevel, Span{byte}, in QRCodeGeneratorOptions)"/> from the analysis, which bytes input makes its own way.</summary>
    private static int CreateOptimalTo(ReadOnlySpan<char> text, QREccLevel eccLevel, Span<byte> destination, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options)
    {
        var fnc1 = options.Fnc1;

        if (options.Utf8Bom && analysis.EciMode == EciMode.Utf8 && analysis.EncodingMode == EncodingMode.Byte)
        {
            var (bomVersion, bomEcc) = ResolveVersionAndEccFnc1(in analysis, eccLevel, in options, fnc1.StandardQrHeaderBits);
            return CreateSingleModeCore(text, PrepareConfiguration(in analysis, bomEcc, options.Utf8Bom, bomVersion), fnc1, destination, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);
        }

        byte[]? rentedTable = null;
        var tableLength = PlanTableLength(text, in analysis, fnc1);

        // Content whose scan keeps no table and plans no Kanji ends at the single-mode fit anyway. Writing it here spares the planned route's two frames and the scan call.
        if (tableLength == 0 && !analysis.KanjiPlannable)
        {
            var single = SelectSingleVersion(eccLevel, in analysis, in options, fnc1);
            return CreateSingleModeCore(text, PrepareConfiguration(in analysis, ResolveSingleLevel(in analysis, eccLevel, single, options.BoostEccLevel, fnc1.StandardQrHeaderBits), options.Utf8Bom, single), fnc1, destination, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);
        }

        Span<byte> table = tableLength == 0
            ? default
            : tableLength <= ModeSegmenter.MaxStackParents
                ? stackalloc byte[ModeSegmenter.MaxStackParents]
                : tableLength <= ModeSegmenter.Fnc1MaxStackParents
                    ? stackalloc byte[ModeSegmenter.Fnc1MaxStackParents]
                    : (rentedTable = ArrayPool<byte>.Shared.Rent(tableLength));
        try
        {
            return CreateOptimalToPlanned(text, eccLevel, destination, in analysis, in options, table);
        }
        finally
        {
            if (rentedTable is not null)
                ArrayPool<byte>.Shared.Return(rentedTable, clearArray: false);
        }
    }

    /// <summary>
    /// The version of a text whose scan keeps no table and plans no Kanji: the single-mode fit, which is what <see cref="SelectOptimalVersion"/> returns for such a text, with the same throw when nothing fits.
    /// </summary>
    private static int SelectSingleVersion(QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, Fnc1Mode fnc1)
    {
        if (!TryGetVersionInRangeFnc1(analysis.DataLength, analysis.EncodingMode, eccLevel, analysis.EciMode, utf8BOM: false, fnc1.StandardQrHeaderBits, options.Version.Min, options.Version.Max, out var version))
            ThrowDoesNotFit(in analysis, eccLevel, in options);
        return version;
    }

    /// <summary>The rest of <see cref="CreateOptimalTo(ReadOnlySpan{char}, QREccLevel, Span{byte}, in TextAnalysisResult, in QRCodeGeneratorOptions)"/>, with the plan's table held (empty for a text whose scan keeps none).</summary>
    private static int CreateOptimalToPlanned(ReadOnlySpan<char> text, QREccLevel eccLevel, Span<byte> destination, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, Span<byte> table)
    {
        var fnc1 = options.Fnc1;
        var version = SelectOptimalVersion(text, eccLevel, in analysis, in options, table, out var useSegments, out var kanjiPlan, out var tableFinalState, out var tablePlannedBits);
        var planLevel = eccLevel;
        if (!useSegments && !(options.BoostEccLevel && TryBoostPastSingleMode(text, in analysis, fnc1, version, table, ref planLevel, out kanjiPlan, out tableFinalState, out tablePlannedBits)))
            return CreateSingleModeCore(text, PrepareConfiguration(in analysis, planLevel, options.Utf8Bom, version), fnc1, destination, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);

        ModeSegment[]? rentedPlan = null;
        Span<ModeSegment> plan = text.Length <= QRSegmentPlanner.MaxStackSegments
            ? stackalloc ModeSegment[QRSegmentPlanner.MaxStackSegments]
            : (rentedPlan = ArrayPool<ModeSegment>.Shared.Rent(text.Length));
        try
        {
            var resolvedEcc = BuildPlanOrFallback(text, eccLevel, planLevel, in analysis, in options, ref kanjiPlan, table, tableFinalState, tablePlannedBits, plan, ref version, out var segmentCount);
            if (segmentCount == 0)
                return CreateSingleModeCore(text, PrepareConfiguration(in analysis, resolvedEcc, options.Utf8Bom, version), fnc1, destination, options.QuietZoneSize, options.MaskPattern ?? AutomaticMask);

            var config = new QRConfiguration(version, resolvedEcc, analysis.EncodingMode, PlanCharset(in analysis, kanjiPlan), false, QRCodeConstants.GetEccInfo(version, resolvedEcc), analysis.DataLength);
            var segments = plan.Slice(0, segmentCount);
            var maskPattern = options.MaskPattern ?? AutomaticMask;
            var quietZoneSize = options.QuietZoneSize;

            var coreSize = QRCodeData.SizeFromVersion(version);
            var (totalSize, requiredSize) = CalculateMatrixSize(coreSize, quietZoneSize);
            if (destination.Length < requiredSize)
                throw new ArgumentException($"Destination buffer too small: {requiredSize} bytes required (version {version}, {totalSize}x{totalSize} modules), got {destination.Length} bytes. Use {nameof(TryGetRequiredBufferSize)} to calculate the required size.", nameof(destination));

            var target = destination.Slice(0, requiredSize);
            if (quietZoneSize == 0)
            {
                WriteCoreModulesPlanned(text, in config, fnc1, segments, target, coreSize, maskPattern);
            }
            else
            {
#if NETSTANDARD2_1_OR_GREATER || NET5_0_OR_GREATER
                WriteCoreModulesPlanned(text, in config, fnc1, segments, target.Slice(0, coreSize * coreSize), coreSize, maskPattern);
                QuietZoneWindow.CenterCore(target, coreSize, coreSize, quietZoneSize);
#else
                target.Clear();
                var rented = ArrayPool<byte>.Shared.Rent(coreSize * coreSize);
                try
                {
                    var core = rented.AsSpan(0, coreSize * coreSize);
                    WriteCoreModulesPlanned(text, in config, fnc1, segments, core, coreSize, maskPattern);
                    CopyIntoWindow(core, target, coreSize, quietZoneSize);
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(rented);
                }
#endif
            }

            return requiredSize;
        }
        finally
        {
            if (rentedPlan is not null)
                ArrayPool<ModeSegment>.Shared.Return(rentedPlan, clearArray: false);
        }
    }

    /// <summary>
    /// Everything the planning entry points must reject, gathered off the single-mode route so <see cref="QRSegmentation.Single"/> pays only one compare.
    /// The parameter name matches the rMQR generator and the builder, so the three surfaces report the same argument for the same mistake.
    /// </summary>
    private static void ValidateOptimalEntry(QRSegmentation segmentation)
    {
        // Single reaches this route beside an FNC1 mode, so the check is for a defined value.
        if (segmentation is not (QRSegmentation.Single or QRSegmentation.Optimal))
        {
            throw new ArgumentOutOfRangeException(nameof(segmentation), (int)segmentation > QRCodeGeneratorOptions.LargestKeptSegmentation
                ? $"Invalid segmentation: a value below 0 or above {QRCodeGeneratorOptions.LargestKeptSegmentation}"
                : $"Invalid segmentation: {segmentation}");
        }
    }

    /// <summary>The analysis a plan starts from: under FNC1 the single-mode analysis of that rule (which plans no Kanji), otherwise the plannable one.</summary>
    private static TextAnalysisResult AnalyzeForPlan(ReadOnlySpan<char> text, in QRCodeGeneratorOptions options)
        => options.Fnc1.IsActive
            ? TextAnalyzer.AnalyzeFnc1(text, options.EciMode, AllowsKanji(in options))
            : TextAnalyzer.Analyze(text, options.EciMode, allowKanji: AllowsKanji(in options), planKanji: true);

    /// <summary>
    /// Fits a version under mixed-mode segmentation.
    /// Throws the canonical "does not fit" errors when nothing fits.
    /// When <paramref name="useSegments"/> is false the caller emits the single-mode stream without ever acquiring a plan buffer. When <paramref name="kanjiPlan"/> is true the plan is a Kanji-eligible text's Kanji plan, written under <see cref="PlanCharset"/>.
    /// </summary>
    /// <remarks><paramref name="table"/> receives the plan's table, which <see cref="BuildPlanOrFallback"/> builds from (<see cref="QRSegmentPlanner.TrySelectVersion(ReadOnlySpan{char}, in TextAnalysisResult, QREccLevel, int, int, Span{byte}, Fnc1Mode, out int, out bool, out bool, out int, out int)"/>).</remarks>
    private static int SelectOptimalVersion(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, Span<byte> table, out bool useSegments, out bool kanjiPlan, out int tableFinalState, out int tablePlannedBits)
    {
        if (!QRSegmentPlanner.TrySelectVersion(text, in analysis, eccLevel, options.Version.Min, options.Version.Max, table, options.Fnc1, out var version, out useSegments, out kanjiPlan, out tableFinalState, out tablePlannedBits))
            ThrowDoesNotFit(in analysis, eccLevel, in options);
        return version;
    }

    /// <summary>
    /// Bytes of the table the version scan keeps for the plan's build: the program's predecessors, nine a character under FNC1 and two otherwise, for a text of plannable length whose single mode a plan could beat, and none for any other.
    /// </summary>
    private static int PlanTableLength(ReadOnlySpan<char> text, in TextAnalysisResult analysis, Fnc1Mode fnc1)
    {
        if (text.Length is 0 or > QRSegmentPlanner.MaxPlannableChars)
            return 0;
        if (fnc1.IsActive)
            return QRSegmentPlanner.CanPlanBeatSingleMode(analysis.EncodingMode) ? text.Length * ModeSegmenter.Fnc1ParentBytesPerChar : 0;
        return analysis.KanjiPlannable || QRSegmentPlanner.CanPlanBeatSingleMode(analysis.EncodingMode) ? text.Length * ModeSegmenter.ParentBytesPerChar : 0;
    }

    /// <summary>
    /// Builds the plan the version scan chose from the table it kept, or with a run of its own for the one plan whose run keeps none: a Kanji-eligible text's UTF-8 plan, priced in the Kanji scan without a table.
    /// </summary>
    private static bool TryBuildPlanFromScan(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, Fnc1Mode fnc1, bool kanjiPlan, ReadOnlySpan<byte> table, int tableFinalState, int tablePlannedBits, int version, Span<ModeSegment> plan, out int segmentCount)
    {
        if (kanjiPlan)
            return QRSegmentPlanner.TryBuildKanjiPlan(text, version, eccLevel, table, tableFinalState, tablePlannedBits, plan, out segmentCount);
        if (table.IsEmpty || analysis.KanjiPlannable)
            return QRSegmentPlanner.TryBuildPlan(text, analysis.EciMode, version, eccLevel, plan, out segmentCount, out _, fnc1);
        return fnc1.IsActive
            ? QRSegmentPlanner.TryBuildPlanFnc1(text, analysis.EciMode, version, eccLevel, fnc1, table, tableFinalState, tablePlannedBits, plan, out segmentCount)
            : QRSegmentPlanner.TryBuildPlan(text, analysis.EciMode, version, eccLevel, table, tableFinalState, tablePlannedBits, plan, out segmentCount);
    }

    /// <summary>The charset a plan is written under: none for a Kanji plan, whose Byte runs hold only ASCII, and the analysis's otherwise.</summary>
    private static EciMode PlanCharset(in TextAnalysisResult analysis, bool kanjiPlan) => kanjiPlan ? EciMode.Default : analysis.EciMode;

    /// <summary>
    /// The single-mode ECC boost of <see cref="ResolveVersionAndEcc"/>: the version stays, the level rises while the single-mode stream still fits it.
    /// </summary>
    private static QREccLevel ResolveSingleLevel(in TextAnalysisResult analysis, QREccLevel eccLevel, int version, bool boost, int fnc1HeaderBits)
    {
        while (boost && eccLevel < QREccLevel.H && FitsVersionFnc1(analysis.DataLength, analysis.EncodingMode, eccLevel + 1, analysis.EciMode, false, fnc1HeaderBits, version))
            eccLevel += 1;
        return eccLevel;
    }

    /// <summary>
    /// Builds the plan for the selected version and resolves the ECC boost.
    /// A zero segment count means the single-mode stream is what gets emitted.
    /// Throws the canonical "does not fit" errors when the fallback does not fit either.
    /// <paramref name="eccLevel"/> is the level asked for, which the fallback starts from. <paramref name="planLevel"/> is the level the plan was selected at: the same, or above it where a boost found a plan for a level the single-mode stream does not fit.
    /// </summary>
    private static QREccLevel BuildPlanOrFallback(ReadOnlySpan<char> text, QREccLevel eccLevel, QREccLevel planLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, ref bool kanjiPlan, Span<byte> table, int tableFinalState, int tablePlannedBits, Span<ModeSegment> plan, ref int version, out int segmentCount)
    {
        var fnc1 = options.Fnc1;
        var built = TryBuildPlanFromScan(text, planLevel, in analysis, fnc1, kanjiPlan, table, tableFinalState, tablePlannedBits, version, plan, out segmentCount);
        if (!built)
        {
            // The plan that justified this version could not be rebuilt: it needs more runs than the buffer
            // holds, the decoder would misread it, or the exact re-cost disagrees with the dynamic program.
            // Only the single-mode fit is left to emit, and it reports the ordinary "does not fit" error
            // when there is none.
            segmentCount = 0;
            if (!TryGetVersionInRangeFnc1(analysis.DataLength, analysis.EncodingMode, eccLevel, analysis.EciMode, false, fnc1.StandardQrHeaderBits, options.Version.Min, options.Version.Max, out version))
                ThrowDoesNotFit(in analysis, eccLevel, in options);
            return ResolveSingleLevel(in analysis, eccLevel, version, options.BoostEccLevel, fnc1.StandardQrHeaderBits);
        }

        // Boost keeps the single-path contract: the version stays, and the level rises
        // while the stream still fits it. A plan's cost depends only on the version,
        // so the level moves only the capacity side of the compare.
        eccLevel = planLevel;
        while (options.BoostEccLevel)
        {
            var streamBits = QRSegmentPlanner.MeasurePlan(version, plan.Slice(0, segmentCount)) + PlanCharset(in analysis, kanjiPlan).GetStandardQrHeaderBits() + fnc1.StandardQrHeaderBits;
            while (eccLevel < QREccLevel.H && streamBits <= QRCodeConstants.GetEccInfo(version, eccLevel + 1).TotalDataCodewords * 8)
                eccLevel += 1;

            // A Kanji plan is taken wherever it fits, so the UTF-8 plan of the same text can be the smaller one and hold the next level where it does not.
            if (!kanjiPlan || eccLevel == QREccLevel.H || !TrySelectPlanAt(text, eccLevel + 1, in analysis, fnc1, version, table, out var nextKanji, out var nextState, out var nextBits))
                break;
            Debug.Assert(!nextKanji, "the Kanji plan stopped below this level");
            if (!TryBuildPlanFromScan(text, eccLevel + 1, in analysis, fnc1, false, table, nextState, nextBits, version, plan, out segmentCount))
            {
                // The UTF-8 plan could not be rebuilt and the walk back overwrote the Kanji plan, so the Kanji plan is built again at the level it holds.
                if (!QRSegmentPlanner.TryBuildKanjiPlan(text, version, eccLevel, plan, out segmentCount))
                    Debug.Fail("the Kanji plan fit this level before");
                break;
            }
            kanjiPlan = false;
            eccLevel += 1;
        }

        return eccLevel;
    }

    /// <summary>
    /// The boost of a symbol the version scan gave the single-mode stream: <paramref name="eccLevel"/> rises while that stream fits <paramref name="version"/>, then one more level where a plan fits it there.
    /// True with the plan's scan results when a plan took the last level, which the caller then builds and boosts further.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryBoostPastSingleMode(ReadOnlySpan<char> text, in TextAnalysisResult analysis, Fnc1Mode fnc1, int version, Span<byte> table, ref QREccLevel eccLevel, out bool kanjiPlan, out int tableFinalState, out int tablePlannedBits)
    {
        eccLevel = ResolveSingleLevel(in analysis, eccLevel, version, boost: true, fnc1.StandardQrHeaderBits);
        kanjiPlan = false;
        tableFinalState = 0;
        tablePlannedBits = 0;
        if (eccLevel == QREccLevel.H || !TrySelectPlanAt(text, eccLevel + 1, in analysis, fnc1, version, table, out kanjiPlan, out tableFinalState, out tablePlannedBits))
            return false;
        eccLevel += 1;
        return true;
    }

    /// <summary>
    /// Whether a plan holds <paramref name="version"/> at <paramref name="eccLevel"/> where the single-mode stream does not, by the scan pinned to that version, which weighs every plan Optimal writes there.
    /// The table is left holding the plan, as the version scan leaves it.
    /// </summary>
    private static bool TrySelectPlanAt(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, Fnc1Mode fnc1, int version, Span<byte> table, out bool kanjiPlan, out int tableFinalState, out int tablePlannedBits)
        => QRSegmentPlanner.TrySelectVersion(text, in analysis, eccLevel, version, version, table, fnc1, out _, out var useSegments, out kanjiPlan, out tableFinalState, out tablePlannedBits) && useSegments;

    /// <summary>
    /// <see cref="SelectOptimalVersion"/> and <see cref="BuildPlanOrFallback"/> without the boost and the throw: the version an Optimal encode would use, for buffer sizing.
    /// The two must agree, fallback included, or a buffer sized here can be too small for the encode.
    /// </summary>
    private static bool TryPlanOptimalVersion(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, out int version)
    {
        byte[]? rentedTable = null;
        var tableLength = PlanTableLength(text, in analysis, options.Fnc1);
        Span<byte> table = tableLength == 0
            ? default
            : tableLength <= ModeSegmenter.MaxStackParents
                ? stackalloc byte[ModeSegmenter.MaxStackParents]
                : tableLength <= ModeSegmenter.Fnc1MaxStackParents
                    ? stackalloc byte[ModeSegmenter.Fnc1MaxStackParents]
                    : (rentedTable = ArrayPool<byte>.Shared.Rent(tableLength));
        try
        {
            return TryPlanOptimalVersion(text, eccLevel, in analysis, in options, table, out version);
        }
        finally
        {
            if (rentedTable is not null)
                ArrayPool<byte>.Shared.Return(rentedTable, clearArray: false);
        }
    }

    /// <summary>The rest of <see cref="TryPlanOptimalVersion(ReadOnlySpan{char}, QREccLevel, in TextAnalysisResult, in QRCodeGeneratorOptions, out int)"/>, with the plan's table held.</summary>
    private static bool TryPlanOptimalVersion(ReadOnlySpan<char> text, QREccLevel eccLevel, in TextAnalysisResult analysis, in QRCodeGeneratorOptions options, Span<byte> table, out int version)
    {
        var fnc1 = options.Fnc1;
        if (!QRSegmentPlanner.TrySelectVersion(text, in analysis, eccLevel, options.Version.Min, options.Version.Max, table, fnc1, out version, out var useSegments, out var kanjiPlan, out var tableFinalState, out var tablePlannedBits))
            return false;
        if (!useSegments)
            return true;

        ModeSegment[]? rentedPlan = null;
        Span<ModeSegment> plan = text.Length <= QRSegmentPlanner.MaxStackSegments
            ? stackalloc ModeSegment[QRSegmentPlanner.MaxStackSegments]
            : (rentedPlan = ArrayPool<ModeSegment>.Shared.Rent(text.Length));
        try
        {
            if (TryBuildPlanFromScan(text, eccLevel, in analysis, fnc1, kanjiPlan, table, tableFinalState, tablePlannedBits, version, plan, out _))
                return true;
        }
        finally
        {
            if (rentedPlan is not null)
                ArrayPool<ModeSegment>.Shared.Return(rentedPlan, clearArray: false);
        }

        return TryGetVersionInRangeFnc1(analysis.DataLength, analysis.EncodingMode, eccLevel, analysis.EciMode, false, fnc1.StandardQrHeaderBits, options.Version.Min, options.Version.Max, out version);
    }

    /// <summary>
    /// The canonical "does not fit" errors of the single-mode path, so turning segmentation on cannot reclassify an error. Both are <see cref="ArgumentException"/>: a narrowed range names <c>options</c>, the unconstrained overflow no parameter.
    /// </summary>
    private static void ThrowDoesNotFit(in TextAnalysisResult analysis, QREccLevel eccLevel, in QRCodeGeneratorOptions options)
    {
        // A mixed plan encodes at least what a single mode does, so overflow under
        // Optimal implies single-mode overflow, and the single-mode fit is recomputed
        // only to throw that route's exact exception. Under FNC1 the single-mode fit
        // counts the indicator's bits, which GetVersion does not.
        if (options.Fnc1.IsActive)
            ResolveVersionAndEccFnc1(in analysis, eccLevel, in options, options.Fnc1.StandardQrHeaderBits);
        else if (options.Version.IsAny)
            throw ContentTooLong(analysis.DataLength, analysis.EncodingMode, eccLevel, analysis.EciMode, options.Utf8Bom);
        throw new ArgumentException(DoesNotFitMessage(options.Version, eccLevel, in analysis, options.Fnc1.StandardQrHeaderBits), nameof(options));
    }

    /// <summary>
    /// <see cref="WriteCoreModules"/> for a planned mixed-mode split: identical pipeline, with the segmented data stream in place of the single-mode one.
    /// </summary>
    private static void WriteCoreModulesPlanned(ReadOnlySpan<char> text, in QRConfiguration config, Fnc1Mode fnc1, ReadOnlySpan<ModeSegment> segments, Span<byte> coreBuffer, int coreSize, int maskPattern)
    {
        var dataCapacity = CalculateMaxBitStringLength(config.Version, config.EccLevel, config.Encoding);
        var dataBufferSize = (dataCapacity + 7) / 8;
        var totalBlocks = config.EccInfo.BlocksInGroup1 + config.EccInfo.BlocksInGroup2;
        var eccBufferSize = totalBlocks * config.EccInfo.ECCPerBlock;
        var interleavedSize = BinaryInterleaver.CalculateInterleavedSize(config.EccInfo, QRCodeConstants.GetRemainderBits(config.Version));

        Span<byte> dataBuffer = stackalloc byte[dataBufferSize];
        Span<byte> eccBuffer = stackalloc byte[eccBufferSize];
        Span<byte> interleavedBuffer = stackalloc byte[interleavedSize];

        var encodedLength = EncodeDataSegmented(text, in config, fnc1, segments, dataBuffer);
        var encodedData = dataBuffer.Slice(0, encodedLength);

        CalculateErrorCorrection(encodedData, config.EccInfo, eccBuffer);
        InterleaveCodewords(encodedData, eccBuffer, config.EccInfo, config.Version, interleavedBuffer);
        WriteQRMatrix(coreBuffer, coreSize, config.Version, interleavedBuffer, config.EccLevel, maskPattern);
    }

    /// <summary>
    /// <see cref="EncodeData"/> for a planned mixed-mode split: ECI prefix (when any), the FNC1 indicator (when any), then per run mode indicator + count indicator + payload, then the shared terminator / padding tail.
    /// </summary>
    private static int EncodeDataSegmented(ReadOnlySpan<char> text, in QRConfiguration config, Fnc1Mode fnc1, ReadOnlySpan<ModeSegment> segments, Span<byte> buffer)
    {
        var encoder = new QRBinaryEncoder(buffer);
        if (!config.StructuredAppend.IsEmpty)
            encoder.WriteStructuredAppend(config.StructuredAppend);
        if (fnc1.IsActive)
            encoder.WriteSegmentsFnc1(text, segments, config.Version, config.EciMode, fnc1);
        else
            encoder.WriteSegments(text, segments, config.Version, config.EciMode);
        encoder.WritePadding(config.EccInfo.TotalDataCodewords * 8);
        return encoder.ByteCount;
    }

    /// <summary>
    /// Holds QR configuration parameters determined during setup.
    /// </summary>
    /// <param name="Version">QR code version (1-40) selected for encoding.</param>
    /// <param name="EccLevel">Error correction level used for the QR code.</param>
    /// <param name="Encoding">Encoding mode (Numeric, Alphanumeric, Byte, etc.).</param>
    /// <param name="EciMode">ECI mode specifying character encoding.</param>
    /// <param name="Utf8Bom">Indicates if UTF-8 BOM is included in the encoded data.</param>
    /// <param name="EccInfo">Error correction information for the selected version and ECC level.</param>
    /// <param name="DataLength">How much content there is to encode, counted in the units the encoding mode uses.</param>
    /// <param name="StructuredAppend">The Structured Append header to write first, when the symbol is one of a set, and empty otherwise.</param>
    private readonly record struct QRConfiguration(int Version, QREccLevel EccLevel, EncodingMode Encoding, EciMode EciMode, bool Utf8Bom, in ECCInfo EccInfo, int DataLength, QRStructuredAppend StructuredAppend = default);
}
