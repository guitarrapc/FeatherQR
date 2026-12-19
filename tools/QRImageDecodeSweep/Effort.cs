using FeatherQR;

namespace QRImageDecodeSweep;

/// <summary>The effort every image decode of this library reads at in a run, set by <c>--effort</c>.</summary>
internal static class Effort
{
    public static ImageDecodeOptions Options { get; private set; }

    /// <summary>Takes <c>--effort standard|fast</c> out of the arguments. False, with a message, when the value is neither.</summary>
    public static bool TryTake(ref string[] args, out string? error)
    {
        error = null;
        var at = Array.IndexOf(args, "--effort");
        if (at < 0)
            return true;
        // A number parses as an effort too, and a typo must not pass for a run at the default
        if (at + 1 >= args.Length || !Enum.TryParse<ImageDecodeEffort>(args[at + 1], ignoreCase: true, out var effort) || !Enum.IsDefined(effort) || char.IsDigit(args[at + 1][0]))
        {
            error = $"--effort takes standard or fast; got '{(at + 1 < args.Length ? args[at + 1] : "")}'";
            return false;
        }
        Options = new ImageDecodeOptions { Effort = effort };
        args = [.. args.Take(at), .. args.Skip(at + 2)];
        return true;
    }
}
