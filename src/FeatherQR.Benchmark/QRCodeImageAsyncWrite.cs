using System.Text;
using BenchmarkDotNet.Configs;

/// <summary>
/// The async writes against their synchronous twins, both into a MemoryStream, whose async write completes at once.
/// What differs is the async layer alone: the pooled buffer the image is encoded into, the copy into it, and the task.
///
/// Shapes, each a category with the synchronous call as its baseline:
///   Png_Url  : a URL, version 3, at 512 px
///   Png_V40  : version 40 at 1,024 px
///   Svg_Url  : the URL as SVG
///   Svg_V40  : version 40 as SVG, a document that outgrows the buffer's first rental
/// </summary>
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class QRCodeImageAsyncWrite
{
    private const string Url = "https://github.com/guitarrapc/FeatherQR";

    private QRCodeData _url = default!;
    private QRCodeData _v40 = default!;
    private readonly MemoryStream _stream = new(capacity: 8 * 1024 * 1024);

    [GlobalSetup]
    public void Setup()
    {
        _url = QRCodeGenerator.Create(Url, QREccLevel.M);
        _v40 = QRCodeGenerator.Create(BuildDeterministicText(2900), QREccLevel.L);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Png_Url")]
    public void Png_Url_Sync() => new QRCodeImageBuilder(_url).WithSize(512, 512).SaveTo(Rewound());

    [Benchmark, BenchmarkCategory("Png_Url")]
    public Task Png_Url_Async() => new QRCodeImageBuilder(_url).WithSize(512, 512).SaveToAsync(Rewound());

    [Benchmark(Baseline = true), BenchmarkCategory("Png_V40")]
    public void Png_V40_Sync() => new QRCodeImageBuilder(_v40).WithSize(1024, 1024).SaveTo(Rewound());

    [Benchmark, BenchmarkCategory("Png_V40")]
    public Task Png_V40_Async() => new QRCodeImageBuilder(_v40).WithSize(1024, 1024).SaveToAsync(Rewound());

    [Benchmark(Baseline = true), BenchmarkCategory("Svg_Url")]
    public void Svg_Url_Sync() => new QRCodeImageBuilder(_url).WithSize(512, 512).SaveToSvg(Rewound());

    [Benchmark, BenchmarkCategory("Svg_Url")]
    public Task Svg_Url_Async() => new QRCodeImageBuilder(_url).WithSize(512, 512).SaveToSvgAsync(Rewound());

    [Benchmark(Baseline = true), BenchmarkCategory("Svg_V40")]
    public void Svg_V40_Sync() => new QRCodeImageBuilder(_v40).WithSize(1024, 1024).SaveToSvg(Rewound());

    [Benchmark, BenchmarkCategory("Svg_V40")]
    public Task Svg_V40_Async() => new QRCodeImageBuilder(_v40).WithSize(1024, 1024).SaveToSvgAsync(Rewound());

    // One stream reused, so neither side pays for growing it
    private MemoryStream Rewound()
    {
        _stream.Position = 0;
        return _stream;
    }

    private static string BuildDeterministicText(int length)
    {
        var sb = new StringBuilder(length);
        var rng = new Random(42);
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,:/?&=-_";
        for (var i = 0; i < length; i++)
        {
            sb.Append(alphabet[rng.Next(alphabet.Length)]);
        }
        return sb.ToString();
    }
}
