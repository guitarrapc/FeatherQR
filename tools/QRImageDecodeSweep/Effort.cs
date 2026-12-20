using FeatherQR;

namespace QRImageDecodeSweep;

/// <summary>The effort every image decode of this library reads at in a run, set by <c>--effort</c>.</summary>
internal static class Effort
{
    public static ImageDecodeOptions Options { get; private set; }

    /// <summary>Takes <c>--effort standard|fast</c> out of the arguments. False, with a message, when the value is neither or the option is given twice.</summary>
    public static bool TryTake(ref string[] args, out string? error)
    {
        error = null;
        var at = Array.IndexOf(args, "--effort");
        if (at < 0)
            return true;
        // The names only: an enum parse also takes "+1" and "Standard,Fast", which would run at Fast
        var value = at + 1 < args.Length ? args[at + 1] : "";
        ImageDecodeEffort? effort = value.Equals("standard", StringComparison.OrdinalIgnoreCase) ? ImageDecodeEffort.Standard
            : value.Equals("fast", StringComparison.OrdinalIgnoreCase) ? ImageDecodeEffort.Fast
            : null;
        if (effort is null)
        {
            error = $"--effort takes standard or fast; got '{value}'";
            return false;
        }
        args = [.. args.Take(at), .. args.Skip(at + 2)];
        // A second one would stay in the arguments, where a command reads it as its output directory
        if (Array.IndexOf(args, "--effort") >= 0)
        {
            error = "--effort is given more than once";
            return false;
        }
        Options = new ImageDecodeOptions { Effort = effort.Value };
        return true;
    }
}
