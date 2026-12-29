using System.Buffers;
using System.Runtime.CompilerServices;
using FeatherQR.Internals.BinaryDecoders;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR;

/// <summary>
/// Finds and decodes the symbols of every symbology in a grayscale image: Standard QR, Micro QR and rMQR codes in one call.
/// </summary>
/// <remarks>
/// <para>
/// Each symbol is returned once, as its own symbology, with where it sits in the image. Only symbols that decode are returned, and one that lies inside a symbol already read is left out, except a Standard QR code drawn inside another (<see cref="QRCodeDecoder.DecodeImageSymbols(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/>).
/// The Standard QR codes come first, then the Micro QR and rMQR symbols as found, then any Standard QR code that reads once those are taken out of its way.
/// </para>
/// <para>
/// The search reads Standard QR codes as <see cref="QRCodeDecoder.DecodeImageSymbols(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> does and then looks for Micro QR and rMQR symbols at every other finder of the image, so it takes longer than the read for one symbology.
/// A caller who knows the symbology of the image calls that symbology's decoder.
/// </para>
/// </remarks>
public static class SymbolDecoder
{
    /// <summary>
    /// Finds and decodes every symbol of any symbology in a grayscale image.
    /// </summary>
    /// <remarks>Allocates the array returned and the texts, and nothing else.</remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a symbol composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> Micro QR and rMQR read as their own decoders do at it, and Standard QR reads as at <see cref="ImageDecodeEffort.Standard"/>.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>The symbols read, an empty array when there is none.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check.</exception>
    public static SymbolDecodeResult[] DecodeImageSymbols(ReadOnlySpan<byte> luminance, int width, int height, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        return MixedImageDecoder.DecodeSymbols(luminance, width, height, options.Effort == ImageDecodeEffort.Fast, cancellationToken);
    }

    /// <summary>
    /// Finds and decodes the symbols of any symbology in a grayscale image into the room you provide, as many as it holds.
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
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion: the quiet zone is white by definition, and a symbol composited against black is not detected.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Where to write the symbols read, from the start.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> Micro QR and rMQR read as their own decoders do at it, and Standard QR reads as at <see cref="ImageDecodeEffort.Standard"/>.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>How many symbols were written.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check. The symbols read until then are left in <paramref name="destination"/>.</exception>
    [OverloadResolutionPriority(-1)]
    public static int DecodeImageSymbols(ReadOnlySpan<byte> luminance, int width, int height, Span<SymbolDecodeResult> destination, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        return MixedImageDecoder.DecodeSymbols(luminance, width, height, destination, options.Effort == ImageDecodeEffort.Fast, cancellationToken);
    }

    /// <summary>
    /// Finds every symbol of any symbology in a grayscale image and decodes its bytes.
    /// </summary>
    /// <remarks>
    /// The image is searched as <see cref="DecodeImageSymbols(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> searches it, and each symbol's bytes are read as <c>TryDecodeBytes</c> reads them.
    /// So a symbol whose content cannot be given as text, which that call leaves out, is returned here.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> Micro QR and rMQR read as their own decoders do at it, and Standard QR reads as at <see cref="ImageDecodeEffort.Standard"/>.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>The symbols read, an empty array when there is none.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check.</exception>
    public static SymbolDecodeBytesResult[] DecodeImageSymbolsBytes(ReadOnlySpan<byte> luminance, int width, int height, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);

        SymbolDecodeResult[] read;
        using (PayloadOutput.Bytes())
            read = MixedImageDecoder.DecodeSymbols(luminance, width, height, options.Effort == ImageDecodeEffort.Fast, cancellationToken);
        if (read.Length == 0)
            return [];
        var symbols = new SymbolDecodeBytesResult[read.Length];
        SymbolDecodeBytesResult.Narrow(read, symbols);
        return symbols;
    }

    /// <summary>
    /// Finds the symbols of any symbology in a grayscale image and decodes their bytes into the room you provide, as many as it holds.
    /// </summary>
    /// <remarks>
    /// Reads as <see cref="DecodeImageSymbolsBytes(ReadOnlySpan{byte}, int, int, in ImageDecodeOptions, CancellationToken)"/> does, and stops once <paramref name="destination"/> is full.
    /// A full room does not say whether the image held more.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels (0 = black, 255 = white), flat row-major order, width × height bytes. Transparent source pixels must be composited against white before conversion.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Where to write the symbols read, from the start.</param>
    /// <param name="options">Optional settings for the decode. At <see cref="ImageDecodeEffort.Fast"/> Micro QR and rMQR read as their own decoders do at it, and Standard QR reads as at <see cref="ImageDecodeEffort.Standard"/>.</param>
    /// <param name="cancellationToken">Stops the search between the symbols it tries. A try under way runs to its end.</param>
    /// <returns>How many symbols were written.</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is smaller than the dimensions require.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is canceled, at the next check. The symbols read until then are left in <paramref name="destination"/>.</exception>
    [OverloadResolutionPriority(-1)]
    public static int DecodeImageSymbolsBytes(ReadOnlySpan<byte> luminance, int width, int height, Span<SymbolDecodeBytesResult> destination, in ImageDecodeOptions options = default, CancellationToken cancellationToken = default)
    {
        ImageDimensions.ThrowIfLuminanceDoesNotFit(luminance, width, height);
        if (destination.IsEmpty)
            return 0;

        // The search fills a room of text results, one byte a char, which are narrowed into the caller's room
        var rented = ArrayPool<SymbolDecodeResult>.Shared.Rent(destination.Length);
        var room = rented.AsSpan(0, destination.Length);
        room.Clear();
        var count = 0;
        try
        {
            using (PayloadOutput.Bytes())
                MixedImageDecoder.DecodeSymbols(luminance, width, height, room, options.Effort == ImageDecodeEffort.Fast, cancellationToken);
        }
        finally
        {
            // After a cancel too: the symbols read until then are the ones the room holds
            count = SymbolDecodeBytesResult.Narrow(room, destination);
            // The room holds the texts, which the pool would otherwise keep alive
            ArrayPool<SymbolDecodeResult>.Shared.Return(rented, clearArray: true);
        }
        return count;
    }
}
