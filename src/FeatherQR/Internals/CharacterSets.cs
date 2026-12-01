#if NET8_0_OR_GREATER
// OperationStatus and Utf8, for the transcode that replaces without allocating.
using System.Buffers;
using System.Text.Unicode;
#endif
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace FeatherQR.Internals;

/// <summary>
/// Character-class predicates, alphanumeric encoding values and the UTF-8 transcode shared by all QR symbologies.
/// The Numeric and Alphanumeric alphabets are defined identically by ISO/IEC 18004 (Standard QR, Micro QR) and ISO/IEC 23941 (rMQR).
/// </summary>
internal static class CharacterSets
{
    /// <summary>
    /// Checks if a character is numeric (0-9).
    /// </summary>
    /// <param name="c">Character to check.</param>
    /// <returns>True if the character is a digit (0-9).</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsNumeric(char c) => c >= '0' && c <= '9';

    /// <summary>The UTF-8 byte order mark. <see cref="Encoding.GetPreamble"/> returns a new array on every call.</summary>
    internal static ReadOnlySpan<byte> Utf8Bom => [0xEF, 0xBB, 0xBF];

    /// <summary>
    /// Writes the UTF-8 of <paramref name="text"/> to <paramref name="destination"/>, which must hold it, and returns its length.
    /// Transcodes as <see cref="Encoding.UTF8"/> does, lone surrogates replaced, and allocates nothing on any build.
    /// </summary>
    internal static int GetUtf8Bytes(ReadOnlySpan<char> text, Span<byte> destination)
    {
#if NET8_0_OR_GREATER
        // Encoding.UTF8 allocates in each call that meets a lone surrogate. Utf8 writes the replacement itself.
        if (Utf8.FromUtf16(text, destination, out _, out var written, replaceInvalidSequences: true) != OperationStatus.Done)
            throw new ArgumentException("The destination is too short for the UTF-8 of the text.", nameof(destination));
        return written;
#else
        // The netstandard builds' Encoding allocates in each call that meets a lone surrogate, netstandard2.0 has no span overloads, and the
        // pointer overloads would be unsafe code.
        return EncodeUtf8(text, destination);
#endif
    }

    /// <summary>
    /// The length of the UTF-8 of <paramref name="text"/>, counted as <see cref="Encoding.UTF8"/> counts it, a lone surrogate as the three bytes
    /// of U+FFFD. Allocates nothing once this thread has counted a lone surrogate.
    /// A text whose count could pass <see cref="int.MaxValue"/> counts as that many, which no symbol holds.
    /// </summary>
    internal static int GetUtf8ByteCount(ReadOnlySpan<char> text)
    {
        // Three bytes a char at most. The loop below would wrap past it, and the runtime's count throws, where a sizing call must answer false.
        if (text.Length > int.MaxValue / 3)
            return int.MaxValue;
#if NETSTANDARD2_1_OR_GREATER || NET5_0_OR_GREATER
        // Encoding.UTF8 allocates a fallback buffer in each call that meets a lone surrogate. This one keeps the thread's.
        return ThreadBufferFallback.Utf8.GetByteCount(text);
#else
        // netstandard2.0's Encoder has no span overloads, and the pointer overloads would be unsafe code, so the count is the one EncodeUtf8 writes.
        // The span indexer is slow on the portable span .NET Framework runs, so this reads through refs.
        ref var start = ref MemoryMarshal.GetReference(text);
        var length = text.Length;
        var n = 0;
        var i = 0;
        while (i < length)
        {
            int c = Unsafe.Add(ref start, i);
            if (c < 0x80)
            {
                // Four ASCII chars at a time. Tried from an ASCII char only, since from any other it would fail at every one.
                if (i + 4 <= length && (Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<char, byte>(ref Unsafe.Add(ref start, i))) & 0xFF80FF80FF80FF80UL) == 0)
                {
                    n += 4;
                    i += 4;
                }
                else
                {
                    n++;
                    i++;
                }
                continue;
            }
            if (c < 0x800)
            {
                n += 2;
            }
            else if (c is >= 0xD800 and <= 0xDBFF && i + 1 < length && Unsafe.Add(ref start, i + 1) is >= (char)0xDC00 and <= (char)0xDFFF)
            {
                n += 4;
                i++;
            }
            else
            {
                // Every other char, a lone surrogate as U+FFFD among them
                n += 3;
            }
            i++;
        }
        return n;
#endif
    }

    /// <summary>
    /// Writes the UTF-8 of <paramref name="text"/> by hand, as <see cref="Encoding.UTF8"/> writes it with a lone surrogate replaced by U+FFFD, and returns its length.
    /// Micro QR writes its payloads with it on every build: they are at most 15 bytes, where <see cref="Encoding"/>'s fixed dispatch cost dominates.
    /// </summary>
    internal static int EncodeUtf8(ReadOnlySpan<char> text, Span<byte> utf8)
    {
#if !NET8_0_OR_GREATER
        // The span indexers are slow on the portable span .NET Framework runs, so the netstandard builds write through refs when three bytes
        // a char fit, which holds any text's UTF-8. The narrowing reads the chars as a little-endian machine lays them out.
        if (BitConverter.IsLittleEndian && utf8.Length / 3 >= text.Length)
            return EncodeUtf8ThroughRefs(text, utf8);
#endif
        var n = 0;
        for (var i = 0; i < text.Length; i++)
        {
            int c = text[i];
            if (c < 0x80)
            {
                utf8[n++] = (byte)c;
            }
            else if (c < 0x800)
            {
                utf8[n++] = (byte)(0xC0 | (c >> 6));
                utf8[n++] = (byte)(0x80 | (c & 0x3F));
            }
            else if (c is >= 0xD800 and <= 0xDFFF)
            {
                // surrogate range: a valid high+low pair encodes a supplementary
                // code point (U+10000..U+10FFFF) as 4 bytes
                if (c <= 0xDBFF && i + 1 < text.Length && text[i + 1] is >= (char)0xDC00 and <= (char)0xDFFF)
                {
                    var cp = 0x10000 + ((c - 0xD800) << 10) + (text[i + 1] - 0xDC00);
                    i++;
                    utf8[n++] = (byte)(0xF0 | (cp >> 18));
                    utf8[n++] = (byte)(0x80 | ((cp >> 12) & 0x3F));
                    utf8[n++] = (byte)(0x80 | ((cp >> 6) & 0x3F));
                    utf8[n++] = (byte)(0x80 | (cp & 0x3F));
                }
                else
                {
                    // A lone surrogate becomes U+FFFD, as Encoding.UTF8 writes it.
                    utf8[n++] = 0xEF;
                    utf8[n++] = 0xBF;
                    utf8[n++] = 0xBD;
                }
            }
            else
            {
                utf8[n++] = (byte)(0xE0 | (c >> 12));
                utf8[n++] = (byte)(0x80 | ((c >> 6) & 0x3F));
                utf8[n++] = (byte)(0x80 | (c & 0x3F));
            }
        }
        return n;
    }

#if !NET8_0_OR_GREATER
    /// <summary><see cref="EncodeUtf8"/> through refs, into a destination of three bytes a char, on a little-endian machine.</summary>
    private static int EncodeUtf8ThroughRefs(ReadOnlySpan<char> text, Span<byte> utf8)
    {
        ref var src = ref MemoryMarshal.GetReference(text);
        ref var dst = ref MemoryMarshal.GetReference(utf8);
        var length = text.Length;
        var n = 0;
        var i = 0;
        while (i < length)
        {
            int c = Unsafe.Add(ref src, i);
            if (c < 0x80)
            {
                // Four ASCII chars at a time, narrowed to four bytes. Tried from an ASCII char only, since from any other it would fail at every one.
                if (i + 4 <= length)
                {
                    var word = Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<char, byte>(ref Unsafe.Add(ref src, i)));
                    if ((word & 0xFF80FF80FF80FF80UL) == 0)
                    {
                        var pairs = word | (word >> 8);
                        Unsafe.WriteUnaligned(ref Unsafe.Add(ref dst, n), (uint)((pairs & 0xFFFF) | ((pairs >> 16) & 0xFFFF0000)));
                        n += 4;
                        i += 4;
                        continue;
                    }
                }
                Unsafe.Add(ref dst, n++) = (byte)c;
                i++;
                continue;
            }

            if (c < 0x800)
            {
                Unsafe.Add(ref dst, n++) = (byte)(0xC0 | (c >> 6));
                Unsafe.Add(ref dst, n++) = (byte)(0x80 | (c & 0x3F));
            }
            else if (c is >= 0xD800 and <= 0xDFFF)
            {
                if (c <= 0xDBFF && i + 1 < length && Unsafe.Add(ref src, i + 1) is >= (char)0xDC00 and <= (char)0xDFFF)
                {
                    var cp = 0x10000 + ((c - 0xD800) << 10) + (Unsafe.Add(ref src, i + 1) - 0xDC00);
                    i++;
                    Unsafe.Add(ref dst, n++) = (byte)(0xF0 | (cp >> 18));
                    Unsafe.Add(ref dst, n++) = (byte)(0x80 | ((cp >> 12) & 0x3F));
                    Unsafe.Add(ref dst, n++) = (byte)(0x80 | ((cp >> 6) & 0x3F));
                    Unsafe.Add(ref dst, n++) = (byte)(0x80 | (cp & 0x3F));
                }
                else
                {
                    // A lone surrogate becomes U+FFFD, as Encoding.UTF8 writes it.
                    Unsafe.Add(ref dst, n++) = 0xEF;
                    Unsafe.Add(ref dst, n++) = 0xBF;
                    Unsafe.Add(ref dst, n++) = 0xBD;
                }
            }
            else
            {
                Unsafe.Add(ref dst, n++) = (byte)(0xE0 | (c >> 12));
                Unsafe.Add(ref dst, n++) = (byte)(0x80 | ((c >> 6) & 0x3F));
                Unsafe.Add(ref dst, n++) = (byte)(0x80 | (c & 0x3F));
            }
            i++;
        }
        return n;
    }
#endif

    /// <summary>
    /// ASCII lookup table for alphanumeric character validation and encoding.
    /// Index: ASCII code (0-127) Value: Encoding value (0-44) or -1 if not alphanumeric Based on ISO/IEC 18004 Section 7.4.3.
    /// </summary>
    private static ReadOnlySpan<sbyte> alphanumericLookup => [
        // 0-31: Control characters (invalid)
        -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, // 0-9
        -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, // 10-19
        -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, // 20-29
        -1, -1,                                 // 30-31

        // 32-47: Space and special characters
        36,    // 32: ' '
        -1,    // 33: '!'
        -1,    // 34: '"'
        -1,    // 35: '#'
        37,    // 36: '$'
        38,    // 37: '%'
        -1,    // 38: '&'
        -1,    // 39: '''
        -1,    // 40: '('
        -1,    // 41: ')'
        39,    // 42: '*'
        40,    // 43: '+'
        -1,    // 44: ','
        41,    // 45: '-'
        42,    // 46: '.'
        43,    // 47: '/'

        // 48-57: Digits 0-9
        0,     // 48: '0'
        1,     // 49: '1'
        2,     // 50: '2'
        3,     // 51: '3'
        4,     // 52: '4'
        5,     // 53: '5'
        6,     // 54: '6'
        7,     // 55: '7'
        8,     // 56: '8'
        9,     // 57: '9'

        // 58-64: Colon and others
        44,    // 58: ':'
        -1,    // 59: ';'
        -1,    // 60: '<'
        -1,    // 61: '='
        -1,    // 62: '>'
        -1,    // 63: '?'
        -1,    // 64: '@'

        // 65-90: Letters A-Z
        10,    // 65: 'A'
        11,    // 66: 'B'
        12,    // 67: 'C'
        13,    // 68: 'D'
        14,    // 69: 'E'
        15,    // 70: 'F'
        16,    // 71: 'G'
        17,    // 72: 'H'
        18,    // 73: 'I'
        19,    // 74: 'J'
        20,    // 75: 'K'
        21,    // 76: 'L'
        22,    // 77: 'M'
        23,    // 78: 'N'
        24,    // 79: 'O'
        25,    // 80: 'P'
        26,    // 81: 'Q'
        27,    // 82: 'R'
        28,    // 83: 'S'
        29,    // 84: 'T'
        30,    // 85: 'U'
        31,    // 86: 'V'
        32,    // 87: 'W'
        33,    // 88: 'X'
        34,    // 89: 'Y'
        35,    // 90: 'Z'

        // 91-127: Invalid
        -1,    // 91: '['
        -1,    // 92: '\'
        -1,    // 93: ']'
        -1,    // 94: '^'
        -1,    // 95: '_'
        -1,    // 96: '`'
        -1,    // 97: 'a'
        -1,    // 98: 'b'
        -1,    // 99: 'c'
        -1,    // 100: 'd'
        -1,    // 101: 'e'
        -1,    // 102: 'f'
        -1,    // 103: 'g'
        -1,    // 104: 'h'
        -1,    // 105: 'i'
        -1,    // 106: 'j'
        -1,    // 107: 'k'
        -1,    // 108: 'l'
        -1,    // 109: 'm'
        -1,    // 110: 'n'
        -1,    // 111: 'o'
        -1,    // 112: 'p'
        -1,    // 113: 'q'
        -1,    // 114: 'r'
        -1,    // 115: 's'
        -1,    // 116: 't'
        -1,    // 117: 'u'
        -1,    // 118: 'v'
        -1,    // 119: 'w'
        -1,    // 120: 'x'
        -1,    // 121: 'y'
        -1,    // 122: 'z'
        -1,    // 123: '{'
        -1,    // 124: '|'
        -1,    // 125: '}'
        -1,    // 126: '~'
        -1     // 127: DEL
    ];

    /// <summary>
    /// Checks if a character is valid in alphanumeric mode.
    /// Valid characters: 0-9, A-Z, space, $%*+-./:
    /// </summary>
    /// <param name="c">Character to check.</param>
    /// <returns>True if valid alphanumeric character.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsAlphanumeric(char c)
    {
        return c < alphanumericLookup.Length && alphanumericLookup[c] >= 0;
    }

    /// <summary>
    /// The alphanumeric values of ASCII 0-127, -1 outside the alphabet, for writers that check a step at once: indexed by c &amp; 0x7F, with
    /// c &gt; 0x7F checked apart, a -1 among a step's values sets every bit above the 6 a value 0-44 uses.
    /// </summary>
    internal static ReadOnlySpan<sbyte> AlphanumericValues => alphanumericLookup;

    /// <summary>
    /// The alphanumeric values of ASCII 0-127 as bytes, 0 outside the alphabet, for writers whose caller validated it: indexed by c &amp; 0x7F, so the access needs no bounds check.
    /// </summary>
    /// <remarks>Unsigned rather than <see cref="AlphanumericValues"/>, because sign-extending the loads made the callers' code longer.</remarks>
    internal static ReadOnlySpan<byte> AlphanumericByteValues =>
    [
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        36, 0, 0, 0, 37, 38, 0, 0, 0, 0, 39, 40, 0, 41, 42, 43,
        0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 44, 0, 0, 0, 0, 0,
        0, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24,
        25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    ];

    /// <summary>Whether every char is a digit, for the writers' debug checks.</summary>
    internal static bool AreAllNumeric(ReadOnlySpan<char> chars)
    {
        foreach (var c in chars)
        {
            if (!IsNumeric(c))
                return false;
        }
        return true;
    }

    /// <summary>Whether every char is in the alphanumeric alphabet, for the writers' debug checks.</summary>
    internal static bool AreAllAlphanumeric(ReadOnlySpan<char> chars)
    {
        foreach (var c in chars)
        {
            if (!IsAlphanumeric(c))
                return false;
        }
        return true;
    }

    /// <summary>The value of the three digits from char <paramref name="i"/> on, 0-999. The char after them must be readable.</summary>
    /// <remarks>
    /// One ulong holds four 16-bit UTF-16 lanes, so a single 64-bit multiply turns a 3-digit group into its value.
    ///
    ///   chunk = 4 chars, unaligned 8-byte read. "1234" lays out little-endian as
    ///           lanes  '1' | '2' | '3' | '4'
    ///   chunk - 0x0030_0030_0030_0030 subtracts '0' from every lane:
    ///           lanes   1  |  2  |  3  |  4
    ///   * (100 &lt;&lt; 32 | 10 &lt;&lt; 16 | 1): the partial products
    ///           d0*100&lt;&lt;32, d1*10&lt;&lt;32, d2*1&lt;&lt;32
    ///   all land in bit window [32..47], so that window holds d0*100 + d1*10 + d2.
    ///   The group value is &lt;= 999 &lt; 2^10 (mask 0x3FF). Lower lanes cannot carry into the window, and every product of the 4th lane lands at bit 48+ or overflows out of the 64-bit register, so its value never matters.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int NumericGroup(ref char c, int i)
    {
        if (BitConverter.IsLittleEndian)
        {
            var chunk = Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<char, byte>(ref Unsafe.Add(ref c, i)));
            return (int)(((chunk - 0x0030_0030_0030_0030UL) * ((100UL << 32) | (10UL << 16) | 1UL)) >> 32) & 0x3FF;
        }

        // Big-endian runtimes: the lane layout above does not hold, and reversing the whole ulong would also swap the bytes inside each 16-bit lane, so the group math is scalar.
        // IsLittleEndian is a JIT-time constant, so this branch vanishes from little-endian code.
        return Unsafe.Add(ref c, i) * 100 + Unsafe.Add(ref c, i + 1) * 10 + Unsafe.Add(ref c, i + 2) - 5328; // folded bias: 5328 = '0' * 111
    }

    /// <summary>
    /// Validates if text can be encoded in ISO-8859-1.
    /// ISO-8859-1 supports U+0000 to U+00FF only.
    /// </summary>
    /// <param name="textSpan">The char span to check for ISO-8859-1-only characters.</param>
    public static bool IsValidISO88591(ReadOnlySpan<char> textSpan)
    {
        // Four chars a ulong, sixteen ORed together, so the high bytes are tested once a block. The mask is the same in every 16-bit lane,
        // so byte order does not matter. A vector loop would read a hardware flag, which only a kernel's own files may do. The offsets
        // step a char reference, since a byte offset in an int would wrap past 2^30 chars.
        const ulong HighBytes = 0xFF00FF00FF00FF00UL;
        ref var start = ref MemoryMarshal.GetReference(textSpan);
        var length = textSpan.Length;
        var i = 0;
        for (; i <= length - 16; i += 16)
        {
            ref var block = ref Unsafe.As<char, byte>(ref Unsafe.Add(ref start, i));
            var bits = Unsafe.ReadUnaligned<ulong>(ref block)
                | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref block, 8))
                | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref block, 16))
                | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref block, 24));
            if ((bits & HighBytes) != 0)
                return false;
        }
        for (; i <= length - 4; i += 4)
        {
            if ((Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<char, byte>(ref Unsafe.Add(ref start, i))) & HighBytes) != 0)
                return false;
        }
        for (; i < length; i++)
        {
            if (Unsafe.Add(ref start, i) > 0xFF)
                return false;
        }
        return true;
    }

    /// <summary>
    /// Gets the encoding value for an alphanumeric character.
    /// </summary>
    /// <param name="c">Alphanumeric character.</param>
    /// <returns>Encoding value (0-44).</returns>
    /// <exception cref="ArgumentException">If character is not alphanumeric.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetAlphanumericValue(char c)
    {
        if (c >= alphanumericLookup.Length)
            throw new ArgumentException($"Character '{c}' is not alphanumeric.", nameof(c));

        var value = alphanumericLookup[c];
        if (value < 0)
            throw new ArgumentException($"Character '{c}' is not alphanumeric.", nameof(c));

        return value;
    }
}
