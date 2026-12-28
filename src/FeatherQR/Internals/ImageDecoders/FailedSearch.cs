namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// A search of one reading that read nothing, by its arguments: the two points it starts from, the frame's axes, the version and the decodes it had left.
/// </summary>
/// <remarks>
/// A search's grids depend on these and the reading alone, so the same arguments again would fail again, having spent as many decodes.
/// They come again because the strided finder scan and the sweep can give a finder two module sizes. Each is a candidate of its own, and once its centre is refined its frames can come out as the other's, to the bit.
/// Only an exact repeat is one: a finder placed a hundredth of a pixel off opens another search, which can read.
/// The room is of one reading (<see cref="ImageView.FailedSearches"/>): the same arguments on another reading are another search.
/// </remarks>
internal readonly struct FailedSearch(float fromX, float fromY, float uX, float uY, float vX, float vY, float toX, float toY, int version, int attempts)
{
    /// <summary>The searches a reading keeps, the oldest dropped first.</summary>
    public const int Kept = 8;

    private readonly float _fromX = fromX;
    private readonly float _fromY = fromY;
    private readonly float _uX = uX;
    private readonly float _uY = uY;
    private readonly float _vX = vX;
    private readonly float _vY = vY;
    private readonly float _toX = toX;
    private readonly float _toY = toY;
    private readonly int _version = version;
    private readonly int _attempts = attempts;
    private readonly int _left;

    private FailedSearch(in FailedSearch search, int left)
        : this(search._fromX, search._fromY, search._uX, search._uY, search._vX, search._vY, search._toX, search._toY, search._version, search._attempts)
        => _left = left;

    /// <summary>Whether a search is kept here. None starts with no decode left, so an entry of an empty room is none's.</summary>
    public bool IsKept => _attempts != 0;

    /// <summary>Whether <paramref name="room"/> holds this search, and the decodes it left.</summary>
    public bool IsIn(ReadOnlySpan<FailedSearch> room, out int left)
    {
        foreach (ref readonly var kept in room)
        {
            if (kept._attempts == _attempts && kept._version == _version
                && kept._fromX == _fromX && kept._fromY == _fromY
                && kept._uX == _uX && kept._uY == _uY && kept._vX == _vX && kept._vY == _vY
                && kept._toX == _toX && kept._toY == _toY)
            {
                left = kept._left;
                return true;
            }
        }
        left = 0;
        return false;
    }

    /// <summary>Keeps this search, which left <paramref name="left"/> decodes, in <paramref name="room"/>, in place of the oldest once full.</summary>
    public void KeepIn(Span<FailedSearch> room, int left)
    {
        if (room.IsEmpty)
            return;
        room.Slice(0, room.Length - 1).CopyTo(room.Slice(1));
        room[0] = new FailedSearch(this, left);
    }
}
