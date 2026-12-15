using System.Buffers;
using System.Runtime.CompilerServices;
using FeatherQR.Internals;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR;

/// <summary>
/// A Standard QR code as a module matrix, ready to render, serialize or decode.
/// </summary>
/// <remarks>
/// The matrix is bit-packed and sized by version, from 21 × 21 at version 1 to 177 × 177 at version 40, plus the quiet zone.
/// Serialization writes a "QRR" header, the size, then the packed modules.
/// <see cref="SymbolImageWriter"/> writes it as SVG, PNG, raw pixels or text for a terminal, with no other package.
/// </remarks>
public sealed class QRCodeData
{
    // =====================================================================
    // Memory Layout
    // =====================================================================
    //
    // QRCodeData stores CORE modules only (no quiet zone), bit-packed in the
    // exact layout of the "QRR" serialization payload: a continuous MSB-first
    // bit stream in flat row-major module order, zero-padded to a whole byte.
    //
    //   bitIndex = coreRow * _baseSize + coreCol
    //   dark(coreRow, coreCol) = (_bits[bitIndex >> 3] >> (7 - (bitIndex & 7))) & 1
    //
    // ┌─────────────────────────────────────────────────────────┐
    // │ Example (Version 2, QuietZone = 4)                      │
    // ├─────────────────────────────────────────────────────────┤
    // │ _baseSize: 25 (core QR modules, no quiet zone)          │
    // │ _quietZoneSize: 4 (border width)                        │
    // │ _size: 33 (25 + 4*2, including quiet zone)              │
    // │ _bits.Length: 79 bytes (ceil(25 * 25 / 8))              │
    // └─────────────────────────────────────────────────────────┘
    //
    // The quiet zone is VIRTUAL: it is all-light by definition, so the public
    // indexer answers false for coordinates outside the core area instead of
    // storing border modules. _size/_quietZoneSize only affect coordinate
    // translation. The coordinates of the public indexer include it:
    //
    // Visual Representation (33×33 with QuietZone=4):
    //
    //     0   1   2   3   4   5 ... 28  29  30  31  32
    //   ┌───┬───┬───┬───┬───┬───┬───┬───┬───┬───┬───┬───┐
    // 0 │ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │ ← QuietZone (row 0-3)
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 1 │ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 2 │ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 3 │ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 4 │ Q │ Q │ Q │ Q │ C │ C │...│ C │ Q │ Q │ Q │ Q │ ← Core starts (col 4-28)
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 5 │ Q │ Q │ Q │ Q │ C │ C │...│ C │ Q │ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    //   │...│...│...│...│...│...│...│...│...│...│...│...│
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 28│ Q │ Q │ Q │ Q │ C │ C │...│ C │ Q │ Q │ Q │ Q │ ← Core ends
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 29│ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │ ← QuietZone (row 29-32)
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 30│ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 31│ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 32│ Q │ Q │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ Q │ Q │
    //   └───┴───┴───┴───┴───┴───┴───┴───┴───┴───┴───┴───┘
    //     ↑               ↑                       ↑       ↑
    //   col 0           col 4                   col 28  col 32
    //
    // Q = QuietZone (white border, VIRTUAL, not stored, indexer returns false)
    // C = Core modules (stored bit-packed in _bits)
    //
    // ┌─────────────────────────────────────────────────────────┐
    // │ Bit Mapping (core only, row-major, MSB-first)           │
    // ├─────────────────────────────────────────────────────────┤
    // │ coreRow  = row - _quietZoneSize                         │
    // │ coreCol  = col - _quietZoneSize                         │
    // │   (outside 0..baseSize-1 → quiet zone → false)          │
    // │ bitIndex = coreRow × _baseSize + coreCol                │
    // │ dark     = (_bits[bitIndex >> 3] >> (7 - (bitIndex &    │
    // │             7))) & 1                                    │
    // │                                                         │
    // │ Example: Access (row=5, col=6) with QuietZone=4         │
    // │   → coreRow = 1, coreCol = 2                            │
    // │   → bitIndex = 1 × 25 + 2 = 27                          │
    // │   → _bits[3], bit 4 (= 7 - (27 & 7))                    │
    // └─────────────────────────────────────────────────────────┘
    //
    // ┌─────────────────────────────────────────────────────────┐
    // │ Memory Layout (without QuietZone)                       │
    // ├─────────────────────────────────────────────────────────┤
    // │ Version: 2                                              │
    // │ _baseSize: 25                                           │
    // │ _quietZoneSize: 0                                       │
    // │ _size: 25 (same as _baseSize)                           │
    // │ _bits.Length: 79 bytes, IDENTICAL to the QuietZone=4    │
    // │ case: only core modules are stored, so the quiet zone   │
    // │ costs no memory and only changes coordinate translation │
    // └─────────────────────────────────────────────────────────┘
    //
    //     0   1   2   3   4 ... 20  21  22  23  24
    //   ┌───┬───┬───┬───┬───┬───┬───┬───┬───┬───┐
    // 0 │ C │ C │ C │ C │ C │...│ C │ C │ C │ C │ ← Core only
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 1 │ C │ C │ C │ C │ C │...│ C │ C │ C │ C │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    //   │...│...│...│...│...│...│...│...│...│...│
    //   ├───┼───┼───┼───┼───┼───┼───┼───┼───┼───┤
    // 24│ C │ C │ C │ C │ C │...│ C │ C │ C │ C │
    //   └───┴───┴───┴───┴───┴───┴───┴───┴───┴───┘
    //
    // When _quietZoneSize = 0:
    //   - _size == _baseSize, no coordinate translation
    //   - bitIndex = row × _size + col directly
    //
    // Why not a byte per module: an instance is an eighth of the size, and _bits is the
    // serialization payload, so GetRawData is the header plus one copy. The price is a
    // shift and a mask per indexer read.
    //
    // =====================================================================
    // Serialization / Deserialization
    // =====================================================================
    //
    // ┌──────────────────────────────────────────────────┐
    // │ Serialization (GetRawData)                       │
    // ├──────────────────────────────────────────────────┤
    // │ _bits (already the packed payload)               │
    // │   ↓ copy                                         │
    // │ rawData ("QRR" + size byte + _bits)              │
    // └──────────────────────────────────────────────────┘
    //
    // ┌──────────────────────────────────────────────────┐
    // │ Deserialization (Constructor)                    │
    // ├──────────────────────────────────────────────────┤
    // │ rawData ("QRR" + size byte + packed core bits)   │
    // │   ↓ copy (padding bits masked to zero)           │
    // │ _bits                                            │
    // └──────────────────────────────────────────────────┘

    // Core modules, bit-packed as the QRR payload (MSB-first, flat row-major,
    // zero-padded tail). See the layout notes above.
    private byte[] _bits;
    private int _size; // module count per side (including quiet zone if present)
    private int _baseSize; // module count without quiet zone
    private int _quietZoneSize; // quiet zone size in modules

    /// <summary>
    /// Side length in modules, quiet zone included.
    /// </summary>
    public int Size => _size;

    /// <summary>
    /// The QR code version, 1 to 40.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// The error correction level the QR code was written at, read from its format information.
    /// </summary>
    /// <remarks>
    /// Under <see cref="QRCodeGeneratorOptions.BoostEccLevel"/> this is the raised level, not the one asked for.
    /// It is read when asked, so the generator does no extra work for it.
    /// </remarks>
    public QREccLevel EccLevel
    {
        get
        {
            ReadFormat(out var eccLevel, out _);
            return eccLevel;
        }
    }

    /// <summary>
    /// The data mask pattern, 0 to 7, the QR code was written with, read from its format information.
    /// </summary>
    /// <remarks>
    /// Without <see cref="QRCodeGeneratorOptions.MaskPattern"/> this is the pattern the generator chose.
    /// </remarks>
    public int MaskPattern
    {
        get
        {
            ReadFormat(out _, out var maskPattern);
            return maskPattern;
        }
    }

    /// <summary>
    /// The module at the given position.
    /// </summary>
    /// <param name="row">Row, counted from the outer edge of the quiet zone.</param>
    /// <param name="col">Column, counted from the outer edge of the quiet zone.</param>
    /// <returns><c>true</c> when the module is dark.</returns>
    /// <remarks>
    /// Quiet zone positions always read <c>false</c>: the quiet zone is light by definition and is not stored.
    /// </remarks>
    /// <exception cref="IndexOutOfRangeException">Thrown when <paramref name="row"/> or <paramref name="col"/> is negative or not less than <see cref="Size"/>.</exception>
    public bool this[int row, int col]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if ((uint)row >= (uint)_size || (uint)col >= (uint)_size)
                throw new IndexOutOfRangeException();

            var coreRow = row - _quietZoneSize;
            var coreCol = col - _quietZoneSize;
            if ((uint)coreRow >= (uint)_baseSize || (uint)coreCol >= (uint)_baseSize)
                return false; // virtual quiet zone

            var bitIndex = coreRow * _baseSize + coreCol;
            return (_bits[bitIndex >> 3] & (1 << (7 - (bitIndex & 7)))) != 0;
        }
        internal set
        {
            var coreRow = row - _quietZoneSize;
            var coreCol = col - _quietZoneSize;
            if ((uint)coreRow >= (uint)_baseSize || (uint)coreCol >= (uint)_baseSize)
                throw new ArgumentOutOfRangeException(nameof(row), $"Position ({row}, {col}) is outside the core area; quiet zone modules are not writable.");

            var bitIndex = coreRow * _baseSize + coreCol;
            var mask = (byte)(1 << (7 - (bitIndex & 7)));
            if (value)
            {
                _bits[bitIndex >> 3] |= mask;
            }
            else
            {
                _bits[bitIndex >> 3] &= (byte)~mask;
            }
        }
    }

    /// <summary>
    /// Creates an empty matrix sized for the given version.
    /// </summary>
    /// <param name="version">The QR code version, 1 to 40.</param>
    /// <param name="quietZoneSize">Width of the light border in modules, 0 to 10,000. The standard asks for 4, and 0 leaves the QR code hard to scan.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the version is not 1 to 40 or the quiet zone size is out of range.</exception>
    /// <remarks>
    /// The generators fill it. It is not public because nothing public can draw into it, and a public instance always carries format information.
    /// </remarks>
    internal QRCodeData(int version, int quietZoneSize)
    {
        if ((uint)(version - 1) > 39)
            throw new ArgumentOutOfRangeException(nameof(version), $"Invalid QR version: {version}");
        ValidateQuietZone(quietZoneSize);

        Version = version;
        _baseSize = SizeFromVersion(version);
        _quietZoneSize = quietZoneSize;
        _size = _baseSize + (quietZoneSize * 2);
        _bits = new byte[PayloadBytes(_baseSize)];
    }

    /// <summary>
    /// Restores a QR code from bytes written by <see cref="GetRawData()"/>.
    /// </summary>
    /// <remarks>
    /// The serialized form is a "QRR" header (3 bytes), the base size (1 byte), then the bit-packed modules.
    /// It holds the core modules only, so the quiet zone is chosen again here and need not match the one the code was serialized with.
    /// </remarks>
    /// <param name="rawData">The serialized QR code.</param>
    /// <param name="quietZoneSize">Width of the light border in modules, 0 to 10,000. 4 is the standard width.</param>
    /// <exception cref="InvalidDataException">Thrown when the data is not a serialized QR code, or when its two copies of the format information are not the same word a generator writes.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the data ends before the matrix is filled.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rawData"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the quiet zone size is out of range.</exception>
    public QRCodeData(byte[] rawData, int quietZoneSize) : this((rawData ?? throw new ArgumentNullException(nameof(rawData))).AsSpan(), quietZoneSize)
    {
    }

    /// <summary>
    /// Restores a QR code from bytes written by <see cref="GetRawData()"/>, without copying them into an array first.
    /// </summary>
    /// <remarks>
    /// The serialized form is a "QRR" header (3 bytes), the base size (1 byte), then the bit-packed modules.
    /// It holds the core modules only, so the quiet zone is chosen again here and need not match the one the code was serialized with.
    /// </remarks>
    /// <param name="rawData">The serialized QR code.</param>
    /// <param name="quietZoneSize">Width of the light border in modules, 0 to 10,000. 4 is the standard width.</param>
    /// <exception cref="InvalidDataException">Thrown when the data is not a serialized QR code, or when its two copies of the format information are not the same word a generator writes.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the data ends before the matrix is filled.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the quiet zone size is out of range.</exception>
    public QRCodeData(ReadOnlySpan<byte> rawData, int quietZoneSize)
    {
        ValidateQuietZone(quietZoneSize);

        if (rawData.Length < 4)
            throw new InvalidDataException($"Invalid QR code data: too short ({rawData.Length} bytes).");

        // "QRR"
        if (rawData[0] != 0x51 || rawData[1] != 0x52 || rawData[2] != 0x52)
            throw new InvalidDataException("Invalid QR code data: header mismatch.");

        var baseSizeFromFile = (int)rawData[3];
        if (baseSizeFromFile < 21 || baseSizeFromFile > 177 || (baseSizeFromFile - 21) % 4 != 0)
            throw new InvalidDataException($"Invalid QR code size: {baseSizeFromFile}.");

        Version = VersionFromSize(baseSizeFromFile);
        _baseSize = baseSizeFromFile;
        _quietZoneSize = quietZoneSize;
        _size = _baseSize + (_quietZoneSize * 2);
        var coreTotalBits = _baseSize * _baseSize; // core data size (without quiet zone)

        // The payload IS the internal representation, copy it directly.
        var payloadBytes = PayloadBytes(_baseSize);
        var available = rawData.Length - 4;
        if (available < payloadBytes)
            throw new InvalidOperationException($"Insufficient data: expected {coreTotalBits} bits, got {Math.Max(available, 0) * 8}.");

        _bits = rawData.Slice(4, payloadBytes).ToArray();

        // Mask the padding bits of the final byte to zero so instances are
        // canonical regardless of input tail garbage (the serializer always
        // writes zero padding).
        var remainder = coreTotalBits & 7;
        if (remainder != 0)
        {
            _bits[^1] &= (byte)(0xFF << (8 - remainder));
        }

        // EccLevel and MaskPattern read the format information, so an instance without one is not made
        if (!TryReadFormat(out _, out _))
            throw new InvalidDataException("Invalid QR code data: the format information is not a word a generator writes.");
    }

    /// <summary>
    /// How many bytes <see cref="GetRawData()"/> produces for this QR code.
    /// </summary>
    public int GetRawDataSize()
    {
        var totalBits = _baseSize * _baseSize; // only core data without quiet zone
        var paddingBits = GetPaddingBits(totalBits);
        var dataBytes = (totalBits + paddingBits) / 8;
        var headerSize = 3 + 1; // signature length + 1 byte for size
        var totalSize = headerSize + dataBytes;
        return totalSize;
    }

    /// <summary>
    /// Serializes the QR code so it can be stored, sent or cached.
    /// </summary>
    /// <remarks>
    /// Writes a "QRR" header (3 bytes), the base size (1 byte), then the bit-packed modules.
    /// The quiet zone is not written, so pick its width again when restoring through <see cref="QRCodeData(byte[], int)"/>.
    /// </remarks>
    public byte[] GetRawData()
    {
        var result = new byte[GetRawDataSize()];
        WriteRawData(result);
        return result;
    }

    /// <summary>
    /// Serializes the QR code into a buffer writer, without allocating a byte array.
    /// </summary>
    /// <param name="writer">Where to write the bytes.</param>
    /// <returns>The number of bytes written.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="writer"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="writer"/> hands out a span shorter than <see cref="GetRawDataSize"/>, against the <see cref="IBufferWriter{T}"/> contract.</exception>
    /// <remarks>
    /// The quiet zone is not written, so pick its width again when restoring.
    /// </remarks>
    public int GetRawData(IBufferWriter<byte> writer)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));
        var totalSize = GetRawDataSize();
        WriteRawData(BufferWriterSpan.Get(writer, totalSize));
        writer.Advance(totalSize);
        return totalSize;
    }

    /// <summary>
    /// Writes the "QRR" header and the payload.
    /// The internal representation is already the serialized payload, so this is a header write plus one copy.
    /// </summary>
    private void WriteRawData(Span<byte> destination)
    {
        destination[0] = 0x51; // 'Q'
        destination[1] = 0x52; // 'R'
        destination[2] = 0x52; // 'R'
        destination[3] = (byte)_baseSize; // only core size without quiet zone
        _bits.CopyTo(destination.Slice(4));
    }

    /// <summary>
    /// Where a finder pattern is, so a renderer can draw the three apart from the other modules.
    /// </summary>
    /// <param name="index">Which pattern: 0 top-left, 1 top-right, 2 bottom-left.</param>
    /// <returns>The pattern's seven by seven modules, light ring included.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is not 0, 1 or 2.</exception>
    /// <remarks>
    /// Coordinates match the indexer and <see cref="GetModuleRectangles"/>: one unit is one module and the origin is the top-left corner including the quiet zone.
    /// In a generated symbol, the light separator keeps dark module runs from crossing a finder edge. Imported raw data can have a damaged separator, so split any run that crosses the edge before styling it.
    /// </remarks>
    public ModuleRect GetFinderPatternRectangle(int index)
    {
        if ((uint)index > 2)
            throw new ArgumentOutOfRangeException(nameof(index), "Pattern index must be 0 (top-left), 1 (top-right), or 2 (bottom-left).");

        new Internals.StandardQrMatrixView(this).GetFinderPatternOrigin(index, out var coreRow, out var coreCol);
        return new ModuleRect(coreCol + _quietZoneSize, coreRow + _quietZoneSize, 7, 7);
    }

    /// <summary>
    /// Whether a core module belongs to one of the three finder patterns.
    /// The caller keeps the position inside the core.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool IsFinderPattern(int row, int col)
    {
        var coreSize = GetCoreSize();

        // Early exit for most common case (middle area)
        if (row >= 7 && row < coreSize - 7 && col >= 7 && col < coreSize - 7)
            return false;

        // Top-left (0,0 to 6,6)
        if (row < 7 && col < 7) return true;

        // Top-right (0, coreSize-7 to coreSize-1, coreSize-1)
        if (row < 7 && col >= coreSize - 7) return true;

        // Bottom-left (coreSize-7, 0 to coreSize-1,6)
        if (row >= coreSize - 7 && col < 7) return true;

        return false;
    }

    /// <summary>
    /// Gets an upper bound on the number of rectangles <see cref="GetModuleRectangles"/> can return, suitable for sizing a pooled buffer for <see cref="TryGetModuleRectangles"/>.
    /// O(1), no matrix scan.
    /// </summary>
    public int GetModuleRectanglesMaxCount() => Internals.ModuleRunScanner.GetMaxRunCount(_baseSize, _baseSize);

    /// <summary>
    /// The dark modules as merged rectangles, for drawing the QR code with any graphics API: SVG paths, draw calls, vector output.
    /// </summary>
    /// <returns>Rectangles that are disjoint and cover exactly the dark modules.</returns>
    /// <remarks>
    /// <para>
    /// Coordinates match the indexer: one unit is one module, the origin is the top-left corner including the quiet zone, <see cref="ModuleRect.X"/> is the column and <see cref="ModuleRect.Y"/> the row.
    /// Scale by the pixel size of one module. <see cref="Size"/> gives the total extent in modules.
    /// </para>
    /// <para>
    /// The three guarantees above are contractual, but the shape and order of the decomposition are not, and may change between versions.
    /// Currently they are maximal horizontal runs in row-major order, the same merge the built-in renderer draws for an unstyled symbol. A styled one draws its finder patterns as whole patterns instead.
    /// </para>
    /// </remarks>
    public ModuleRect[] GetModuleRectangles()
    {
        var view = new Internals.StandardQrMatrixView(this);
        return Internals.ModuleRunScanner.ScanToArray(in view);
    }

    /// <summary>
    /// Writes the rectangles of <see cref="GetModuleRectangles"/> into the buffer you provide, without allocating.
    /// </summary>
    /// <param name="destination">Buffer to receive the rectangles. Size it with <see cref="GetModuleRectanglesMaxCount"/>.</param>
    /// <param name="written">The number of rectangles written, or 0 when the buffer is too small.</param>
    /// <returns><c>false</c> only when <paramref name="destination"/> cannot hold every rectangle.</returns>
    public bool TryGetModuleRectangles(Span<ModuleRect> destination, out int written)
    {
        var view = new Internals.StandardQrMatrixView(this);
        return Internals.ModuleRunScanner.TryScan(in view, destination, out written);
    }

    /// <summary>
    /// Gets the core data size (without quiet zone).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal int GetCoreSize() => _baseSize;

    /// <summary>The core modules as stored: MSB first, row after row, a row as many bits as the core is wide.</summary>
    internal ReadOnlySpan<byte> CoreBits => _bits;

    /// <summary>
    /// Gets the module state at the specified core position (excluding quiet zone), skipping the quiet-zone coordinate translation of the public indexer.
    /// Caller must guarantee 0 &lt;= coreRow/coreCol &lt; core size.
    /// </summary>
    /// <param name="coreRow">Row index in core data (0-based, excluding quiet zone)</param>
    /// <param name="coreCol">Column index in core data (0-based, excluding quiet zone)</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool GetCoreModule(int coreRow, int coreCol)
    {
        var bitIndex = coreRow * _baseSize + coreCol;
        return (_bits[bitIndex >> 3] & (1 << (7 - (bitIndex & 7)))) != 0;
    }

    private void ReadFormat(out QREccLevel eccLevel, out int maskPattern)
    {
        // Every public instance passed this check when it was made. Only an internal blank matrix fails it.
        if (!TryReadFormat(out eccLevel, out maskPattern))
            throw new InvalidOperationException("The QR code holds no format information.");
    }

    /// <summary>
    /// Whether both copies of the format information are the same word a generator writes, and which level and mask it names.
    /// </summary>
    /// <remarks>
    /// An exact match, not the decoder's nearest word within three bits: a generated code always carries the exact word, and a matrix that needs correcting is not one this type restores.
    /// </remarks>
    private bool TryReadFormat(out QREccLevel eccLevel, out int maskPattern)
    {
        // At the positions ModulePlacer.PlaceFormat writes. Row 8 holds copy 1's bits 14-9, 8 and 7 in columns 0-5, 7 and 8,
        // and copy 2's bits 7-0 in its last eight columns, each a run read in one window. The rest lie down column 8.
        var size = _baseSize;
        var row8 = 8 * size;
        var left = ModuleBitPacker.ReadRun(_bits, row8, 9); // column c is bit 8 - c, and column 6 is the timing pattern
        var copy1 = (left >> 3) << 9 | (left >> 1 & 1) << 8 | (left & 1) << 7;
        var copy2 = ModuleBitPacker.ReadRun(_bits, row8 + size - 8, 8);
        for (var row = 0; row < 6; row++)
        {
            if (GetCoreModule(row, 8))
                copy1 |= 1 << row;
        }
        if (GetCoreModule(7, 8))
            copy1 |= 1 << 6;
        for (var i = 8; i < 15; i++)
        {
            if (GetCoreModule(size - 15 + i, 8))
                copy2 |= 1 << i;
        }

        if (copy1 == copy2 && FormatInformationDecoder.TryMatchExact(copy1, out eccLevel, out maskPattern))
            return true;

        eccLevel = default;
        maskPattern = 0;
        return false;
    }

    /// <summary>
    /// Copies core data (without quiet zone) to the destination buffer as one byte (0/1) per module.
    /// </summary>
    /// <param name="destination">Destination buffer (must be at least baseSize * baseSize bytes)</param>
    /// <exception cref="ArgumentException"></exception>
    internal void GetCoreData(Span<byte> destination)
    {
        var totalModules = _baseSize * _baseSize;
        if (destination.Length < totalModules)
            throw new ArgumentException($"Destination span size too small: expected at least {totalModules} bytes (baseSize={_baseSize}), got {destination.Length} bytes");

        // Same layout as the encoder's stream expansion (one 0/1 byte per bit, MSB first),
        // so the whole bytes go through its kernel. A symbol's module count is odd, so the
        // last byte is always partial and stays here.
        var wholeBytes = totalModules >> 3;
        Internals.StandardQR.ModulePlacer.ExpandBits(_bits, wholeBytes, destination);
        for (var m = wholeBytes << 3; m < totalModules; m++)
        {
            destination[m] = (byte)((_bits[m >> 3] >> (7 - (m & 7))) & 1);
        }
    }

    /// <summary>
    /// Sets the core data (without quiet zone) from a one-byte-per-module (0/1) source buffer.
    /// </summary>
    /// <param name="source">Source buffer (must be exactly baseSize * baseSize bytes)</param>
    /// <exception cref="ArgumentException"></exception>
    internal void SetCoreData(ReadOnlySpan<byte> source)
    {
        var totalModules = _baseSize * _baseSize;
        if (source.Length != totalModules)
            throw new ArgumentException($"Source span size mismatch: expected {totalModules} bytes (baseSize={_baseSize}), got {source.Length} bytes");

        // The payload bit stream is flat row-major module order, the same order as the source buffer, so the packer of the Micro QR and
        // rMQR data models writes it, through its entry for modules that are 0 or 1, as the placer's are: every payload byte, its
        // padding bits zero, so a second call replaces the first.
        ModuleBitPacker.PackZeroOrOne(source, _bits);
    }

    private static void ValidateQuietZone(int quietZoneSize)
    {
        // Same bounds as QRCodeGenerator: negative widths break the virtual quiet-zone
        // translation, and the cap keeps the side and its square within int.
        if (quietZoneSize < 0 || quietZoneSize > 10_000)
            throw new ArgumentOutOfRangeException(nameof(quietZoneSize), $"Quiet zone size must be 0-10000, got {quietZoneSize}");
    }

    /// <summary>Serialized payload length in bytes for a core of the given size (bits rounded up to whole bytes).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int PayloadBytes(int baseSize)
    {
        var totalBits = baseSize * baseSize;
        return (totalBits + GetPaddingBits(totalBits)) / 8;
    }

    /// <summary>
    /// Calculates the number of modules per side (excluding quiet zone) for a given QR code version.
    /// </summary>
    /// <param name="version">QR code version (must be in the range 1-40)</param>
    /// <returns>The number of modules per side for the specified QR code version.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int SizeFromVersion(int version) => 21 + (version - 1) * 4;

    /// <summary>
    /// Calculate version from size (without quiet zone) Formula: size = 21 + (version - 1) * 4 Inverse: version = (size - 21) / 4 + 1
    /// </summary>
    /// <param name="sizeWithoutQuietZone"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int VersionFromSize(int sizeWithoutQuietZone) => (sizeWithoutQuietZone - 21) / 4 + 1;

    /// <summary>
    /// Calculate number of padding bits needed to align totalBits to next byte boundary.
    /// </summary>
    /// <param name="totalBits"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int GetPaddingBits(int totalBits)
    {
        var remainder = totalBits % 8;
        return (8 - remainder) % 8;
    }
}
