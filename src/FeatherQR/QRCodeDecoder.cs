using System.Buffers;
using System.Runtime.CompilerServices;
using FeatherQR.Internals.BinaryDecoders;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR;

/// <summary>
/// Decodes a Standard QR code (ISO/IEC 18004) back into text, correcting errors as it goes.
/// </summary>
/// <remarks>
/// Reads Numeric, Alphanumeric, Byte and Kanji mode across all versions and error correction levels.
/// A Byte segment is read as its ECI header declares, for ISO-8859-1, UTF-8 and Shift_JIS.
/// With no ECI header it is read as UTF-8 when the bytes are valid UTF-8 (or carry a BOM), as Shift_JIS when they are well formed Shift_JIS that ISO-8859-1 text would not hold and hold no C0 control character but tab, CR, LF and, under FNC1, the separator 0x1D, and as ISO-8859-1 otherwise.
/// Shift_JIS is read through JIS X 0208, as Kanji mode is.
/// Kanji is mapped through JIS X 0208, so a cell outside that repertoire, such as the circled digits CP932 adds, fails the whole QR code with <see cref="DecodeStatus.UnmappedCharacter"/> rather than substituting a replacement character.
/// That status is distinct from <see cref="DecodeStatus.UnsupportedContent"/>, which marks a feature this library does not implement, such as an ECI assignment other than 1, 3 and 27 (ISO-8859-1), 26 (UTF-8) and 20 (Shift_JIS).
/// The info names the assignment (<see cref="QRCodeDecodeInfo.EciAssignment"/>), and the bytes calls, <see cref="TryDecodeBytes(QRCodeData, out byte[], out QRCodeDecodeInfo)"/> and its overloads, read the symbol's bytes under any assignment for the caller to convert.
/// FNC1 in first position (GS1 data) and in second position (an industry format with its application indicator) are read: the text is the data with each separator as U+001D, the element string in first position, a <c>%%</c> in an Alphanumeric segment is one <c>%</c>, and the mode is reported on <see cref="QRCodeDecodeInfo.Fnc1"/>.
/// </remarks>
public static class QRCodeDecoder
{
    /// <summary>
    /// Decodes the text from a QR code.
    /// </summary>
    /// <param name="data">The QR code to decode.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    public static bool TryDecode(QRCodeData data, out string text)
        => TryDecode(data, out text, out _);

    /// <summary>
    /// Decodes the text from a QR code and reports what it found.
    /// </summary>
    /// <param name="data">The QR code to decode.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success the Structured Append header when the symbol is one of a set (<see cref="QRCodeDecodeInfo.StructuredAppend"/>) and the FNC1 mode when it carries one (<see cref="QRCodeDecodeInfo.Fnc1"/>).</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    public static bool TryDecode(QRCodeData data, out string text, out QRCodeDecodeInfo info)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));

        var size = data.GetCoreSize();
        var rented = ArrayPool<byte>.Shared.Rent(size * size);
        try
        {
            var modules = rented.AsSpan(0, size * size);
            data.GetCoreData(modules);
            return TryDecodeCore(modules, size, out text, out info);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }
    }

    /// <summary>
    /// Decodes the text from a module matrix.
    /// </summary>
    /// <param name="modules">The matrix: one byte per module, 0 light and non-zero dark, row-major. A light quiet zone border is skipped automatically.</param>
    /// <param name="size">Side length in modules, quiet zone included.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success the Structured Append header when the symbol is one of a set (<see cref="QRCodeDecodeInfo.StructuredAppend"/>) and the FNC1 mode when it carries one (<see cref="QRCodeDecodeInfo.Fnc1"/>).</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecode(ReadOnlySpan<byte> modules, int size, out string text, out QRCodeDecodeInfo info)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), $"Matrix size must be positive: got {size}.");
        // long arithmetic: size is caller-controlled and size² overflows int at 46341
        if (modules.Length < (long)size * size)
            throw new ArgumentException($"Module buffer too small: required {(long)size * size}, got {modules.Length}", nameof(modules));

        if (!TryLocateCore(modules, size, out var top, out var left, out var coreSize))
        {
            text = string.Empty;
            info = new QRCodeDecodeInfo(DecodeStatus.InvalidMatrix, 0, default, -1, 0);
            return false;
        }

        if (top == 0 && left == 0 && coreSize == size)
            return TryDecodeCore(modules.Slice(0, size * size), coreSize, out text, out info);

        var rented = ArrayPool<byte>.Shared.Rent(coreSize * coreSize);
        try
        {
            var core = rented.AsSpan(0, coreSize * coreSize);
            CopyCoreWindow(modules, size, top, left, coreSize, core);
            return TryDecodeCore(core, coreSize, out text, out info);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }
    }

    /// <summary>
    /// Decodes the text into the buffer you provide, without allocating.
    /// </summary>
    /// <param name="modules">The matrix: one byte per module, 0 light and non-zero dark, row-major. A light quiet zone border is skipped automatically.</param>
    /// <param name="size">Side length in modules, quiet zone included.</param>
    /// <param name="destination">Destination buffer for decoded characters. Use <see cref="GetMaxDecodedLength"/> to size it.</param>
    /// <param name="charsWritten">How many characters were written. 0 when the matrix does not decode, though <paramref name="destination"/> may still hold the characters read before the failure.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success the Structured Append header when the symbol is one of a set (<see cref="QRCodeDecodeInfo.StructuredAppend"/>) and the FNC1 mode when it carries one (<see cref="QRCodeDecodeInfo.Fnc1"/>).</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecode(ReadOnlySpan<byte> modules, int size, Span<char> destination, out int charsWritten, out QRCodeDecodeInfo info)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), $"Matrix size must be positive: got {size}.");
        // long arithmetic: size is caller-controlled and size² overflows int at 46341
        if (modules.Length < (long)size * size)
            throw new ArgumentException($"Module buffer too small: required {(long)size * size}, got {modules.Length}", nameof(modules));

        if (!TryLocateCore(modules, size, out var top, out var left, out var coreSize))
        {
            charsWritten = 0;
            info = new QRCodeDecodeInfo(DecodeStatus.InvalidMatrix, 0, default, -1, 0);
            return false;
        }

        if (top == 0 && left == 0 && coreSize == size)
            return QRMatrixDecoder.DecodeMatrix(modules.Slice(0, size * size), coreSize, destination, out charsWritten, out info) == DecodeStatus.Success;

        var rented = ArrayPool<byte>.Shared.Rent(coreSize * coreSize);
        try
        {
            var core = rented.AsSpan(0, coreSize * coreSize);
            CopyCoreWindow(modules, size, top, left, coreSize, core);
            return QRMatrixDecoder.DecodeMatrix(core, coreSize, destination, out charsWritten, out info) == DecodeStatus.Success;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }
    }

    /// <summary>
    /// Finds and decodes a QR code in a grayscale image.
    /// </summary>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success where the symbol sits in the image (Corners), the Structured Append header when the symbol is one of a set (<see cref="QRCodeDecodeInfo.StructuredAppend"/>) and the FNC1 mode when it carries one (<see cref="QRCodeDecodeInfo.Fnc1"/>).</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <returns><c>true</c> when a QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImage(ReadOnlySpan<byte> luminance, int width, int height, out string text, out QRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        char[]? rentedChars = null;
        try
        {
            // Version is unknown until detection completes, so size for the maximum
            var maxChars = QRMatrixDecoder.GetMaxCharCount(40);
            rentedChars = ArrayPool<char>.Shared.Rent(maxChars);

            var success = TryDecodeImage(luminance, width, height, rentedChars.AsSpan(0, maxChars), out var charsWritten, out info, options);
            text = success ? rentedChars.AsSpan(0, charsWritten).ToString() : string.Empty;
            return success;
        }
        finally
        {
            if (rentedChars is not null)
                ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
        }
    }

    /// <summary>
    /// Finds and decodes a QR code in a grayscale image, writing into the buffer you provide without allocating.
    /// </summary>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Destination buffer for decoded characters. Use <see cref="GetMaxDecodedLength"/> to size it.</param>
    /// <param name="charsWritten">How many characters were written. 0 when the image does not decode, though <paramref name="destination"/> may still hold text from an attempt that was not kept.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success where the symbol sits in the image (Corners), the Structured Append header when the symbol is one of a set (<see cref="QRCodeDecodeInfo.StructuredAppend"/>) and the FNC1 mode when it carries one (<see cref="QRCodeDecodeInfo.Fnc1"/>).</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <returns><c>true</c> when a QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImage(ReadOnlySpan<byte> luminance, int width, int height, Span<char> destination, out int charsWritten, out QRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);

        return QRImageDecoder.DecodeLuminance(luminance, width, height, destination, out charsWritten, out info, options) == DecodeStatus.Success;
    }

    /// <summary>
    /// Finds and decodes every QR code in a grayscale image.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each symbol is returned once, in the order found, with where it sits in the image in <see cref="QRCodeDecodeInfo.Corners"/>.
    /// Only symbols that decode are returned. One whose content cannot be given as text (<see cref="DecodeStatus.UnmappedCharacter"/>, <see cref="DecodeStatus.UnsupportedContent"/>) is left out.
    /// A QR code drawn inside another is returned too when its modules measure from 0.15 to under 0.6 times the outer one's in the image. One outside that range can be left out, and so is any other symbol inside a symbol already read.
    /// </para>
    /// <para>
    /// The search goes on past the first symbol it reads, so it takes longer than <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, out string, out QRCodeDecodeInfo, in ImageDecodeOptions)"/> on an image of one symbol.
    /// </para>
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>The symbols read, an empty array when there is none.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check.</exception>
    public static QRCodeDecodeResult[] DecodeImageSymbols(ReadOnlySpan<byte> luminance, int width, int height, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        return QRImageDecoder.DecodeSymbols(luminance, width, height, cancellationToken, options);
    }

    /// <summary>
    /// Finds and decodes the QR codes in a grayscale image into the room you provide, as many as it holds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reads as <see cref="DecodeImageSymbols(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> does, and stops once <paramref name="destination"/> is full, so a caller who expects a number of symbols pays for no more.
    /// A full room does not say whether the image held more.
    /// </para>
    /// <para>
    /// Nothing is allocated but the texts.
    /// </para>
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Where to write the symbols read, from the start.</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>How many symbols were written.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check. The symbols read until then are left in <paramref name="destination"/>.</exception>
    [OverloadResolutionPriority(-1)]
    public static int DecodeImageSymbols(ReadOnlySpan<byte> luminance, int width, int height, Span<QRCodeDecodeResult> destination, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        return QRImageDecoder.DecodeSymbols(luminance, width, height, destination, cancellationToken, options);
    }

    /// <summary>
    /// Finds every QR code in a grayscale image and decodes its bytes.
    /// </summary>
    /// <remarks>
    /// The image is searched as <see cref="DecodeImageSymbols(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> searches it, and each symbol's bytes are read as <c>TryDecodeBytes</c> reads them.
    /// So a symbol whose content cannot be given as text, which that call leaves out, is returned here.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>The symbols read, an empty array when there is none.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check.</exception>
    public static QRCodeDecodeBytesResult[] DecodeImageSymbolsBytes(ReadOnlySpan<byte> luminance, int width, int height, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);

        QRCodeDecodeResult[] read;
        using (PayloadOutput.Bytes())
            read = QRImageDecoder.DecodeSymbols(luminance, width, height, cancellationToken, options);
        if (read.Length == 0)
            return [];
        var symbols = new QRCodeDecodeBytesResult[read.Length];
        QRCodeDecodeBytesResult.Narrow(read, symbols);
        return symbols;
    }

    /// <summary>
    /// Finds the QR codes in a grayscale image and decodes their bytes into the room you provide, as many as it holds.
    /// </summary>
    /// <remarks>
    /// Reads as <see cref="DecodeImageSymbolsBytes(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> does, and stops once <paramref name="destination"/> is full.
    /// A full room does not say whether the image held more.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Where to write the symbols read, from the start.</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>How many symbols were written.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check. The symbols read until then are left in <paramref name="destination"/>.</exception>
    [OverloadResolutionPriority(-1)]
    public static int DecodeImageSymbolsBytes(ReadOnlySpan<byte> luminance, int width, int height, Span<QRCodeDecodeBytesResult> destination, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        if (destination.IsEmpty)
            return 0;

        // The search fills a room of text results, one byte a char, which are narrowed into the caller's room
        var rented = ArrayPool<QRCodeDecodeResult>.Shared.Rent(destination.Length);
        var room = rented.AsSpan(0, destination.Length);
        room.Clear();
        var count = 0;
        try
        {
            using (PayloadOutput.Bytes())
                QRImageDecoder.DecodeSymbols(luminance, width, height, room, cancellationToken, options);
        }
        finally
        {
            // After a cancel too: the symbols read until then are the ones the room holds
            count = QRCodeDecodeBytesResult.Narrow(room, destination);
            // The room holds the texts, which the pool would otherwise keep alive
            ArrayPool<QRCodeDecodeResult>.Shared.Return(rented, clearArray: true);
        }
        return count;
    }

    /// <summary>
    /// The most characters a QR code of this version can decode to, across every error correction level and mode.
    /// Use it to size the destination of the allocation-free overloads.
    /// </summary>
    /// <param name="version">The version to measure.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the version is not a defined value.</exception>
    public static int GetMaxDecodedLength(int version)
    {
        if (version is < 1 or > 40)
            throw new ArgumentOutOfRangeException(nameof(version), $"Version must be 1 to 40, but was {version}.");

        return QRMatrixDecoder.GetMaxCharCount(version);
    }

    /// <summary>
    /// Decodes the bytes a QR code carries, as they are in the symbol, with no charset applied.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A Byte segment gives its bytes as written, a byte order mark included. Numeric and Alphanumeric segments give the ASCII bytes of their characters, and a Kanji segment the two Shift_JIS bytes of each character, whether or not JIS X 0208 assigns it.
    /// Under FNC1 the separator is the byte 0x1D, as it is U+001D in the text. ECI and Structured Append headers are not bytes. The info reports them.
    /// </para>
    /// <para>
    /// Every ECI assignment reads, and <see cref="QRCodeDecodeInfo.EciAssignment"/> names the one the bytes of the Byte and Kanji segments are under, <c>null</c> when they are under none, and the first declared when no such segment holds a byte.
    /// A designator number past the last assignment, 999999, fails with <see cref="DecodeStatus.UnsupportedContent"/>, as it does in the text calls.
    /// A symbol whose Byte and Kanji segments hold bytes under two different assignments, no ECI counting as one, fails with <see cref="DecodeStatus.UnsupportedContent"/>, because its bytes have no single reading. The text calls read such a symbol when they have a charset for each assignment.
    /// </para>
    /// <para>
    /// The parts of a Structured Append set, joined in index order, give the bytes the set was made from, also where a part ends inside a character.
    /// </para>
    /// </remarks>
    /// <param name="data">The QR code to decode.</param>
    /// <param name="bytes">The decoded bytes, or an empty array when decoding fails.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecode(QRCodeData, out string, out QRCodeDecodeInfo)"/> reports.</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    public static bool TryDecodeBytes(QRCodeData data, out byte[] bytes, out QRCodeDecodeInfo info)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));

        var size = data.GetCoreSize();
        var rented = ArrayPool<byte>.Shared.Rent(size * size);
        var maxBytes = QRMatrixDecoder.GetMaxCharCount(data.Version);
        var rentedChars = ArrayPool<char>.Shared.Rent(maxBytes);
        try
        {
            var core = rented.AsSpan(0, size * size);
            data.GetCoreData(core);
            var chars = rentedChars.AsSpan(0, maxBytes);
            DecodeStatus status;
            int written;
            // The core as it stands, as the text call decodes it. A search for its border could cut a light edge row off.
            using (PayloadOutput.Bytes())
                status = QRMatrixDecoder.DecodeMatrix(core, size, chars, out written, out info);
            bytes = status == DecodeStatus.Success ? PayloadOutput.ToArray(chars.Slice(0, written)) : [];
            return status == DecodeStatus.Success;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
            ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }
    }

    /// <summary>
    /// Decodes the bytes a module matrix carries, as <see cref="TryDecodeBytes(QRCodeData, out byte[], out QRCodeDecodeInfo)"/> reads them.
    /// </summary>
    /// <param name="modules">The matrix: one byte per module, 0 light and non-zero dark, row-major. A light quiet zone border is skipped automatically.</param>
    /// <param name="size">Side length in modules, quiet zone included.</param>
    /// <param name="bytes">The decoded bytes, or an empty array when decoding fails.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecode(ReadOnlySpan{byte}, int, out string, out QRCodeDecodeInfo)"/> reports.</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecodeBytes(ReadOnlySpan<byte> modules, int size, out byte[] bytes, out QRCodeDecodeInfo info)
    {
        var maxBytes = QRMatrixDecoder.GetMaxCharCount(40);
        var rentedChars = ArrayPool<char>.Shared.Rent(maxBytes);
        try
        {
            var chars = rentedChars.AsSpan(0, maxBytes);
            bool success;
            int written;
            using (PayloadOutput.Bytes())
                success = TryDecode(modules, size, chars, out written, out info);
            bytes = success ? PayloadOutput.ToArray(chars.Slice(0, written)) : [];
            return success;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
        }
    }

    /// <summary>
    /// Decodes the bytes a module matrix carries into the buffer you provide, as <see cref="TryDecodeBytes(QRCodeData, out byte[], out QRCodeDecodeInfo)"/> reads them.
    /// </summary>
    /// <param name="modules">The matrix: one byte per module, 0 light and non-zero dark, row-major. A light quiet zone border is skipped automatically.</param>
    /// <param name="size">Side length in modules, quiet zone included.</param>
    /// <param name="destination">Destination buffer for the decoded bytes. <see cref="GetMaxDecodedLength"/> sizes it for bytes too.</param>
    /// <param name="bytesWritten">How many bytes were written. 0 when the matrix does not decode, and <paramref name="destination"/> is then left as it was.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecode(ReadOnlySpan{byte}, int, Span{char}, out int, out QRCodeDecodeInfo)"/> reports.</param>
    /// <returns><c>true</c> when the QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecodeBytes(ReadOnlySpan<byte> modules, int size, Span<byte> destination, out int bytesWritten, out QRCodeDecodeInfo info)
    {
        // No symbol holds more bytes than the largest version, so a longer destination needs no longer buffer.
        var room = Math.Min(destination.Length, QRMatrixDecoder.GetMaxCharCount(40));
        var rentedChars = ArrayPool<char>.Shared.Rent(room);
        try
        {
            var chars = rentedChars.AsSpan(0, room);
            bool success;
            using (PayloadOutput.Bytes())
                success = TryDecode(modules, size, chars, out bytesWritten, out info);
            PayloadOutput.Narrow(chars.Slice(0, bytesWritten), destination);
            return success;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
        }
    }

    /// <summary>
    /// Finds a QR code in a grayscale image and decodes its bytes, as <see cref="TryDecodeBytes(QRCodeData, out byte[], out QRCodeDecodeInfo)"/> reads them.
    /// </summary>
    /// <remarks>
    /// The image is searched as <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, out string, out QRCodeDecodeInfo, in ImageDecodeOptions)"/> searches it, but the two calls do not judge every symbol's content alike.
    /// The bytes calls read symbols the text calls refuse, such as one under an assignment with no charset here, and refuse one whose bytes fall under two assignments, so in an image of several symbols the two calls can return different ones.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="bytes">The decoded bytes, or an empty array when decoding fails.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, out string, out QRCodeDecodeInfo, in ImageDecodeOptions)"/> reports.</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <returns><c>true</c> when a QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImageBytes(ReadOnlySpan<byte> luminance, int width, int height, out byte[] bytes, out QRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        var maxBytes = QRMatrixDecoder.GetMaxCharCount(40);
        var rentedChars = ArrayPool<char>.Shared.Rent(maxBytes);
        try
        {
            var chars = rentedChars.AsSpan(0, maxBytes);
            bool success;
            int written;
            using (PayloadOutput.Bytes())
                success = TryDecodeImage(luminance, width, height, chars, out written, out info, options);
            bytes = success ? PayloadOutput.ToArray(chars.Slice(0, written)) : [];
            return success;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
        }
    }

    /// <summary>
    /// Finds a QR code in a grayscale image and decodes its bytes into the buffer you provide, as <see cref="TryDecodeImageBytes(ReadOnlySpan{byte}, int, int, out byte[], out QRCodeDecodeInfo, in ImageDecodeOptions)"/> does.
    /// </summary>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Destination buffer for the decoded bytes. <see cref="GetMaxDecodedLength"/> sizes it for bytes too.</param>
    /// <param name="bytesWritten">How many bytes were written. 0 when the image does not decode, and <paramref name="destination"/> is then left as it was.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, Span{char}, out int, out QRCodeDecodeInfo, in ImageDecodeOptions)"/> reports.</param>
    /// <param name="options">Optional settings for the decode. <c>default</c> runs every stage (<see cref="ImageDecodeEffort.Standard"/>).</param>
    /// <returns><c>true</c> when a QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImageBytes(ReadOnlySpan<byte> luminance, int width, int height, Span<byte> destination, out int bytesWritten, out QRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        // No symbol holds more bytes than the largest version, so a longer destination needs no longer buffer.
        var room = Math.Min(destination.Length, QRMatrixDecoder.GetMaxCharCount(40));
        var rentedChars = ArrayPool<char>.Shared.Rent(room);
        try
        {
            var chars = rentedChars.AsSpan(0, room);
            bool success;
            using (PayloadOutput.Bytes())
                success = TryDecodeImage(luminance, width, height, chars, out bytesWritten, out info, options);
            PayloadOutput.Narrow(chars.Slice(0, bytesWritten), destination);
            return success;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
        }
    }

    private static bool TryDecodeCore(ReadOnlySpan<byte> core, int coreSize, out string text, out QRCodeDecodeInfo info)
    {
        char[]? rentedChars = null;
        try
        {
            // Version is known from the matrix size, so the exact character bound is too
            var version = (coreSize - 21) / 4 + 1;
            var maxChars = coreSize >= 21 && coreSize <= 177 && (coreSize - 21) % 4 == 0
                ? QRMatrixDecoder.GetMaxCharCount(version)
                : 0;

            Span<char> chars = maxChars == 0
                ? default
                : (rentedChars = ArrayPool<char>.Shared.Rent(maxChars)).AsSpan(0, maxChars);

            var status = QRMatrixDecoder.DecodeMatrix(core, coreSize, chars, out var charsWritten, out info);
            text = status == DecodeStatus.Success ? chars.Slice(0, charsWritten).ToString() : string.Empty;
            return status == DecodeStatus.Success;
        }
        finally
        {
            if (rentedChars is not null)
                ArrayPool<char>.Shared.Return(rentedChars, clearArray: false);
        }
    }

    /// <summary>
    /// Locates the core matrix inside an input that may carry a light quiet zone border.
    /// A valid QR code has dark finder-pattern corners, so the bounding box of dark modules is exactly the core area.
    /// </summary>
    private static bool TryLocateCore(ReadOnlySpan<byte> modules, int size, out int top, out int left, out int coreSize)
    {
        top = -1;
        left = size;
        coreSize = 0;
        var bottom = -1;
        var right = -1;

        // Bounding box of dark modules
        for (var y = 0; y < size; y++)
        {
            var row = modules.Slice(y * size, size);

            var rowLeft = -1;
            for (var x = 0; x < size; x++)
            {
                if (row[x] != 0)
                {
                    rowLeft = x;
                    break;
                }
            }
            if (rowLeft < 0)
                continue;

            var rowRight = rowLeft;
            for (var x = size - 1; x > rowLeft; x--)
            {
                if (row[x] != 0)
                {
                    rowRight = x;
                    break;
                }
            }

            if (top < 0)
                top = y;
            bottom = y;
            if (rowLeft < left)
                left = rowLeft;
            if (rowRight > right)
                right = rowRight;
        }

        if (top < 0)
            return false; // all light

        var width = right - left + 1;
        var height = bottom - top + 1;
        if (width != height || width < 21 || width > 177 || (width - 21) % 4 != 0)
            return false;

        coreSize = width;
        return true;
    }

    /// <summary>
    /// Copies the core window (rows are not contiguous inside the bordered input) into a contiguous buffer the matrix decoder can walk.
    /// </summary>
    private static void CopyCoreWindow(ReadOnlySpan<byte> modules, int size, int top, int left, int coreSize, Span<byte> destination)
    {
        for (var y = 0; y < coreSize; y++)
        {
            modules.Slice((top + y) * size + left, coreSize).CopyTo(destination.Slice(y * coreSize, coreSize));
        }
    }
}
