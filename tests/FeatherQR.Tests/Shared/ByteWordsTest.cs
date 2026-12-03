using System.Buffers.Binary;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The eight-bytes-a-word operations the scalar image kernels are built on, each held to the same operation on single bytes.
/// Every pair of byte values sits in every byte of the word, beside neighbours that would borrow or carry into it if a step leaked across bytes.
/// </summary>
public class ByteWordsTest
{
    private static readonly byte[] Neighbours = [0, 1, 127, 128, 129, 254, 255];

    private static ulong Word(int value, int lane, byte neighbour)
    {
        var word = 0ul;
        for (var i = 0; i < 8; i++)
            word |= (ulong)(i == lane ? (byte)value : (byte)(neighbour + 37 * i)) << (8 * i);
        return word;
    }

    private static byte Byte(ulong word, int i) => (byte)(word >> (8 * i));

    [Test]
    public async Task LessThan_Below_Min_Max_AgreeWithEveryByte()
    {
        string? first = null;
        var checkedPairs = 0L;
        for (var a = 0; a < 256; a++)
        {
            for (var b = 0; b < 256; b++)
            {
                var addend = ByteWords.BelowAddend((byte)b);
                for (var lane = 0; lane < 8; lane++)
                {
                    foreach (var neighbour in Neighbours)
                    {
                        var left = Word(a, lane, neighbour);
                        var right = Word(b, lane, (byte)~neighbour);
                        var lessThan = ByteWords.LessThan(left, right);
                        var below = ByteWords.Below(left, addend, b >= 128);
                        var min = ByteWords.Min(left, right);
                        var max = ByteWords.Max(left, right);
                        for (var i = 0; i < 8; i++)
                        {
                            var l = Byte(left, i);
                            var r = Byte(right, i);
                            if (((lessThan >> (8 * i + 7)) & 1) != (l < r ? 1ul : 0ul))
                                first ??= DescribeFailure("LessThan");
                            if (((below >> (8 * i + 7)) & 1) != (l < b ? 1ul : 0ul))
                                first ??= DescribeFailure("Below");
                            if (Byte(min, i) != Math.Min(l, r))
                                first ??= DescribeFailure("Min");
                            if (Byte(max, i) != Math.Max(l, r))
                                first ??= DescribeFailure("Max");

                            string DescribeFailure(string operation) =>
                                $"{operation}: a={a}, b={b}, lane {lane}, neighbour {neighbour}, byte {i}";
                        }
                        if ((lessThan & ~ByteWords.High) != 0 || (below & ~ByteWords.High) != 0)
                            first ??= $"bits other than the top ones: a={a}, b={b}, lane {lane}";
                        checkedPairs++;
                    }
                }
            }
        }
        await Assert.That(first).IsNull();
        await Assert.That(checkedPairs).IsEqualTo(256L * 256 * 8 * Neighbours.Length);
    }

    [Test]
    public async Task Gather_Spread_SumBytes_AgreeWithEveryByte()
    {
        string? first = null;
        var random = new Random(20261203);
        for (var trial = 0; trial < 200_000; trial++)
        {
            var bytes = new byte[8];
            random.NextBytes(bytes);
            if (trial < 256)
                bytes.AsSpan().Fill((byte)trial);
            var word = BinaryPrimitives.ReadUInt64LittleEndian(bytes);
            var topBits = word & ByteWords.High;

            var gathered = 0ul;
            var spread = 0ul;
            var sum = 0;
            for (var i = 0; i < 8; i++)
            {
                if ((bytes[i] & 0x80) != 0)
                {
                    gathered |= 1ul << i;
                    spread |= 0xFFul << (8 * i);
                }
                sum += bytes[i];
            }
            if (ByteWords.Gather(topBits) != gathered)
                first ??= $"Gather {word:X16}";
            if (ByteWords.Spread(topBits) != spread)
                first ??= $"Spread {word:X16}";
            if (ByteWords.SumBytes(word) != sum)
                first ??= $"SumBytes {word:X16}";
        }
        await Assert.That(first).IsNull();
    }

    [Test]
    public async Task Read_Write_KeepTheFirstByteLow()
    {
        byte[] bytes = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        await Assert.That(ByteWords.Read(ref bytes[1])).IsEqualTo(0x0908070605040302ul);
        ByteWords.Write(ref bytes[0], 0x1122334455667788ul);
        await Assert.That(bytes.SequenceEqual(new byte[] { 0x88, 0x77, 0x66, 0x55, 0x44, 0x33, 0x22, 0x11, 9 })).IsTrue();
    }
}
