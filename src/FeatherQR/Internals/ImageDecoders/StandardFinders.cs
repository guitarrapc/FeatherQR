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
/// It holds the finders of sixteen symbols, and what does not fit is judged again.
/// </remarks>
internal unsafe struct StandardFinders
{
    /// <summary>More than a scan decodes: a page of Standard QR symbols gives each scan and pass other finders to judge, and each kept one is a search the later ones do not run.</summary>
    internal const int Capacity = 48;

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
/// The others are the eight candidates of the scan nearest the candidate, of those within twice its module size either way, which no finder of its symbol is outside. Nearest, not first in rank: on a page of Standard QR symbols the first in rank are finders of other symbols, and a symbol's own are among the few round each of them. The answer is kept, so the decoders of a candidate that two symbologies decode ask once.
/// Two candidates and a third finder inferred from them are not judged: measured on Standard QR renders, the inference cost more than the searches it spared, since a finder judged in one scan is known in the next (<see cref="StandardFinders"/>).
/// </remarks>
internal unsafe struct StandardFinderJudge
{
    /// <summary>How far apart the module sizes of two finders of one symbol are measured at most, the bound the test of three holds as well.</summary>
    private const float MaxModuleSizeRatio = 2f;
    /// <summary>How many of the other candidates the candidate is judged with.</summary>
    internal const int Others = CandidateScan.MaxCandidatesToTry;

    private fixed float _x[Others];
    private fixed float _y[Others];
    private fixed float _moduleSize[Others];
    private fixed int _rows[Others];
    private readonly int _count;
    private readonly FinderPattern _candidate;
    private readonly ThreeFinderSymbolTest? _test;
    private bool _asked;
    private bool _standard;
    private uint _with;

    /// <summary>The judge of <paramref name="candidate"/>, one of the <paramref name="ranked"/> candidates of a scan, all of them and not only those the scan decodes, by <paramref name="test"/>. With no test the answer is no.</summary>
    public StandardFinderJudge(ReadOnlySpan<FinderPattern> ranked, in FinderPattern candidate, ThreeFinderSymbolTest? test)
    {
        _test = test;
        _count = 0;
        // The nearest of the candidates a module size lets be the same symbol's, kept nearest first
        Span<float> distance = stackalloc float[Others];
        for (var i = 0; i < ranked.Length; i++)
        {
            var dx = ranked[i].X - candidate.X;
            var dy = ranked[i].Y - candidate.Y;
            var d = dx * dx + dy * dy;
            if (d == 0)
                continue;
            var ratio = ranked[i].ModuleSize / candidate.ModuleSize;
            if (!(ratio <= MaxModuleSizeRatio && ratio >= 1 / MaxModuleSizeRatio))
                continue;
            var at = _count;
            if (at == Others)
            {
                if (d >= distance[at - 1])
                    continue;
                at--;
            }
            else
            {
                _count++;
            }
            while (at > 0 && distance[at - 1] > d)
            {
                distance[at] = distance[at - 1];
                _x[at] = _x[at - 1];
                _y[at] = _y[at - 1];
                _moduleSize[at] = _moduleSize[at - 1];
                _rows[at] = _rows[at - 1];
                at--;
            }
            distance[at] = d;
            _x[at] = ranked[i].X;
            _y[at] = ranked[i].Y;
            _moduleSize[at] = ranked[i].ModuleSize;
            _rows[at] = ranked[i].Count;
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
