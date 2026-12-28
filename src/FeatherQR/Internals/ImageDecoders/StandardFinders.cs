namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Whether three finder candidates of an image are the three finders of one symbol of a symbology whose symbols have three.
/// </summary>
/// <remarks>
/// The decoders that read round a single finder know no such symbology (qrcode-symbologies.md, Internal organization), so the caller that composes them with one, beside the public decoders, hands them its test.
/// </remarks>
internal delegate bool ThreeFinderSymbolTest(in ImageView image, ReadOnlySpan<FinderPattern> triple);

/// <summary>
/// The finders of Standard QR symbols a decoder that reads round a single finder has met in an image, kept from one finder scan to the next and from one pass to the next, so that none of them is decoded as a finder of that decoder's own symbology.
/// </summary>
/// <remarks>
/// A Standard QR symbol's finder is a finder to these decoders as well, of a symbol that does not read, and such a candidate costs more than any other: every grid the search has is tried round it.
/// The three are told from the finders of the decoder's own symbols by what a Standard QR symbol draws at them (<see cref="ThreeFinderSymbolTest"/>).
/// One scan or pass can find all three and the next two of them, or one, where a row stride or another binarization leaves a finder out. A finder stays where it is from pass to pass, so one judged once (<see cref="StandardFinderJudge"/>) is known in each, and is not decoded at all.
/// It holds no more than a scan decodes, and what does not fit is judged again.
/// </remarks>
internal unsafe struct StandardFinders
{
    internal const int Capacity = CandidateScan.MaxCandidatesToTry;

    /// <summary>How far, in modules of the larger of the two, a candidate's centre may lie from a kept finder's and be that finder: under the three and a half modules of a finder's half width, and past what a pass moves a centre.</summary>
    private const float SameFinderModules = 1.5f;

    private fixed float _x[Capacity];
    private fixed float _y[Capacity];
    private fixed float _moduleSize[Capacity];
    private int _count;

    /// <summary>Whether <paramref name="candidate"/> is one of the finders kept.</summary>
    public readonly bool Holds(in FinderPattern candidate)
    {
        for (var i = 0; i < _count; i++)
        {
            var dx = candidate.X - _x[i];
            var dy = candidate.Y - _y[i];
            var reach = SameFinderModules * Math.Max(candidate.ModuleSize, _moduleSize[i]);
            if (dx * dx + dy * dy < reach * reach)
                return true;
        }
        return false;
    }

    /// <summary>Keeps <paramref name="finder"/>, unless it is kept already or there is no room.</summary>
    public void Keep(in FinderPattern finder)
    {
        if (_count == Capacity || Holds(finder))
            return;
        _x[_count] = finder.X;
        _y[_count] = finder.Y;
        _moduleSize[_count] = finder.ModuleSize;
        _count++;
    }
}

/// <summary>
/// What a candidate's decode asks before the search that costs it most: whether the candidate is a finder of a Standard QR symbol, with two of the scan's other candidates.
/// </summary>
/// <remarks>
/// Asked only then, so a symbol that reads before that search pays nothing for the question, on a sheet of symbols too, where every finder has others round it.
/// The others are the scan's first eight in rank beside the candidate, where a symbol's finders are: its three are confirmed on many rows. The answer is kept, so the decoders of a candidate that two symbologies decode ask once.
/// Two candidates and a third finder inferred from them are not judged: measured on Standard QR renders, the inference cost more than the searches it spared, since a finder judged in one scan is known in the next (<see cref="StandardFinders"/>).
/// </remarks>
internal unsafe struct StandardFinderJudge
{
    private fixed float _x[StandardFinders.Capacity];
    private fixed float _y[StandardFinders.Capacity];
    private fixed float _moduleSize[StandardFinders.Capacity];
    private fixed int _rows[StandardFinders.Capacity];
    private readonly int _count;
    private readonly FinderPattern _candidate;
    private readonly ThreeFinderSymbolTest? _test;
    private bool _asked;
    private bool _standard;
    private uint _with;

    /// <summary>The judge of <paramref name="candidate"/>, one of the <paramref name="ranked"/> candidates of a scan, as the finder scan left it, by <paramref name="test"/>. With no test the answer is no.</summary>
    public StandardFinderJudge(ReadOnlySpan<FinderPattern> ranked, in FinderPattern candidate, ThreeFinderSymbolTest? test)
    {
        _test = test;
        _count = 0;
        for (var i = 0; i < ranked.Length && _count < StandardFinders.Capacity; i++)
        {
            if (ranked[i].X == candidate.X && ranked[i].Y == candidate.Y)
                continue;
            _x[_count] = ranked[i].X;
            _y[_count] = ranked[i].Y;
            _moduleSize[_count] = ranked[i].ModuleSize;
            _rows[_count] = ranked[i].Count;
            _count++;
        }
        _candidate = candidate;
        _asked = false;
        _standard = false;
        _with = 0;
    }

    /// <summary>Whether the answer was asked for: a decode that ended before its search did not.</summary>
    public readonly bool WasAsked => _asked;

    /// <summary>Whether the answer was asked for and is yes.</summary>
    public readonly bool IsKnownStandardFinder => _standard;

    /// <summary>
    /// Whether the candidate is a finder of a Standard QR symbol with two of the others (<see cref="ThreeFinderSymbolTest"/>). Judged once, and the answer returned from then on.
    /// </summary>
    public bool IsStandardFinder(in ImageView image)
    {
        if (_asked)
            return _standard;
        _asked = true;
        if (_test is null)
            return false;

        Span<FinderPattern> triple = stackalloc FinderPattern[3];
        triple[0] = _candidate;
        for (var i = 0; i < _count - 1; i++)
        {
            for (var j = i + 1; j < _count; j++)
            {
                triple[1] = Other(i);
                triple[2] = Other(j);
                if (!_test(image, triple))
                    continue;
                _with = 1u << i | 1u << j;
                return _standard = true;
            }
        }
        return false;
    }

    /// <summary>Keeps the candidate and the finders it was a symbol's with in <paramref name="kept"/>, when the answer was yes.</summary>
    public readonly void KeepIn(ref StandardFinders kept)
    {
        if (!_standard)
            return;
        kept.Keep(_candidate);
        for (var i = 0; i < _count; i++)
        {
            if ((_with >> i & 1) != 0)
                kept.Keep(Other(i));
        }
    }

    private readonly FinderPattern Other(int index) => new() { X = _x[index], Y = _y[index], ModuleSize = _moduleSize[index], Count = _rows[index] };
}
