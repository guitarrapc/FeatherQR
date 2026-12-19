using BenchmarkDotNet.Configs;

/// <summary>
/// Compares <see cref="ImageDecodeEffort.Fast"/> with <see cref="ImageDecodeEffort.Standard"/> on camera frames with no symbol, a clear symbol, and a dim label only Standard reads.
/// </summary>
/// <remarks>
/// Fast pays off on a frame that does not read. On the dim label it reads nothing and runs every stage it keeps, so it takes longer than Standard, which reads.
/// The every-symbology rows search for Micro QR and rMQR at the finders Standard QR leaves unread, so a miss costs more there.
/// </remarks>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class ImageDecodeEffortEndToEnd
{
    private static readonly ImageDecodeOptions Fast = new() { Effort = ImageDecodeEffort.Fast };

    private byte[] _luminance = default!;
    private int _width;
    private int _height;
    private char[] _chars = default!;
    private readonly SymbolDecodeResult[] _first = new SymbolDecodeResult[1];

    [Params("none-gradient", "none-noise", "v6-4px", "dim-label")]
    public string Shape { get; set; } = default!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        (_luminance, _width, _height) = Shape switch
        {
            "none-gradient" => NoSymbol(noise: false),
            "none-noise" => NoSymbol(noise: true),
            "v6-4px" => Clear(QRCodeGenerator.Create("https://github.com/guitarrapc/FeatherQR".AsSpan(), QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(6) }), 4),
            "dim-label" => DimLabel(QRCodeGenerator.Create("FQR 2.0 DIM REGION".AsSpan(), QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(3) }), 4f),
            _ => throw new ArgumentOutOfRangeException(nameof(Shape), Shape, "unknown shape"),
        };
        _chars = new char[QRCodeDecoder.GetMaxDecodedLength(40)];

        // A shape whose reads move would go on being measured as another case.
        var expected = Shape switch { "v6-4px" => (true, true), "dim-label" => (true, false), _ => (false, false) };
        if ((QR_Standard(), QR_Fast()) != expected || (Symbols_Standard() == 1, Symbols_Fast() == 1) != expected)
            throw new InvalidOperationException($"shape {Shape}: the efforts no longer read it as expected");
    }

    [Benchmark(Baseline = true, Description = "QR, Standard"), BenchmarkCategory("1_QR")]
    public bool QR_Standard() => QRCodeDecoder.TryDecodeImage(_luminance, _width, _height, _chars, out _, out _);

    [Benchmark(Description = "QR, Fast"), BenchmarkCategory("1_QR")]
    public bool QR_Fast() => QRCodeDecoder.TryDecodeImage(_luminance, _width, _height, _chars, out _, out _, Fast);

    [Benchmark(Baseline = true, Description = "Every symbology, room 1, Standard"), BenchmarkCategory("2_Symbols")]
    public int Symbols_Standard() => SymbolDecoder.DecodeImageSymbols(_luminance, _width, _height, _first);

    [Benchmark(Description = "Every symbology, room 1, Fast"), BenchmarkCategory("2_Symbols")]
    public int Symbols_Fast() => SymbolDecoder.DecodeImageSymbols(_luminance, _width, _height, _first, Fast);

    private const int FrameWidth = 1280;
    private const int FrameHeight = 720;

    private static (byte[], int, int) NoSymbol(bool noise)
    {
        var luminance = new byte[FrameWidth * FrameHeight];
        var state = 777u;
        for (var y = 0; y < FrameHeight; y++)
        {
            for (var x = 0; x < FrameWidth; x++)
            {
                state = state * 1664525u + 1013904223u;
                luminance[y * FrameWidth + x] = noise ? (byte)(state >> 24) : (byte)(255 * (x + y) / (FrameWidth + FrameHeight));
            }
        }
        return (luminance, FrameWidth, FrameHeight);
    }

    // Black on white at whole-pixel modules, in the middle of a white frame
    private static (byte[], int, int) Clear(QRCodeData qr, int pixelsPerModule)
    {
        var luminance = new byte[FrameWidth * FrameHeight];
        luminance.AsSpan().Fill(255);
        var side = qr.Size * pixelsPerModule;
        var left = (FrameWidth - side) / 2;
        var top = (FrameHeight - side) / 2;
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                if (qr[y / pixelsPerModule, x / pixelsPerModule])
                    luminance[(top + y) * FrameWidth + left + x] = 0;
            }
        }
        return (luminance, FrameWidth, FrameHeight);
    }

    // The left half lit, the right half dim with the label in it: ink and paper 18 apart, the surround as dark as the ink, anti-aliased at 4 x 4 samples a pixel
    private static (byte[], int, int) DimLabel(QRCodeData qr, float pixelsPerModule)
    {
        const byte Lit = 200, DimSurround = 2, DimInk = 2, DimPaper = 20;
        const int samples = 4;
        var extent = qr.Size * pixelsPerModule;
        var region = (int)MathF.Ceiling(extent + 16 * pixelsPerModule);
        var width = 2 * region;
        var height = region;
        var luminance = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (x < region)
                {
                    luminance[y * width + x] = Lit;
                    continue;
                }
                var sum = 0;
                for (var sy = 0; sy < samples; sy++)
                {
                    for (var sx = 0; sx < samples; sx++)
                    {
                        var column = (x + (sx + 0.5f) / samples - region - region / 2f + extent / 2f) / pixelsPerModule;
                        var row = (y + (sy + 0.5f) / samples - region / 2f + extent / 2f) / pixelsPerModule;
                        var onLabel = column >= 0 && row >= 0 && column < qr.Size && row < qr.Size;
                        sum += !onLabel ? DimSurround : qr[(int)row, (int)column] ? DimInk : DimPaper;
                    }
                }
                luminance[y * width + x] = (byte)MathF.Round(sum / (float)(samples * samples));
            }
        }
        return (luminance, width, height);
    }
}
