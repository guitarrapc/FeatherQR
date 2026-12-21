using FeatherQR;

namespace QRImageDecodeSweep;

/// <summary>The effort every image decode of this library reads at in a run, set by <c>--effort</c>.</summary>
internal static class Effort
{
    public static ImageDecodeOptions Options { get; private set; }

    /// <summary>Takes <c>--effort standard|fast</c> out of the arguments. False, with a message, when the value is neither, or the option is given twice or spelt another way.</summary>
    public static bool TryTake(ref string[] args, out string? error)
    {
        error = null;
        var effort = ImageDecodeEffort.Standard;
        var at = Array.IndexOf(args, "--effort");
        if (at >= 0)
        {
            // The names only: an enum parse also takes "+1" and "Standard,Fast", which would run at Fast
            var value = at + 1 < args.Length ? args[at + 1] : "";
            if (value.Equals("fast", StringComparison.OrdinalIgnoreCase))
                effort = ImageDecodeEffort.Fast;
            else if (!value.Equals("standard", StringComparison.OrdinalIgnoreCase))
            {
                error = $"--effort takes standard or fast; got '{value}'";
                return false;
            }
            args = [.. args.Take(at), .. args.Skip(at + 2)];
        }
        // A second one, or another spelling such as --effort=fast or --Effort, would stay in the arguments, where a command reads it as its output directory
        var stray = Array.Find(args, static a => a.StartsWith("--effort", StringComparison.OrdinalIgnoreCase));
        if (stray is not null)
        {
            error = $"--effort is given once, in lower case, with its value after a space; got '{stray}'";
            return false;
        }
        Options = new ImageDecodeOptions { Effort = effort };
        return true;
    }
}
