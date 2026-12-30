namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Whether three finder candidates of an image are the three finders of one symbol of a symbology whose symbols have three.
/// </summary>
/// <remarks>
/// The decoders that read round a single finder know no such symbology (qrcode-symbologies.md, Internal organization), so the caller that composes them with one, beside the public decoders, hands them its test.
/// </remarks>
internal delegate bool ThreeFinderSymbolTest(in ImageView image, ReadOnlySpan<FinderPattern> triple);

/// <summary>
/// Another decoder's decode of a candidate, taken where the decoder that has the candidate is about to start the search that costs it most (<see cref="StandardFinderJudge.IsSettledByAnother(in ImageView)"/>).
/// True when it settled the candidate, so that the search has nothing left to find: it read a symbol there, or it ended its own search at a grid that is its symbol's and does not read (<see cref="SearchResult{TInfo}.SymbolsGridFailed"/>), which a decoder does at the fast effort.
/// </summary>
/// <remarks>
/// <paramref name="state"/> is the address of the caller's own, on its stack: the turn is a static method, so giving it allocates nothing.
/// <paramref name="standard"/> is the candidate's judge, which the other decoder asks as well.
/// </remarks>
internal delegate bool CandidateTurn(in ImageView image, nint state, ref StandardFinderJudge standard);

/// <summary>
/// The finders of Standard QR symbols a decoder that reads round a single finder has met in an image, kept from one finder scan to the next and from one pass to the next, so that none of them is searched as a finder of that decoder's own symbology.
/// </summary>
/// <remarks>
/// A Standard QR symbol's finder is a finder to these decoders as well, of a symbol that does not read, and such a candidate costs more than any other: every grid the search has is tried round it.
/// The three are told from the finders of the decoder's own symbols by what a Standard QR symbol draws at them (<see cref="ThreeFinderSymbolTest"/>).
/// One scan or pass can find all three and the next two of them, or one, where a row stride or another binarization leaves a finder out. A finder stays where it is from pass to pass, so one judged once (<see cref="StandardFinderJudge"/>) is known in each.
/// A kept finder is still decoded up to the question, where it gets the answer without the test: the answer spares the search, and a symbol that reads before its search reads whatever three finders stated.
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
/// Asked only then, and nothing is prepared before it is asked, so a symbol that reads before that search pays nothing for the question, on a sheet of symbols too, where every finder has others round it.
/// A yes ends that search and no more. What three finders state can be stated by chance: two finders of a Standard QR symbol cut short of its third give a timing pattern and most of the format information, and a symbol of another symbology whose finder stands in the third's place gives the rest once in thirty. So a finder the answer names is still decoded as far as a symbol that reads without the search goes, and gets the answer there (<see cref="StandardFinders"/>).
/// The others are the eight candidates of the scan nearest the candidate, of those within twice its module size either way, which no finder of its symbol is outside. Nearest, not first in rank: on a page of Standard QR symbols the first in rank are finders of other symbols, and a symbol's own are among the few round each of them. The answer is kept, so the decoders of a candidate that two symbologies decode ask once.
/// Two candidates and a third finder inferred from them are not judged: measured on Standard QR renders, the inference cost more than the searches it spared, since a finder judged in one scan is known in the next.
/// </remarks>
internal unsafe struct StandardFinderJudge
{
    /// <summary>How far apart the module sizes of two finders of one symbol are measured at most, the bound the test of three holds as well.</summary>
    private const float MaxModuleSizeRatio = 2f;
    /// <summary>How many of the other candidates the candidate is judged with.</summary>
    internal const int Others = CandidateScan.MaxCandidatesToTry;

    private readonly FinderPattern* _ranked;
    private readonly int _rankedLength;
    private readonly FinderPattern _candidate;
    private readonly ThreeFinderSymbolTest? _test;
    private bool _asked;
    private bool _standard;
    private bool _judged;
    private FinderPattern _beside;
    private FinderPattern _below;
    private CandidateTurn? _turn;
    private nint _turnState;
    private bool _settledByAnother;

    /// <summary>
    /// The judge of <paramref name="candidate"/>, one of the <paramref name="ranked"/> candidates of a scan, all of them and not only those the scan decodes, by <paramref name="test"/>. With no test the answer is no.
    /// With <paramref name="known"/>, the answer is yes without the test: an earlier answer named the candidate.
    /// </summary>
    /// <remarks><paramref name="ranked"/> is read when the answer is asked for, so it stays where it is and as it is until then: stack memory, or pinned by the caller.</remarks>
    public StandardFinderJudge(ReadOnlySpan<FinderPattern> ranked, in FinderPattern candidate, ThreeFinderSymbolTest? test, bool known = false)
    {
        fixed (FinderPattern* first = ranked)
            _ranked = first;
        _rankedLength = ranked.Length;
        _candidate = candidate;
        _test = test;
        _asked = false;
        _standard = known;
        _judged = false;
        _beside = default;
        _below = default;
        _turn = null;
        _turnState = 0;
        _settledByAnother = false;
    }

    /// <summary>
    /// Gives another decoder a turn at the candidate, taken once, when the decoder that has the candidate asks before its search (<see cref="IsSettledByAnother(in ImageView)"/>).
    /// </summary>
    /// <remarks>
    /// A caller that tries a candidate as two symbologies gives the second its turn here. The first one's search is the most either costs, and a symbol of the second reads before it.
    /// <paramref name="state"/> stays where it is until <see cref="TakeTurnBack"/>.
    /// </remarks>
    public void GiveTurn(CandidateTurn turn, nint state)
    {
        _turn = turn;
        _turnState = state;
    }

    /// <summary>Takes back a turn not taken, with its state: the decode it was given for is over.</summary>
    public void TakeTurnBack()
    {
        _turn = null;
        _turnState = 0;
    }

    /// <summary>Whether another decoder's turn settled the candidate (<see cref="IsSettledByAnother(in ImageView)"/>). False before the question is asked.</summary>
    public readonly bool SettledByAnother => _settledByAnother;

    /// <summary>
    /// Whether another decoder settles the candidate: asked before the search that costs most, after <see cref="IsStandardFinder"/> said no. The turn given is taken at the first asking, and the answer returned from then on. With no turn given the answer is no.
    /// </summary>
    public bool IsSettledByAnother(in ImageView image)
    {
        if (_turn is null)
            return _settledByAnother;
        var turn = _turn;
        var state = _turnState;
        TakeTurnBack();
        return _settledByAnother = turn(image, state, ref this);
    }

    /// <summary>Whether the answer was asked for: a decode that ended before its search did not.</summary>
    public readonly bool WasAsked => _asked;

    /// <summary>Whether the answer was asked for and is yes.</summary>
    public readonly bool SaidYes => _asked && _standard;

    /// <summary>
    /// Whether the candidate is a finder of a Standard QR symbol with two of the others (<see cref="ThreeFinderSymbolTest"/>). Judged once, and the answer returned from then on.
    /// </summary>
    public bool IsStandardFinder(in ImageView image)
    {
        if (_asked || _standard)
        {
            _asked = true;
            return _standard;
        }
        _asked = true;
        if (_test is null)
            return false;

        // The nearest of the candidates a module size lets be the same symbol's, nearest first
        Span<FinderPattern> others = stackalloc FinderPattern[Others];
        Span<float> distance = stackalloc float[Others];
        var count = 0;
        for (var i = 0; i < _rankedLength; i++)
        {
            ref readonly var other = ref _ranked[i];
            var dx = other.X - _candidate.X;
            var dy = other.Y - _candidate.Y;
            var d = dx * dx + dy * dy;
            if (d == 0)
                continue;
            var ratio = other.ModuleSize / _candidate.ModuleSize;
            if (!(ratio <= MaxModuleSizeRatio && ratio >= 1 / MaxModuleSizeRatio))
                continue;
            var at = count;
            if (at == Others)
            {
                if (d >= distance[at - 1])
                    continue;
                at--;
            }
            else
            {
                count++;
            }
            while (at > 0 && distance[at - 1] > d)
            {
                distance[at] = distance[at - 1];
                others[at] = others[at - 1];
                at--;
            }
            distance[at] = d;
            others[at] = other;
        }

        Span<FinderPattern> triple = stackalloc FinderPattern[3];
        triple[0] = _candidate;
        for (var i = 0; i < count - 1; i++)
        {
            for (var j = i + 1; j < count; j++)
            {
                triple[1] = others[i];
                triple[2] = others[j];
                if (!_test(image, triple))
                    continue;
                _beside = others[i];
                _below = others[j];
                _judged = true;
                return _standard = true;
            }
        }
        return false;
    }

    /// <summary>Keeps the candidate and the finders it was a symbol's with in <paramref name="kept"/>, when the test said yes.</summary>
    public readonly void KeepIn(ref StandardFinders kept)
    {
        if (!_judged)
            return;
        kept.Keep(_candidate);
        kept.Keep(_beside);
        kept.Keep(_below);
    }
}
