using ZXingCpp;

namespace QRInteropFixtures;

/// <summary>
/// The calls into the pinned ZXingCpp package that do work in native code, each holding the objects it passes through the call.
/// </summary>
/// <remarks>
/// The package pins the pixels for the length of a read and keeps its native objects in safe handles, which each call holds.
/// The holds stay because a package that held neither showed it as a reader's counts changing from run to run of one build, and as a creator dying in native code (qrcode-test-fixtures.md, Lessons learned).
/// </remarks>
internal static class ZXingCppCalls
{
    /// <summary>Every symbol <paramref name="reader"/> finds in <paramref name="pixels"/>.</summary>
    /// <param name="rowStride">Bytes from one row to the next where that is more than the row's pixels, or 0.</param>
    public static Barcode[] Read(BarcodeReader reader, byte[] pixels, int width, int height, ImageFormat format = ImageFormat.Lum, int rowStride = 0)
    {
        var results = reader.Read(pixels, width, height, format, rowStride);
        GC.KeepAlive(reader);
        return results;
    }

    /// <summary>The symbol <paramref name="creator"/> writes for <paramref name="text"/>.</summary>
    public static Barcode Create(BarcodeCreator creator, string text)
    {
        var barcode = creator.From(text);
        GC.KeepAlive(creator);
        return barcode;
    }

    /// <summary>The symbol <paramref name="creator"/> writes for <paramref name="bytes"/>.</summary>
    public static Barcode Create(BarcodeCreator creator, byte[] bytes)
    {
        var barcode = creator.From(bytes);
        GC.KeepAlive(creator);
        return barcode;
    }

    /// <summary><paramref name="barcode"/> drawn as <paramref name="options"/> say.</summary>
    public static Image ToImage(Barcode barcode, WriterOptions options)
    {
        var image = barcode.ToImage(options);
        GC.KeepAlive(options);
        GC.KeepAlive(barcode);
        return image;
    }
}
