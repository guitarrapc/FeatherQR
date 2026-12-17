using System.Numerics;
using System.Runtime.InteropServices;

namespace FeatherQR.Tests;

/// <summary>
/// The random source of one fuzz case: xoshiro256** over a state that SplitMix64 spreads from the run's seed, the target's name and the case's index.
/// </summary>
/// <remarks>
/// Not <see cref="Random"/> with a seed: its seeded generator gives related sequences for related seeds and the same one for a seed and its negative, and cases are seeded by consecutive indexes.
/// </remarks>
internal sealed class FuzzRandom
{
    private ulong _s0, _s1, _s2, _s3;

    public FuzzRandom(long seed, string target, long index)
    {
        // Not string.GetHashCode: that differs from process to process.
        var name = 14695981039346656037ul;
        foreach (var c in target)
            name = (name ^ c) * 1099511628211ul;

        // Each input passes through the mixer before the next joins it, so two different (seed, target, index) do not reach one state by cancelling out.
        var state = (ulong)seed;
        state = SplitMix64(ref state) ^ name;
        state = SplitMix64(ref state) ^ (ulong)index;
        _s0 = SplitMix64(ref state);
        _s1 = SplitMix64(ref state);
        _s2 = SplitMix64(ref state);
        _s3 = SplitMix64(ref state);
    }

    private static ulong SplitMix64(ref ulong state)
    {
        var z = state += 0x9E3779B97F4A7C15ul;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9ul;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBul;
        return z ^ (z >> 31);
    }

    private ulong NextUInt64()
    {
        var result = BitOperations.RotateLeft(_s1 * 5, 7) * 9;
        var t = _s1 << 17;
        _s2 ^= _s0;
        _s3 ^= _s1;
        _s1 ^= _s2;
        _s0 ^= _s3;
        _s2 ^= t;
        _s3 = BitOperations.RotateLeft(_s3, 45);
        return result;
    }

    /// <summary>A value from 0 up to, not including, <paramref name="exclusiveMax"/>. 0 when that is 0 or less.</summary>
    public int Next(int exclusiveMax) => exclusiveMax <= 0 ? 0 : (int)Below((ulong)exclusiveMax);

    /// <summary>A value from <paramref name="min"/> up to, not including, <paramref name="exclusiveMax"/>. <paramref name="min"/> when the range is empty.</summary>
    public int Next(int min, int exclusiveMax) => exclusiveMax <= min ? min : (int)(min + (long)Below((ulong)((long)exclusiveMax - min)));

    public void NextBytes(Span<byte> bytes)
    {
        while (bytes.Length >= 8)
        {
            MemoryMarshal.Write(bytes, NextUInt64());
            bytes = bytes[8..];
        }
        for (var rest = NextUInt64(); bytes.Length > 0; rest >>= 8, bytes = bytes[1..])
            bytes[0] = (byte)rest;
    }

    // The high half of a 64 x 64 product, with the draws that would favour some values thrown away.
    private ulong Below(ulong range)
    {
        var high = Math.BigMul(NextUInt64(), range, out var low);
        if (low < range)
        {
            var threshold = (0ul - range) % range;
            while (low < threshold)
                high = Math.BigMul(NextUInt64(), range, out low);
        }
        return high;
    }
}
