namespace FeatherQR.Internals.MicroQR;

/// <summary>
/// What a grid that lies on a symbol says of every other grid of that symbol (<see cref="MicroQRMatrixDecoder.KnownFormat"/>): its format word, and whether it reads transposed, as a mirrored capture does.
/// </summary>
/// <param name="Word">The format word, one of the 32, none of which is 0. It is 0 when the format is not known.</param>
/// <param name="Transposed">Whether the grid reads transposed.</param>
internal readonly record struct MicroQRKnownFormat(ushort Word, bool Transposed)
{
    public bool IsKnown => Word != 0;
}
