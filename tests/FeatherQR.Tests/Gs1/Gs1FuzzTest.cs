using FeatherQR.Gs1;

namespace FeatherQR.Tests;

/// <summary>
/// No <c>Try</c> form throws for any input text (qrcode-gs1-data.md, "The data layer"): mutations of
/// every corpus input (characters inserted, deleted and replaced, separators and non-ASCII among them) and
/// random strings go through <see cref="Gs1ElementString.TryValidate"/>, <see cref="Gs1ElementString.EnumerateElements"/>
/// the (AI) text and Digital Link conversions in both directions and <see cref="Gs1ElementString.TryRead"/>
/// without an exception, an accepted string always enumerates at least one element, an accepted string formats
/// and its text reads back, a URI that reads gives an element string that splits, and a built URI reads back.
/// The generator entry points get the same texts. Their <c>Create</c> forms throw only the data layer's error in a
/// <see cref="Gs1FormatException"/> or the exception for content that does not fit, and their size forms throw the
/// same data error. Each succeeds exactly where its size form says yes, and they take exactly the data the data
/// layer takes. No text here or URI of a taken text outgrows the entry points' stack buffers, and no taken text
/// outgrows a symbol, so this test reaches neither a pooled buffer nor content that does not fit.
/// Each test is a target of <see cref="FuzzRun"/>, so its seed is new every run and the fuzz workflow runs it by time too.
/// </summary>
public class Gs1FuzzTest
{
    private static readonly string[] Corpus = Gs1FixtureLoader.EnumerateCases().Select(c => c.Input).Distinct().ToArray();
    private const int MutationsPerInput = 12;

    private static readonly char[] Alphabet = ['0', '1', '2', '9', 'A', 'z', '%', '(', ')', '\\', '\u001D', ' ', 'é', 'あ', '\0', '￿', '=', '/', '-'];

    [Test]
    public void TryValidate_NeverThrows_OnMutatedCorpus()
        => FuzzRun.Run("gs1-mutated", Corpus.Length * MutationsPerInput, fuzz => Case(fuzz, Mutate(Corpus[fuzz.Index % Corpus.Length], fuzz.Random)), "taken", "refused");

    [Test]
    public void TryValidate_NeverThrows_OnRandomStrings()
        => FuzzRun.Run("gs1-random", 5000, fuzz =>
        {
            var chars = new char[fuzz.Random.Next(0, 60)];
            for (var j = 0; j < chars.Length; j++)
                chars[j] = fuzz.Random.Next(4) == 0 ? Alphabet[fuzz.Random.Next(Alphabet.Length)] : (char)('0' + fuzz.Random.Next(10));
            Case(fuzz, new string(chars));
        }, "taken", "refused");

    /// <summary>One text through every property: a broken one is a finding named by its message up to the text, and a library exception goes to the runner.</summary>
    private static void Case(FuzzCase fuzz, string text)
    {
        fuzz.Detail = $"\"{text}\"";
        try
        {
            fuzz.Reached(Exercise(text) ? "taken" : "refused");
        }
        catch (BrokenProperty e)
        {
            // The message names the property, then the text, which the detail holds already, then what was observed.
            var quoted = $"\"{text}\"";
            var at = e.Message.IndexOf(quoted, StringComparison.Ordinal);
            var what = at < 0 ? e.Message : e.Message[..at].TrimEnd(' ', ':');
            var observed = at < 0 ? "" : e.Message[(at + quoted.Length)..].Trim(' ', '-', '>');
            if (observed.Length == 0)
                fuzz.Fail(what);
            else
                fuzz.Fail(what, observed);
        }
    }

    private sealed class BrokenProperty(string message) : Exception(message);

    /// <summary>Runs every property on <paramref name="text"/>, and whether the data layer takes it.</summary>
    private static bool Exercise(string text)
    {
        var valid = Gs1ElementString.TryValidate(text, out var error);
        if (valid && error.Kind != Gs1ErrorKind.None)
            throw new BrokenProperty($"accepted with an error: \"{text}\"");
        if (!valid && error.Kind == Gs1ErrorKind.None)
            throw new BrokenProperty($"refused without an error: \"{text}\"");
        var elements = 0;
        foreach (var element in Gs1ElementString.EnumerateElements(text))
        {
            if (element.Ai.Length is < 2 or > 4 || element.Offset < 0 || element.Offset + element.Ai.Length + element.Value.Length > text.Length)
                throw new BrokenProperty($"an element outside its text: \"{text}\"");
            elements++;
        }
        if (valid && elements == 0)
            throw new BrokenProperty($"accepted but no element: \"{text}\"");
        _ = error.ToString();

        // The (AI) text conversions never throw either, in both directions, and an accepted string formats.
        var formats = Gs1ElementString.TryToHri(text, out var hri, out var hriError);
        if (valid && !formats)
            throw new BrokenProperty($"accepted but not formatted: \"{text}\" ({hriError})");
        if (formats && !Gs1ElementString.TryFromHri(hri, out var back, out _) && valid)
            throw new BrokenProperty($"accepted, formatted, and the text does not read back: \"{text}\"");
        _ = Gs1ElementString.TryFromHri(text, out _, out _);
        Gs1ElementString.TryGetToHriLength(text, out _, out _);
        Gs1ElementString.TryGetFromHriLength(text, out _, out _);

        // The Digital Link conversions and the decode-side read never throw either, and a URI read gives an element string that splits.
        if (Gs1ElementString.TryFromDigitalLink(text, out var fromUri, out _))
        {
            var count = 0;
            foreach (var element in Gs1ElementString.EnumerateElements(fromUri))
                count++;
            if (count == 0 || !Gs1ElementString.TryToHri(fromUri, out _, out var fromUriError))
                throw new BrokenProperty($"a URI read into an element string that does not split: \"{text}\" -> \"{fromUri}\"");
        }
        Gs1ElementString.TryGetFromDigitalLinkLength(text, out _, out _);
        var toUri = Gs1ElementString.TryToDigitalLink(text, out var uri, out _);
        if (toUri && !Gs1ElementString.TryFromDigitalLink(uri, out _, out var backError))
            throw new BrokenProperty($"a built URI does not read: \"{text}\" -> \"{uri}\" ({backError})");
        Gs1ElementString.TryGetToDigitalLinkLength(text, out _, out _);
        Gs1ElementString.TryRead(text, Fnc1Mode.FirstPosition, out _, out _);
        Gs1ElementString.TryRead(text, default, out _, out _);
        Gs1ElementString.TryGetReadLength(text, default, out _, out _);

        ExerciseEntryPoints(text);
        return valid;
    }

    /// <summary>
    /// The generator entry points on one text, against the data layer's own verdicts: the element string of (AI)
    /// text or the text itself, and that element string's URI.
    /// </summary>
    private static void ExerciseEntryPoints(string text)
    {
        var isAiText = text.Length > 0 && text[0] == '(';
        string elementString;
        Gs1Error dataError;
        var taken = isAiText ? Gs1ElementString.TryFromHri(text, out elementString, out dataError) : Gs1ElementString.TryValidate(elementString = text, out dataError);
        var linkError = dataError;
        var linked = taken && Gs1ElementString.TryToDigitalLink(elementString, out _, out linkError);

        // Standard QR: content that does not fit version 40 is an ArgumentException.
        var sizeRefused = Size(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(text, QREccLevel.M, out var size) ? size.Size : -1, out var sized);
        var thrown = Run(() => QRCodeGenerator.CreateGs1(text, QREccLevel.M).Size, typeof(ArgumentException), out var written);
        Check("QRCodeGenerator.CreateGs1", text, taken, dataError, exactPlace: true, sized, sizeRefused, thrown, written);

        sizeRefused = Size(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(text, QREccLevel.M, out var size) ? size.Size : -1, out sized);
        thrown = Run(() => QRCodeGenerator.CreateGs1DigitalLink(text, QREccLevel.M).Size, typeof(ArgumentException), out written);
        Check("QRCodeGenerator.CreateGs1DigitalLink", text, linked, linkError, exactPlace: !taken, sized, sizeRefused, thrown, written);

        // rMQR: content that does not fit any symbol is an ArgumentException.
        sizeRefused = Size(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(text, RmQREccLevel.M, out var size) ? size.Width : -1, out sized);
        thrown = Run(() => RmQRCodeGenerator.CreateGs1(text, RmQREccLevel.M).Width, typeof(ArgumentException), out written);
        Check("RmQRCodeGenerator.CreateGs1", text, taken, dataError, exactPlace: true, sized, sizeRefused, thrown, written);

        sizeRefused = Size(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(text, RmQREccLevel.M, out var size) ? size.Width : -1, out sized);
        thrown = Run(() => RmQRCodeGenerator.CreateGs1DigitalLink(text, RmQREccLevel.M).Width, typeof(ArgumentException), out written);
        Check("RmQRCodeGenerator.CreateGs1DigitalLink", text, linked, linkError, exactPlace: !taken, sized, sizeRefused, thrown, written);
    }

    /// <summary>Runs a size form: its size, -1 for <c>false</c>, and the data's error when it refused the data.</summary>
    private static Gs1FormatException? Size(Func<int> sizeForm, out int size)
    {
        size = -1;
        try
        {
            size = sizeForm();
            return null;
        }
        catch (Gs1FormatException e)
        {
            return e;
        }
    }

    /// <summary>Runs a <c>Create</c> form. An exception other than the data's and the one named for content that does not fit goes through, and fails the test.</summary>
    private static Exception? Run(Func<int> create, Type doesNotFit, out int written)
    {
        written = 0;
        try
        {
            written = create();
            return null;
        }
        catch (Exception e) when (e is Gs1FormatException || e.GetType() == doesNotFit)
        {
            return e;
        }
    }

    private static void Check(string name, string text, bool taken, Gs1Error dataError, bool exactPlace, int size, Gs1FormatException? sizeRefused, Exception? thrown, int written)
    {
        var sized = size >= 0;
        if (!taken)
        {
            // Data the data layer refuses: its error, at its place in the text where the data layer reports one for this text.
            if (thrown is not Gs1FormatException refused || refused.Error.Kind != dataError.Kind || (exactPlace && refused.Error != dataError))
                throw new BrokenProperty($"{name}: refused data is not reported as {dataError}: \"{text}\" ({thrown?.GetType().Name ?? "no exception"} {(thrown as Gs1FormatException)?.Error})");
            if (refused.Error.Offset < 0 || refused.Error.Offset + refused.Error.Length > Math.Max(text.Length, 1))
                throw new BrokenProperty($"{name}: an error outside its text: \"{text}\" ({refused.Error})");
            if (sizeRefused is null || sizeRefused.Error != refused.Error)
                throw new BrokenProperty($"{name}: the size form does not report refused data as the Create form does: \"{text}\" ({(sized ? "sized" : sizeRefused?.Error.ToString() ?? "false")}, {refused.Error})");
            return;
        }

        if (thrown is Gs1FormatException unexpected)
            throw new BrokenProperty($"{name}: data the data layer takes was refused: \"{text}\" ({unexpected.Error})");
        if (sizeRefused is not null)
            throw new BrokenProperty($"{name}: the size form refused data the data layer takes: \"{text}\" ({sizeRefused.Error})");
        if (sized != (thrown is null) || (sized && size != written))
            throw new BrokenProperty($"{name}: the size form and the Create form disagree: \"{text}\" (sized {sized} as {size}, {thrown?.GetType().Name ?? "created"} as {written})");
    }

    private static string Mutate(string input, FuzzRandom random)
    {
        var chars = input.ToList();
        var edits = 1 + random.Next(3);
        for (var e = 0; e < edits; e++)
        {
            var at = random.Next(chars.Count + 1);
            switch (random.Next(3))
            {
                case 0:
                    chars.Insert(at, Alphabet[random.Next(Alphabet.Length)]);
                    break;
                case 1 when chars.Count > 0:
                    chars.RemoveAt(Math.Min(at, chars.Count - 1));
                    break;
                default:
                    if (chars.Count > 0)
                        chars[Math.Min(at, chars.Count - 1)] = Alphabet[random.Next(Alphabet.Length)];
                    break;
            }
        }
        return new string(chars.ToArray());
    }
}
