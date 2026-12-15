#if NET8_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;

namespace FeatherQR.Internals.ImageDecoders;

internal static partial class FinderPatternFinder
{
    // On texture as fine as a module most flagged windows are no finder, and the follow-ups cost more than everything before them:
    // each refusal is a walk that mispredicts its way out. Their first questions are asked here of two bit masks.
    //
    //   column through the window's centre         row through that column's centre run
    //   bit  0   16 rows above                      bit  0   16 pixels left
    //   bit 16   the scanned row                    bit 16   the same centre column
    //   bit 31   15 rows below                      bit 31   15 pixels right
    //
    // A set bit is a dark pixel, so the five runs around bit 16 are counts of leading and trailing bits, with no walk and no exit to predict.
    // Only what the follow-ups are certain to refuse is refused: where a run reaches the end of its mask, or a later check could
    // still take the window, they are asked as before. So the candidates are the same, bit for bit.

    /// <summary>The pixels the masks hold before the centre one, and from it on.</summary>
    private const int RefusalReach = 16;

    /// <summary>
    /// The longest window the masks are read for. A column of its length ends inside the reach wherever the row crossed its centre run, except one of 18 pixels whose two runs above the centre are a pixel each.
    /// </summary>
    internal const int LongestRefusedWindow = 18;

    /// <summary>
    /// The flagged windows of a step the follow-ups are certain to refuse, one bit each: of the <paramref name="strict"/> ones those the cross-checks refuse, of the <paramref name="crispOnly"/> ones, which no other check took, those no neighbouring row repeats.
    /// </summary>
    /// <remarks>
    /// The step's first window begins at <paramref name="starts"/> and <paramref name="ends"/>.
    /// A call of its own, because a symbol or coarse texture seldom gets here and the scan's loop would carry the code.
    /// </remarks>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static uint CertainRefusals(ref byte pixels, int width, int height, byte threshold, bool greyOn, ref short starts, ref short ends, int y, uint strict, uint crispOnly)
    {
        var refused = 0u;
        for (var bits = strict; bits != 0; bits &= bits - 1)
        {
            var lane = BitOperations.TrailingZeroCount(bits);
            refused |= (IsCertainRefusal(ref pixels, width, height, threshold, greyOn, ref Unsafe.Add(ref starts, lane), ref Unsafe.Add(ref ends, lane), y) ? 1u : 0u) << lane;
        }
        for (var bits = crispOnly; bits != 0; bits &= bits - 1)
        {
            var lane = BitOperations.TrailingZeroCount(bits);
            refused |= (IsCertainlyUnrepeated(ref pixels, width, height, threshold, Unsafe.Add(ref starts, lane), Unsafe.Add(ref ends, lane + 2), y) ? 1u : 0u) << lane;
        }
        return refused;
    }

    /// <summary>Whether the cross-checks are certain to refuse the strict window whose three dark runs begin at <paramref name="starts"/> and <paramref name="ends"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsCertainRefusal(ref byte pixels, int width, int height, byte threshold, bool greyOn, ref short starts, ref short ends, int y)
    {
        int s0 = starts, e0 = ends, s1 = Unsafe.Add(ref starts, 1), e1 = Unsafe.Add(ref ends, 1), s2 = Unsafe.Add(ref starts, 2), e2 = Unsafe.Add(ref ends, 2);
        var centreX = s1 + ((e1 - s1) >> 1);
        return e2 - s0 <= LongestRefusedWindow
            && y >= RefusalReach && y + RefusalReach <= height && centreX >= RefusalReach && centreX + RefusalReach <= width
            && MasksRefuse(ref Unsafe.Add(ref pixels, (nint)y * width + centreX), width, threshold, greyOn, e0 - s0, s1 - e0, e1 - s1, s2 - e1, e2 - s2);
    }

    /// <summary><see cref="TryCrossCheck"/> and <see cref="TryCrossCheckWholePattern"/> as far as the two masks answer them, in their order: the column, then the row through its centre.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool MasksRefuse(ref byte centre, nint width, byte threshold, bool greyOn, int q0, int q1, int q2, int q3, int q4)
    {
        var expected = q0 + q1 + q2 + q3 + q4;
        if (!RunsAround(DarkColumn(ref Unsafe.Subtract(ref centre, RefusalReach * width), width, threshold), out var r0, out var r1, out var r2, out var r3, out var r4, out var below))
            return false;
        var total = r0 + r1 + r2 + r3 + r4;
        if (!IsTotalInWindow(total, expected, acrossAxes: true))
            return true;
        var rowShiftSign = Math.Sign(LikeEdgeShift(q0, q1, q2, q3, q4, q0 + 2 * (q1 + q2 + q3) + q4));
        var ratio = MayCrossCheck(r0, r1, r2, r3, r4, total, expected, greyOn, rowShiftSign);
        var crisp = IsSmallCrispFinderRuns(q0, q1, q2, q3, q4) & IsSmallCrispFinderRuns(r0, r1, r2, r3, r4);
        if (!(ratio | crisp))
            return true;
        // A centre this tall has the rows beside its middle read in its place
        if (r2 >= 12)
            return false;

        // The cross-check's (int)centerY, from the scanned row
        var row = below - ((r2 + 1) >> 1);
        if (!RunsAround((uint)DarkWord(ref Unsafe.Add(ref centre, row * width - RefusalReach), 0, 2 * RefusalReach, threshold), out r0, out r1, out r2, out r3, out r4, out _))
            return false;
        total = r0 + r1 + r2 + r3 + r4;
        if (!IsTotalInWindow(total, expected, acrossAxes: false))
            return true;
        return !((ratio && MayCrossCheck(r0, r1, r2, r3, r4, total, expected, greyOn, rowShiftSign)) | (crisp & IsSmallCrispFinderRuns(r0, r1, r2, r3, r4)));
    }

    /// <summary>Whether <see cref="CrossCheck"/> may take a line of these runs, whose total is inside its window: the ratio, the near miss it asks the grey levels about, or like edges.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool MayCrossCheck(int r0, int r1, int r2, int r3, int r4, int total, int expectedTotal, bool greyOn, int rowShiftSign)
    {
        // The strict ratio in integers, as the window classification has it. Without branches: on texture each compare goes either way.
        var strict = total >= 7
            & Abs(2 * total - 14 * r0) < total
            & Abs(2 * total - 14 * r1) < total
            & Abs(6 * total - 14 * r2) < 3 * total
            & Abs(2 * total - 14 * r3) < total
            & Abs(2 * total - 14 * r4) < total;
        return strict
            || (greyOn && IsNearFinderRatio(r0, r1, r2, r3, r4))
            || (IsTotalInWindow(total, expectedTotal, acrossAxes: false) && IsLikeEdgeLine(r0, r1, r2, r3, r4, rowShiftSign));

        static int Abs(int value) => (value ^ (value >> 31)) - (value >> 31);
    }

    /// <summary>The dark pixels of a column, bit i the one i rows below <paramref name="top"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint DarkColumn(ref byte top, nint width, byte threshold)
    {
        // pixel - threshold borrows where the pixel is dark, so its top bit is the answer. Four rows a step.
        uint limit = threshold;
        var column = 0u;
        for (var i = 0; i < 2 * RefusalReach; i += 4)
        {
            column |= ((top - limit) >> 31
                | (Unsafe.Add(ref top, width) - limit) >> 31 << 1
                | (Unsafe.Add(ref top, 2 * width) - limit) >> 31 << 2
                | (Unsafe.Add(ref top, 3 * width) - limit) >> 31 << 3) << i;
            top = ref Unsafe.Add(ref top, 4 * width);
        }
        return column;
    }

    /// <summary>
    /// The five runs around the dark bit <see cref="RefusalReach"/> of a mask, and how many of the centre run's pixels lie <paramref name="after"/> it, itself included. False when an outer run reaches an end of the mask, where it may go on.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool RunsAround(uint mask, out int r0, out int r1, out int r2, out int r3, out int r4, out int after)
    {
        // Each half is shifted as its runs are counted: the half after the centre down to bit 0, the half before it up to bit 31.
        // A half with no bit left counts 32, past the reach.
        var high = mask >> RefusalReach;
        after = BitOperations.TrailingZeroCount(~high);
        high >>= after;
        r3 = BitOperations.TrailingZeroCount(high);
        high >>= r3;
        r4 = BitOperations.TrailingZeroCount(~high);

        var low = mask << RefusalReach;
        var before = BitOperations.LeadingZeroCount(~low);
        low <<= before;
        r1 = BitOperations.LeadingZeroCount(low);
        low <<= r1;
        r0 = BitOperations.LeadingZeroCount(~low);

        r2 = before + after;
        return after + r3 + r4 < RefusalReach & before + r1 + r0 < RefusalReach;
    }
}
#endif
