using System.Buffers;
using System.Runtime.CompilerServices;
using FeatherQR.Internals.BinaryDecoders;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;

namespace FeatherQR;

/// <summary>
/// Micro QR code decoder based on ISO/IEC 18004. Decodes Micro QR module matrices back into text, including Reed-Solomon error correction.
/// </summary>
/// <remarks>
/// Reads Numeric, Alphanumeric and Byte mode across M1 to M4, and Kanji in M3 and M4.
/// Micro QR has no ECI, so a Byte segment is read as UTF-8 when the bytes are valid UTF-8, as Shift_JIS when they are well formed Shift_JIS that ISO-8859-1 text would not hold and hold no C0 control character but tab, CR and LF, and as ISO-8859-1 otherwise.
/// Kanji is mapped through JIS X 0208, so a cell outside that repertoire fails the whole Micro QR code with <see cref="DecodeStatus.UnmappedCharacter"/> rather than substituting a replacement character.
/// The bytes calls, <see cref="TryDecodeBytes(MicroQRCodeData, out byte[], out MicroQRCodeDecodeInfo)"/> and its overloads, give the bytes as written instead, for the caller to convert.
/// Image scanning reads screen images, scans and camera photographs, including rotation, mirroring, inverted colors, scaling and mild perspective.
/// It is a separate entry point, and <see cref="QRCodeDecoder"/> keeps scanning Standard QR only.
/// </remarks>
public static class MicroQRCodeDecoder
{
    /// <summary>
    /// Decodes the text from a Micro QR code.
    /// </summary>
    /// <param name="data">The Micro QR code to decode.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    public static bool TryDecode(MicroQRCodeData data, out string text)
        => TryDecode(data, out text, out _);

    /// <summary>
    /// Decodes the text from a Micro QR code and reports what it found.
    /// </summary>
    /// <param name="data">The Micro QR code to decode.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    public static bool TryDecode(MicroQRCodeData data, out string text, out MicroQRCodeDecodeInfo info)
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
    /// <param name="info">What the attempt found: status, version, level, mask and corrections.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecode(ReadOnlySpan<byte> modules, int size, out string text, out MicroQRCodeDecodeInfo info)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), $"Matrix size must be positive: got {size}.");
        // long arithmetic: size is caller-controlled and size² overflows int at 46341
        if (modules.Length < (long)size * size)
            throw new ArgumentException($"Module buffer too small: required {(long)size * size}, got {modules.Length}", nameof(modules));

        if (!TryLocateCore(modules, size, out var top, out var left, out var coreSize))
        {
            text = string.Empty;
            info = new MicroQRCodeDecodeInfo(DecodeStatus.InvalidMatrix, 0, default, -1, 0);
            return false;
        }

        if (coreSize == size)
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
    /// <param name="charsWritten">How many characters were written. It is 0 when the matrix does not decode, though <paramref name="destination"/> may still hold the characters read before the failure.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecode(ReadOnlySpan<byte> modules, int size, Span<char> destination, out int charsWritten, out MicroQRCodeDecodeInfo info)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), $"Matrix size must be positive: got {size}.");
        // long arithmetic: size is caller-controlled and size² overflows int at 46341
        if (modules.Length < (long)size * size)
            throw new ArgumentException($"Module buffer too small: required {(long)size * size}, got {modules.Length}", nameof(modules));

        if (!TryLocateCore(modules, size, out var top, out var left, out var coreSize))
        {
            charsWritten = 0;
            info = new MicroQRCodeDecodeInfo(DecodeStatus.InvalidMatrix, 0, default, -1, 0);
            return false;
        }

        if (coreSize == size)
            return MicroQRMatrixDecoder.DecodeMatrix(modules.Slice(0, size * size), coreSize, destination, out charsWritten, out info) == DecodeStatus.Success;

        // Micro QR cores are at most 17×17 = 289 modules, small enough for the stack.
        Span<byte> core = stackalloc byte[17 * 17].Slice(0, coreSize * coreSize);
        CopyCoreWindow(modules, size, top, left, coreSize, core);
        return MicroQRMatrixDecoder.DecodeMatrix(core, coreSize, destination, out charsWritten, out info) == DecodeStatus.Success;
    }

    /// <summary>
    /// Finds and decodes a Micro QR code in a grayscale image.
    /// </summary>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a Micro QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="text">Decoded text, or an empty string when decoding fails.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success where the symbol sits in the image (Corners).</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <returns><c>true</c> when a Micro QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImage(ReadOnlySpan<byte> luminance, int width, int height, out string text, out MicroQRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        char[]? rentedChars = null;
        try
        {
            // Version is unknown until detection completes, so size for the maximum
            var maxChars = MicroQRMatrixDecoder.GetMaxCharCount(MicroQRVersion.M4);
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
    /// Finds and decodes a Micro QR code in a grayscale image, writing into the buffer you provide without allocating.
    /// </summary>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a Micro QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Destination buffer for decoded characters. Use <see cref="GetMaxDecodedLength"/> to size it.</param>
    /// <param name="charsWritten">How many characters were written. It is 0 when the image does not decode, though <paramref name="destination"/> may still hold text from an attempt that was not kept.</param>
    /// <param name="info">What the attempt found: status, version, level, mask and corrections, and on success where the symbol sits in the image (Corners).</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <returns><c>true</c> when a Micro QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImage(ReadOnlySpan<byte> luminance, int width, int height, Span<char> destination, out int charsWritten, out MicroQRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);

        return MicroQRImageDecoder.DecodeLuminance(luminance, width, height, destination, out charsWritten, out info, options, StandardQRFinders.AreSymbolFinders) == DecodeStatus.Success;
    }

    /// <summary>
    /// Finds and decodes every Micro QR code in a grayscale image.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each symbol is returned once, in the order found, with where it sits in the image in <see cref="MicroQRCodeDecodeInfo.Corners"/>.
    /// Only symbols that decode are returned. One whose content cannot be given as text (<see cref="DecodeStatus.UnmappedCharacter"/>) is left out, and so is one that lies inside a symbol already read.
    /// </para>
    /// <para>
    /// The search goes on past the first symbol it reads, so it takes longer than <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, out string, out MicroQRCodeDecodeInfo, in ImageDecodeOptions)"/> on an image of one symbol.
    /// </para>
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a Micro QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>The symbols read, an empty array when there is none.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check.</exception>
    public static MicroQRCodeDecodeResult[] DecodeImageSymbols(ReadOnlySpan<byte> luminance, int width, int height, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        return MicroQRImageDecoder.DecodeSymbols(luminance, width, height, cancellationToken, options, StandardQRFinders.AreSymbolFinders);
    }

    /// <summary>
    /// Finds and decodes the Micro QR codes in a grayscale image into the room you provide, as many as it holds.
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
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a Micro QR code composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Where to write the symbols read, from the start.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>How many symbols were written.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check. The symbols read until then are left in <paramref name="destination"/>.</exception>
    [OverloadResolutionPriority(-1)]
    public static int DecodeImageSymbols(ReadOnlySpan<byte> luminance, int width, int height, Span<MicroQRCodeDecodeResult> destination, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        return MicroQRImageDecoder.DecodeSymbols(luminance, width, height, destination, cancellationToken, options, StandardQRFinders.AreSymbolFinders);
    }

    /// <summary>
    /// Finds every Micro QR code in a grayscale image and decodes its bytes.
    /// </summary>
    /// <remarks>
    /// The image is searched as <see cref="DecodeImageSymbols(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> searches it, and each symbol's bytes are read as <c>TryDecodeBytes</c> reads them.
    /// So a symbol whose content cannot be given as text, which that call leaves out, is returned here.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>The symbols read, an empty array when there is none.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check.</exception>
    public static MicroQRCodeDecodeBytesResult[] DecodeImageSymbolsBytes(ReadOnlySpan<byte> luminance, int width, int height, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);

        MicroQRCodeDecodeResult[] read;
        using (PayloadOutput.Bytes())
            read = MicroQRImageDecoder.DecodeSymbols(luminance, width, height, cancellationToken, options, StandardQRFinders.AreSymbolFinders);
        if (read.Length == 0)
            return [];
        var symbols = new MicroQRCodeDecodeBytesResult[read.Length];
        MicroQRCodeDecodeBytesResult.Narrow(read, symbols);
        return symbols;
    }

    /// <summary>
    /// Finds the Micro QR codes in a grayscale image and decodes their bytes into the room you provide, as many as it holds.
    /// </summary>
    /// <remarks>
    /// Reads as <see cref="DecodeImageSymbolsBytes(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> does, and stops once <paramref name="destination"/> is full.
    /// A full room does not say whether the image held more.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Where to write the symbols read, from the start.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>How many symbols were written.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check. The symbols read until then are left in <paramref name="destination"/>.</exception>
    [OverloadResolutionPriority(-1)]
    public static int DecodeImageSymbolsBytes(ReadOnlySpan<byte> luminance, int width, int height, Span<MicroQRCodeDecodeBytesResult> destination, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        if (destination.IsEmpty)
            return 0;

        // The search fills a room of text results, one byte a char, which are narrowed into the caller's room
        var rented = ArrayPool<MicroQRCodeDecodeResult>.Shared.Rent(destination.Length);
        var room = rented.AsSpan(0, destination.Length);
        room.Clear();
        var count = 0;
        try
        {
            using (PayloadOutput.Bytes())
                MicroQRImageDecoder.DecodeSymbols(luminance, width, height, room, cancellationToken, options, StandardQRFinders.AreSymbolFinders);
        }
        finally
        {
            // After a cancel too: the symbols read until then are the ones the room holds
            count = MicroQRCodeDecodeBytesResult.Narrow(room, destination);
            // The room holds the texts, which the pool would otherwise keep alive
            ArrayPool<MicroQRCodeDecodeResult>.Shared.Return(rented, clearArray: true);
        }
        return count;
    }

    /// <summary>
    /// The most characters a Micro QR code of this version can decode to, across every error correction level and mode.
    /// Use it to size the destination of the allocation-free overloads.
    /// </summary>
    /// <param name="version">The version to measure.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the version is not a defined value.</exception>
    public static int GetMaxDecodedLength(MicroQRVersion version)
    {
        if ((uint)((int)version - 1) > 3)
            throw new ArgumentOutOfRangeException(nameof(version), $"Version must be M1 to M4, but was {(int)version}.");

        return MicroQRMatrixDecoder.GetMaxCharCount(version);
    }

    /// <summary>
    /// Decodes the bytes a Micro QR code carries, as they are in the symbol, with no charset applied.
    /// </summary>
    /// <remarks>
    /// A Byte segment gives its bytes as written, a byte order mark included, where the text calls guess their charset (Micro QR has no ECI to declare one).
    /// Numeric and Alphanumeric segments give the ASCII bytes of their characters, and a Kanji segment the two Shift_JIS bytes of each character, whether or not JIS X 0208 assigns it.
    /// </remarks>
    /// <param name="data">The Micro QR code to decode.</param>
    /// <param name="bytes">The decoded bytes, or an empty array when decoding fails.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecode(MicroQRCodeData, out string, out MicroQRCodeDecodeInfo)"/> reports.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    public static bool TryDecodeBytes(MicroQRCodeData data, out byte[] bytes, out MicroQRCodeDecodeInfo info)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));

        var size = data.GetCoreSize();
        var rented = ArrayPool<byte>.Shared.Rent(size * size);
        var maxBytes = MicroQRMatrixDecoder.GetMaxCharCount(data.Version);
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
                status = MicroQRMatrixDecoder.DecodeMatrix(core, size, chars, out written, out info);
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
    /// Decodes the bytes a module matrix carries, as <see cref="TryDecodeBytes(MicroQRCodeData, out byte[], out MicroQRCodeDecodeInfo)"/> reads them.
    /// </summary>
    /// <param name="modules">The matrix: one byte per module, 0 light and non-zero dark, row-major. A light quiet zone border is skipped automatically.</param>
    /// <param name="size">Side length in modules, quiet zone included.</param>
    /// <param name="bytes">The decoded bytes, or an empty array when decoding fails.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecode(ReadOnlySpan{byte}, int, out string, out MicroQRCodeDecodeInfo)"/> reports.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecodeBytes(ReadOnlySpan<byte> modules, int size, out byte[] bytes, out MicroQRCodeDecodeInfo info)
    {
        var maxBytes = MicroQRMatrixDecoder.GetMaxCharCount(MicroQRVersion.M4);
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
    /// Decodes the bytes a module matrix carries into the buffer you provide, as <see cref="TryDecodeBytes(MicroQRCodeData, out byte[], out MicroQRCodeDecodeInfo)"/> reads them.
    /// </summary>
    /// <param name="modules">The matrix: one byte per module, 0 light and non-zero dark, row-major. A light quiet zone border is skipped automatically.</param>
    /// <param name="size">Side length in modules, quiet zone included.</param>
    /// <param name="destination">Destination buffer for the decoded bytes. <see cref="GetMaxDecodedLength"/> sizes it for bytes too.</param>
    /// <param name="bytesWritten">How many bytes were written. 0 when the matrix does not decode, and <paramref name="destination"/> is then left as it was.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecode(ReadOnlySpan{byte}, int, Span{char}, out int, out MicroQRCodeDecodeInfo)"/> reports.</param>
    /// <returns><c>true</c> when the Micro QR code decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is not positive.</exception>
    public static bool TryDecodeBytes(ReadOnlySpan<byte> modules, int size, Span<byte> destination, out int bytesWritten, out MicroQRCodeDecodeInfo info)
    {
        // No symbol holds more bytes than the largest version, so a longer destination needs no longer buffer.
        var room = Math.Min(destination.Length, MicroQRMatrixDecoder.GetMaxCharCount(MicroQRVersion.M4));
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
    /// Finds a Micro QR code in a grayscale image and decodes its bytes, as <see cref="TryDecodeBytes(MicroQRCodeData, out byte[], out MicroQRCodeDecodeInfo)"/> reads them.
    /// </summary>
    /// <remarks>
    /// The image is searched as <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, out string, out MicroQRCodeDecodeInfo, in ImageDecodeOptions)"/> searches it, but the two calls do not judge every symbol's content alike.
    /// The bytes calls read symbols the text calls refuse, such as one holding a Kanji cell outside JIS X 0208, so in an image of several symbols the two calls can return different ones.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="bytes">The decoded bytes, or an empty array when decoding fails.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, out string, out MicroQRCodeDecodeInfo, in ImageDecodeOptions)"/> reports.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <returns><c>true</c> when a Micro QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImageBytes(ReadOnlySpan<byte> luminance, int width, int height, out byte[] bytes, out MicroQRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        var maxBytes = MicroQRMatrixDecoder.GetMaxCharCount(MicroQRVersion.M4);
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
    /// Finds a Micro QR code in a grayscale image and decodes its bytes into the buffer you provide, as <see cref="TryDecodeImageBytes(ReadOnlySpan{byte}, int, int, out byte[], out MicroQRCodeDecodeInfo, in ImageDecodeOptions)"/> does.
    /// </summary>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Destination buffer for the decoded bytes. <see cref="GetMaxDecodedLength"/> sizes it for bytes too.</param>
    /// <param name="bytesWritten">How many bytes were written. 0 when the image does not decode, and <paramref name="destination"/> is then left as it was.</param>
    /// <param name="info">What the attempt to read the bytes found, in the fields <see cref="TryDecodeImage(ReadOnlySpan{byte}, int, int, Span{char}, out int, out MicroQRCodeDecodeInfo, in ImageDecodeOptions)"/> reports.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> the search of a finder ends with the grids around a computed grid that lies on the symbol and does not read.</param>
    /// <returns><c>true</c> when a Micro QR code was found and decoded.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static bool TryDecodeImageBytes(ReadOnlySpan<byte> luminance, int width, int height, Span<byte> destination, out int bytesWritten, out MicroQRCodeDecodeInfo info, in ImageDecodeOptions options = default)
    {
        // No symbol holds more bytes than the largest version, so a longer destination needs no longer buffer.
        var room = Math.Min(destination.Length, MicroQRMatrixDecoder.GetMaxCharCount(MicroQRVersion.M4));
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

    private static bool TryDecodeCore(ReadOnlySpan<byte> core, int coreSize, out string text, out MicroQRCodeDecodeInfo info)
    {
        char[]? rentedChars = null;
        try
        {
            var version = MicroQRConstants.VersionFromSize(coreSize);
            var maxChars = version == 0 ? 0 : MicroQRMatrixDecoder.GetMaxCharCount(version);

            Span<char> chars = maxChars == 0
                ? default
                : (rentedChars = ArrayPool<char>.Shared.Rent(maxChars)).AsSpan(0, maxChars);

            var status = MicroQRMatrixDecoder.DecodeMatrix(core, coreSize, chars, out var charsWritten, out info);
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
    /// Locates the core inside an input that may carry a light border, uniform or not.
    /// The timing patterns run along core row 0 and column 0 with dark modules at even positions, and a core's side is odd,
    /// so they end dark at both far corners. With the finder at the origin, the dark bounding box is the core, and it must be a Micro QR size.
    /// </summary>
    private static bool TryLocateCore(ReadOnlySpan<byte> modules, int size, out int top, out int left, out int coreSize)
    {
        top = -1;
        left = size;
        coreSize = 0;
        var right = -1;
        var bottom = -1;
        for (var y = 0; y < size; y++)
        {
            var row = modules.Slice(y * size, size);
            // First dark module in the row (netstandard2.0 has no IndexOfAnyExcept).
            var first = -1;
            for (var x = 0; x < size; x++)
            {
                if (row[x] != 0)
                {
                    first = x;
                    break;
                }
            }
            if (first < 0)
                continue;
            if (top < 0)
                top = y;
            bottom = y;
            if (first < left)
                left = first;
            for (var x = size - 1; x > right; x--)
            {
                if (row[x] != 0)
                {
                    right = x;
                    break;
                }
            }
        }

        if (top < 0)
            return false; // all light

        var width = right - left + 1;
        if (width != bottom - top + 1 || MicroQRConstants.VersionFromSize(width) == 0)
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
