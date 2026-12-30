namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Estimates whether the symbol at a finder extends past a length along one of the finder's axes.
/// </summary>
/// <remarks>
/// <para>
/// After the seven-module finder and its one-module separator, Micro QR has at most 9 modules along either axis.
/// Standard QR has at least 13 along either axis. The width of rMQR gives it at least 19.
/// </para>
/// <para>
/// The walk goes along each axis direction in steps, in a band as wide as the finder. A run of light steps is the gap the symbol ends at.
/// The walk gives no answer off the image, on axes too short to sample, or when consecutive nearly dark steps suggest shadowed paper.
/// </para>
/// <para>
/// A step is sampled at most a pixel apart along both axes, so on large modules its samples grow with the square of the module's length in pixels. They are counted only until the step's side of both shares is certain.
/// A large module is not sampled more sparsely, because a step whose share lies near a limit could then change the answer.
/// </para>
/// </remarks>
internal static class FinderExtentProbe
{
    /// <summary>Half the band's width across the walk, in modules: the finder's own half-width.</summary>
    private const float HalfBand = 3.5f;

    /// <summary>
    /// Start inside the separator so the walk can catch a narrow gap beside a tilted finder.
    /// </summary>
    private const float Start = 4.25f;

    /// <summary>Dark pixels a step needs, as a share, to count as dark.</summary>
    private const float DarkShare = 0.25f;

    /// <summary>Count of consecutive light steps required to distinguish a gap from a single light module.</summary>
    private const int GapSteps = 3;

    /// <summary>Dark share from which two steps in a row are taken for shadowed paper.</summary>
    private const float ShadeShare = 0.9f;

    /// <summary>Samples of one line across the band whose offsets are held at a time. A longer line, on modules over 73 pixels, is taken in pieces.</summary>
    private const int MaxOffsets = 512;

    /// <summary>
    /// Estimates whether the symbol at the finder centred on (<paramref name="centerX"/>, <paramref name="centerY"/>) extends at least <paramref name="modules"/> modules past the separator along one of the directions of <paramref name="axes"/>.
    /// <see langword="false"/> where no direction does, and where the walk cannot tell.
    /// </summary>
    public static bool ExtendsBeyond(in ImageView image, float centerX, float centerY, in OrientationCandidate axes, int modules)
    {
        return Extends(image, centerX, centerY, axes.UX, axes.UY, axes.VX, axes.VY, modules)
            || Extends(image, centerX, centerY, -axes.UX, -axes.UY, axes.VX, axes.VY, modules)
            || Extends(image, centerX, centerY, axes.VX, axes.VY, axes.UX, axes.UY, modules)
            || Extends(image, centerX, centerY, -axes.VX, -axes.VY, axes.UX, axes.UY, modules);
    }

    /// <summary>
    /// One direction: (<paramref name="ux"/>, <paramref name="uy"/>) is a module along the walk in pixels, (<paramref name="vx"/>, <paramref name="vy"/>) a module across it.
    /// </summary>
    private static bool Extends(in ImageView image, float centerX, float centerY, float ux, float uy, float vx, float vy, int modules)
    {
        var luminance = image.Luminance;
        int width = image.Width, height = image.Height;
        var threshold = image.Threshold;
        var alongLength = (float)Math.Sqrt(ux * ux + uy * uy);
        var acrossLength = (float)Math.Sqrt(vx * vx + vy * vy);
        if (alongLength < 0.5f || acrossLength < 0.5f)
            return false;

        // At most a pixel apart along and across, two and fourteen samples a step at least
        var alongStep = Math.Min(1f / alongLength, 0.25f);
        var acrossStep = Math.Min(1f / acrossLength, 0.5f);
        // Every line across the band has its samples at the same offsets from its middle
        var firstAcross = -HalfBand + acrossStep * 0.5f;
        var acrossCount = Samples(firstAcross, HalfBand, acrossStep, out var lastAcross);
        Span<float> offsets = stackalloc float[2 * MaxOffsets];
        var piece = Math.Min(acrossCount, MaxOffsets);
        var offsetsX = offsets.Slice(0, piece);
        var offsetsY = offsets.Slice(MaxOffsets, piece);
        var inOnePiece = piece == acrossCount;
        if (inOnePiece)
            FillOffsets(firstAcross, acrossStep, vx, vy, offsetsX, offsetsY);

        var lastStep = 2 * modules + 1;
        var shadeSteps = 2 * modules;
        // Credit the light before the walk so a short gap on the finder's side can end it.
        var lightRun = 1;
        var previousShaded = false;
        for (var step = 0; step <= lastStep; step++)
        {
            var from = Start + step * 0.5f;
            var to = from + 0.5f;
            var firstAlong = from + alongStep * 0.5f;
            var lines = Samples(firstAlong, to, alongStep, out var lastAlong);
            // Off the image inside the modules the walk cannot tell, inside a light run the symbol has ended.
            if (!Holds(width, centerX, firstAlong * ux, lastAlong * ux, firstAcross * vx, lastAcross * vx)
                || !Holds(height, centerY, firstAlong * uy, lastAlong * uy, firstAcross * vy, lastAcross * vy))
                return false;

            var total = lines * acrossCount;
            var darkFrom = FewestOfShare(DarkShare, total);
            var shadedFrom = FewestOfShare(ShadeShare, total);
            int dark = 0, left = total;
            var across = firstAcross;
            for (var done = 0; done < acrossCount && !IsDecided(dark, left, darkFrom, shadedFrom); done += piece)
            {
                var count = Math.Min(piece, acrossCount - done);
                if (!inOnePiece)
                    across = FillOffsets(across, acrossStep, vx, vy, offsetsX.Slice(0, count), offsetsY.Slice(0, count));
                for (var along = firstAlong; along < to; along += alongStep)
                {
                    dark += CountDark(luminance, width, threshold, centerX + along * ux, centerY + along * uy, offsetsX.Slice(0, count), offsetsY.Slice(0, count));
                    left -= count;
                    if (IsDecided(dark, left, darkFrom, shadedFrom))
                        break;
                }
            }

            var shaded = dark >= shadedFrom;
            if (dark < darkFrom)
            {
                if (++lightRun == GapSteps)
                    return false;
            }
            else
            {
                lightRun = 0;
                if (step > 0 && step < shadeSteps && shaded && previousShaded)
                    return false;
            }
            previousShaded = shaded;
        }
        return true;
    }

    /// <summary>The samples from <paramref name="first"/> up to <paramref name="end"/>, <paramref name="step"/> apart, and the last of them. The sums are the ones the lines are walked by, so the count is theirs to the last digit.</summary>
    private static int Samples(float first, float end, float step, out float last)
    {
        var count = 0;
        last = first;
        for (var at = first; at < end; at += step)
        {
            last = at;
            count++;
        }
        return count;
    }

    /// <summary>The pixel offsets of the samples from <paramref name="across"/> on. Returns where the next piece starts.</summary>
    private static float FillOffsets(float across, float acrossStep, float vx, float vy, Span<float> offsetsX, Span<float> offsetsY)
    {
        for (var i = 0; i < offsetsX.Length; i++)
        {
            offsetsX[i] = across * vx;
            offsetsY[i] = across * vy;
            across += acrossStep;
        }
        return across;
    }

    /// <summary>
    /// Whether every sample of a step falls on the image along one side. A coordinate rises or falls all the way along the walk and all the way across it, so the four outer samples hold the others between them.
    /// </summary>
    private static bool Holds(int size, float center, float firstAlong, float lastAlong, float firstAcross, float lastAcross)
    {
        return IsOn(center + firstAlong + firstAcross, size) && IsOn(center + firstAlong + lastAcross, size)
            && IsOn(center + lastAlong + firstAcross, size) && IsOn(center + lastAlong + lastAcross, size);

        static bool IsOn(float coordinate, int size) => coordinate >= 0f && Math.Floor(coordinate) < size;
    }

    /// <summary>The fewest of <paramref name="total"/> samples that are at least <paramref name="share"/> of them.</summary>
    private static int FewestOfShare(float share, int total)
    {
        // The estimate can be one off either way. The share as a step compares it decides
        var count = (int)(share * total);
        while (count > 0 && (count - 1) / (float)total >= share)
            count--;
        while (count / (float)total < share)
            count++;
        return count;
    }

    /// <summary>Whether the <paramref name="left"/> samples not counted yet can no longer take <paramref name="dark"/> over either limit.</summary>
    private static bool IsDecided(int dark, int left, int darkFrom, int shadedFrom)
        => dark >= shadedFrom || dark + left < darkFrom || (dark >= darkFrom && dark + left < shadedFrom);

    /// <summary>The dark pixels of a line at the offsets from (<paramref name="x"/>, <paramref name="y"/>). Every one of them is on the image (<see cref="Holds"/>).</summary>
    private static int CountDark(ReadOnlySpan<byte> luminance, int width, byte threshold, float x, float y, ReadOnlySpan<float> offsetsX, ReadOnlySpan<float> offsetsY)
    {
        offsetsY = offsetsY.Slice(0, offsetsX.Length);
        var dark = 0;
        for (var i = 0; i < offsetsX.Length; i++)
        {
            // Without a branch: on a symbol's modules it would be mispredicted at every edge
            var pixel = luminance[PixelIndex.Inside(y + offsetsY[i]) * width + PixelIndex.Inside(x + offsetsX[i])];
            dark += (int)((uint)(pixel - threshold) >> 31);
        }
        return dark;
    }
}
