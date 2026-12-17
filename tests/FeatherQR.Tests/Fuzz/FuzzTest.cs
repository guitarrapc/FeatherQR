using System.Text;

namespace FeatherQR.Tests;

/// <summary>
/// Properties every input must keep, held over random cases: what a caller cannot have planned for, where the other tests hold the cases someone thought of.
/// </summary>
/// <remarks>
/// Each test is one target of <see cref="FuzzRun"/>. A failing case names the seed and its index, and that pair in the environment runs the case alone.
/// The seed is new every run. A case count is sized for the test suite, and the fuzz workflow runs the same targets by time.
/// </remarks>
public partial class FuzzTest
{
    private const char CharGuard = '\uA5A5';
    private const byte ByteGuard = 0xA5;
    private const int Guard = 16;

    [Test]
    public void StandardQrStream() => FuzzRun.Run("standardqr-stream", 3000, StandardQrStreamCase, "decoded", "refused", "image");

    [Test]
    public void MicroQrStream() => FuzzRun.Run("microqr-stream", 1200, MicroQrStreamCase, "decoded", "refused", "image");

    [Test]
    public void RmQrStream() => FuzzRun.Run("rmqr-stream", 600, RmQrStreamCase, "decoded", "refused", "image");

    [Test]
    public void RoundTrip() => FuzzRun.Run("roundtrip", 6000, RoundTripCase, "standard qr text", "micro qr text", "rmqr text", "standard qr bytes", "micro qr bytes", "rmqr bytes", "refused", "structured append");

    [Test]
    public void SerializedForm() => FuzzRun.Run("serialized-form", 5000, SerializedFormCase, "restored", "refused");

    [Test]
    public void ImageWriter() => FuzzRun.Run("image-writer", 1000, ImageWriterCase, "written", "refused", "short destination");

    [Test]
    public void DamagedImage() => FuzzRun.Run("damaged-image", 80, DamagedImageCase, "read", "bad dimensions");

    [Test]
    public void LuminanceConversion() => FuzzRun.Run("luminance", 4000, LuminanceCase, "converted", "refused");

    /// <summary>An array of <paramref name="length"/> usable elements with guard elements on both sides.</summary>
    private static T[] Guarded<T>(int length, T guard)
    {
        var array = new T[length + 2 * Guard];
        array.AsSpan().Fill(guard);
        return array;
    }

    /// <summary>Whether a call that was given the middle <paramref name="length"/> elements left the guards alone.</summary>
    private static bool Intact<T>(T[] array, int length, T guard) where T : IEquatable<T>
        => array.AsSpan(0, Guard).IndexOfAnyExcept(guard) < 0 && array.AsSpan(Guard + length).IndexOfAnyExcept(guard) < 0;

    private static string Escape(string text)
    {
        var escaped = new StringBuilder();
        foreach (var c in text.Length > 60 ? text[..60] : text)
            escaped.Append(c is >= ' ' and < '\u007F' and not '\\' ? c.ToString() : $"\\u{(int)c:X4}");
        return escaped.ToString();
    }

    private static string Hex(ReadOnlySpan<byte> bytes) => bytes.Length <= 96 ? Convert.ToHexString(bytes) : $"{Convert.ToHexString(bytes[..96])}... ({bytes.Length} bytes)";

    /// <summary>Whether every surrogate in the text has its pair, so the text can come back from a symbol.</summary>
    private static bool IsWellFormed(string text)
    {
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i]))
            {
                if (i + 1 >= text.Length || !char.IsLowSurrogate(text[i + 1]))
                    return false;
                i++;
            }
            else if (char.IsLowSurrogate(text[i]))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Whether a symbol of the text reads it back: every surrogate has its pair, and no U+FEFF leads it.
    /// A reader takes a leading U+FEFF for a byte order mark and drops it, as the encoder's design records.
    /// </summary>
    private static bool ReadsBack(string text) => IsWellFormed(text) && !text.StartsWith('﻿');

    private static bool IsLatin1(string text) => !text.AsSpan().ContainsAnyExceptInRange('\0', 'ÿ');

    /// <summary>A text of one character class, or of all of them mixed: digits, alphanumeric, ASCII, Latin-1, kana and kanji, pairs, lone surrogates, any code unit.</summary>
    private static string RandomText(FuzzRandom random, int maxLength)
    {
        var length = random.Next(8) == 0 ? random.Next(maxLength + 1) : random.Next(Math.Min(maxLength, 40) + 1);
        var text = new StringBuilder(length);
        var kind = random.Next(9);
        const string Alphanumeric = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:";
        while (text.Length < length)
        {
            switch (kind == 8 ? random.Next(8) : kind)
            {
                case 0: text.Append((char)('0' + random.Next(10))); break;
                case 1: text.Append(Alphanumeric[random.Next(Alphanumeric.Length)]); break;
                case 2: text.Append((char)random.Next(0x20, 0x7F)); break;
                case 3: text.Append((char)random.Next(0x00, 0x100)); break;
                case 4: text.Append((char)(random.Next(3) switch { 0 => random.Next(0x3041, 0x3094), 1 => random.Next(0x4E00, 0x9FA0), _ => random.Next(0xFF61, 0xFFA0) })); break;
                case 5: text.Append(char.ConvertFromUtf32(random.Next(0x1F300, 0x1F650))); break;
                case 6: text.Append((char)random.Next(0xD800, 0xE000)); break;
                default: text.Append((char)random.Next(0x10000)); break;
            }
        }
        return text.ToString();
    }

    /// <summary>A value a caller would pass, or now and then one from outside any sensible range.</summary>
    private static int Odd(FuzzRandom random, int low, int high) => random.Next(12) switch
    {
        0 => -1,
        1 => 0,
        2 => int.MaxValue,
        3 => int.MinValue,
        4 => random.Next(-1000, 100_000),
        _ => random.Next(low, high),
    };

    /// <summary>A symbol as luminance: dark modules 0 on 255, each <paramref name="scale"/> pixels a side, inside a light border.</summary>
    private static byte[] Render(ReadOnlySpan<byte> modules, int moduleWidth, int moduleHeight, int scale, int quietZone, out int width, out int height)
    {
        width = (moduleWidth + 2 * quietZone) * scale;
        height = (moduleHeight + 2 * quietZone) * scale;
        var luminance = new byte[width * height];
        luminance.AsSpan().Fill(255);
        for (var y = 0; y < moduleHeight; y++)
        {
            for (var x = 0; x < moduleWidth; x++)
            {
                if (modules[y * moduleWidth + x] == 0)
                    continue;
                for (var dy = 0; dy < scale; dy++)
                    luminance.AsSpan(((y + quietZone) * scale + dy) * width + (x + quietZone) * scale, scale).Clear();
            }
        }
        return luminance;
    }
}
