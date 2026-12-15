using System.Buffers;
using System.Runtime.CompilerServices;
using FeatherQR.Internals;
using FeatherQR.Internals.RmQR;

namespace FeatherQR;

/// <summary>
/// An rMQR code as a module matrix, ready to render, serialize or decode.
/// </summary>
/// <remarks>
/// The matrix is bit-packed and rectangular, 7 to 17 modules high and 27 to 139 wide depending on version, plus the quiet zone.
/// Serialization writes a "QRX" header carrying the symbology and dimensions, then the packed modules.
/// <see cref="SymbolImageWriter"/> writes it as SVG, PNG, raw pixels or text for a terminal, with no other package.
/// </remarks>
public sealed class RmQRCodeData
{
    // =====================================================================
    // Memory Layout
    // =====================================================================
    //
    // RmQRCodeData stores CORE modules only (no quiet zone), bit-packed
    // MSB-first in flat row-major order, zero-padded to a whole byte, and the
    // packed bits ARE the serialization payload. See QRCodeData for why
    // the layout is not a byte per module.
    //
    // The difference that matters here is that rMQR is RECTANGULAR, so there is
    // no single "size": the row stride is _coreWidth, and width and height are
    // tracked separately everywhere.
    //
    //   bitIndex = coreRow * _coreWidth + coreCol        // stride is the WIDTH
    //   dark(coreRow, coreCol) = (_bits[bitIndex >> 3] >> (7 - (bitIndex & 7))) & 1
    //
    // The bounds check is asymmetric for the same reason: rows are compared
    // against _height / _coreHeight and columns against _width / _coreWidth.
    // Versions run R7x43 to R17x139, 7-17 modules high and 27-139 wide, and the
    // specification asks for a 2-module quiet zone (Standard QR uses 4).
    //
    // ┌─────────────────────────────────────────────────────────┐
    // │ Example (R7x43, QuietZone = 2)                          │
    // ├─────────────────────────────────────────────────────────┤
    // │ _coreWidth: 43, _coreHeight: 7 (no quiet zone)          │
    // │ _quietZoneSize: 2 (border width)                        │
    // │ _width: 47, _height: 11 (including quiet zone)          │
    // │ _bits.Length: 38 bytes (ceil(43 * 7 / 8))               │
    // │   (byte-per-module over the same 47×11: 517 bytes)      │
    // └─────────────────────────────────────────────────────────┘
    //
    // The quiet zone is VIRTUAL: it is all-light by definition, so the public
    // indexer answers false outside the core area instead of storing border
    // modules. _width/_height/_quietZoneSize only affect coordinate translation.
    //
    // Visual Representation (47×11 with QuietZone=2), showing the whole height:
    //
    //     0   1   2   3 ... 44  45  46
    //   ┌───┬───┬───┬───┬───┬───┬───┬───┐
    // 0 │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ ← QuietZone (row 0-1)
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    // 1 │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    // 2 │ Q │ Q │ C │ C │...│ C │ Q │ Q │ ← Core starts (row 2-8, col 2-44)
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    // 3 │ Q │ Q │ C │ C │...│ C │ Q │ Q │
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    //   │...│...│...│...│...│...│...│...│
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    // 8 │ Q │ Q │ C │ C │...│ C │ Q │ Q │ ← Core ends
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    // 9 │ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │ ← QuietZone (row 9-10)
    //   ├───┼───┼───┼───┼───┼───┼───┼───┤
    // 10│ Q │ Q │ Q │ Q │...│ Q │ Q │ Q │
    //   └───┴───┴───┴───┴───┴───┴───┴───┘
    //
    // Q = QuietZone (VIRTUAL, not stored, indexer returns false)
    // C = Core modules (stored bit-packed in _bits)
    //
    // ┌─────────────────────────────────────────────────────────┐
    // │ Bit Mapping (core only, row-major, MSB-first)           │
    // ├─────────────────────────────────────────────────────────┤
    // │ coreRow  = row - _quietZoneSize                         │
    // │ coreCol  = col - _quietZoneSize                         │
    // │   (outside the core extents → quiet zone → false)       │
    // │ bitIndex = coreRow × _coreWidth + coreCol               │
    // │                                                         │
    // │ Example: Access (row=3, col=5) at R7x43, QuietZone=2    │
    // │   → coreRow = 1, coreCol = 3                            │
    // │   → bitIndex = 1 × 43 + 3 = 46                          │
    // │   → _bits[5], bit 1 (= 7 - (46 & 7))                    │
    // └─────────────────────────────────────────────────────────┘
    //
    // =====================================================================
    // Serialization / Deserialization
    // =====================================================================
    //
    // The "QRX" container names the symbology and both dimensions, so one
    // reader can tell an rMQR payload from a Micro QR one. Here the width and
    // height bytes genuinely differ, which is what lets a reader recover the
    // rectangle. Standard QR keeps its own 4-byte "QRR" header with one size.
    //
    // ┌──────────────────────────────────────────────────────────┐
    // │ Serialization (GetRawData)                               │
    // ├──────────────────────────────────────────────────────────┤
    // │ _bits (already the packed payload)                       │
    // │   ↓ copy                                                 │
    // │ rawData ("QRX" + type + width + height + _bits)          │
    // │           3B     1B      1B       1B                     │
    // └──────────────────────────────────────────────────────────┘
    //
    // ┌──────────────────────────────────────────────────────────┐
    // │ Deserialization (Constructor)                            │
    // ├──────────────────────────────────────────────────────────┤
    // │ rawData ("QRX" + type + width + height + packed bits)    │
    // │   ↓ copy (padding bits masked to zero)                   │
    // │ _bits                                                    │
    // └──────────────────────────────────────────────────────────┘

    private readonly byte[] _bits;
    private readonly int _coreWidth;
    private readonly int _coreHeight;
    private readonly int _quietZoneSize;
    private readonly int _width;
    private readonly int _height;

    /// <summary>Width in modules, quiet zone included.</summary>
    public int Width => _width;

    /// <summary>Height in modules, quiet zone included.</summary>
    public int Height => _height;

    /// <summary>The rMQR code version.</summary>
    public RmQRVersion Version { get; }

    /// <summary>
    /// The error correction level the rMQR code was written at, read from its format information.
    /// </summary>
    /// <remarks>
    /// rMQR has one data mask, so there is no mask pattern to report.
    /// It is read when asked, so the generator does no extra work for it.
    /// </remarks>
    public RmQREccLevel EccLevel
    {
        get
        {
            // Every public instance passed this check when it was made. Only an internal blank matrix fails it.
            if (!TryReadFormat(out var eccLevel))
                throw new InvalidOperationException("The rMQR code holds no format information.");
            return eccLevel;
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
    /// <exception cref="IndexOutOfRangeException">Thrown when <paramref name="row"/> is negative or not less than <see cref="Height"/>, or <paramref name="col"/> is negative or not less than <see cref="Width"/>.</exception>
    public bool this[int row, int col]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if ((uint)row >= (uint)_height || (uint)col >= (uint)_width)
                throw new IndexOutOfRangeException();

            var coreRow = row - _quietZoneSize;
            var coreCol = col - _quietZoneSize;
            if ((uint)coreRow >= (uint)_coreHeight || (uint)coreCol >= (uint)_coreWidth)
                return false; // virtual quiet zone

            var bitIndex = coreRow * _coreWidth + coreCol;
            return (_bits[bitIndex >> 3] & (1 << (7 - (bitIndex & 7)))) != 0;
        }
    }

    /// <summary>
    /// Creates an empty matrix sized for the given version.
    /// </summary>
    /// <param name="version">The rMQR code version.</param>
    /// <param name="quietZoneSize">Width of the light border in modules. The specification asks for 2, narrower than the 4 Standard QR uses.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the version is not an rMQR version or the quiet zone size is out of range.</exception>
    /// <remarks>
    /// The generator fills it. It is not public because nothing public can draw into it, and a public instance always carries format information.
    /// </remarks>
    internal RmQRCodeData(RmQRVersion version, int quietZoneSize)
    {
        if (!RmQRConstants.IsValidVersion(version))
            throw new ArgumentOutOfRangeException(nameof(version), $"Invalid rMQR version: {version}");
        ValidateQuietZone(quietZoneSize);

        Version = version;
        _coreWidth = RmQRConstants.GetWidth(version);
        _coreHeight = RmQRConstants.GetHeight(version);
        _quietZoneSize = quietZoneSize;
        _width = _coreWidth + quietZoneSize * 2;
        _height = _coreHeight + quietZoneSize * 2;
        _bits = new byte[(_coreWidth * _coreHeight + 7) / 8];
    }

    /// <summary>
    /// Restores an rMQR code from bytes written by <see cref="GetRawData()"/>.
    /// </summary>
    /// <remarks>
    /// The serialized form is a "QRX" header (3 bytes), the symbology (1 byte), the width and height (1 byte each), then the bit-packed modules.
    /// It holds the core modules only, so the quiet zone is chosen again here and need not match the one the code was serialized with.
    /// </remarks>
    /// <param name="rawData">The serialized rMQR code.</param>
    /// <param name="quietZoneSize">Width of the light border in modules. 2 is the standard width.</param>
    /// <exception cref="InvalidDataException">Thrown when the data is not a serialized rMQR code, or when its two copies of the format information are not the words a generator writes for its version.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the data ends before the matrix is filled.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rawData"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the quiet zone size is out of range.</exception>
    public RmQRCodeData(byte[] rawData, int quietZoneSize) : this((rawData ?? throw new ArgumentNullException(nameof(rawData))).AsSpan(), quietZoneSize)
    {
    }

    /// <inheritdoc cref="RmQRCodeData(byte[], int)"/>
    public RmQRCodeData(ReadOnlySpan<byte> rawData, int quietZoneSize)
    {
        ValidateQuietZone(quietZoneSize);
        if (rawData.Length < 6)
            throw new InvalidDataException($"Invalid rMQR code data: too short ({rawData.Length} bytes).");
        if (rawData[0] != 0x51 || rawData[1] != 0x52 || rawData[2] != 0x58) // "QRX"
            throw new InvalidDataException("Invalid rMQR code data: header mismatch.");
        if (rawData[3] != RmQRConstants.SymbolTypeRmQR)
            throw new InvalidDataException($"Invalid rMQR code data: unexpected symbol type {rawData[3]}.");

        int width = rawData[4];
        int height = rawData[5];
        if (!RmQRConstants.TryGetVersion(height, width, out var version))
            throw new InvalidDataException($"Invalid rMQR code size: {width}x{height} (width x height).");

        Version = version;
        _coreWidth = width;
        _coreHeight = height;
        _quietZoneSize = quietZoneSize;
        _width = width + quietZoneSize * 2;
        _height = height + quietZoneSize * 2;

        var totalBits = width * height;
        var payloadBytes = (totalBits + 7) / 8;
        if (rawData.Length - 6 < payloadBytes)
            throw new InvalidOperationException($"Insufficient data: expected {totalBits} bits, got {Math.Max(rawData.Length - 6, 0) * 8}.");

        _bits = rawData.Slice(6, payloadBytes).ToArray();

        // Canonicalize: zero the padding bits of the final byte.
        var remainder = totalBits & 7;
        if (remainder != 0)
        {
            _bits[_bits.Length - 1] &= (byte)(0xFF << (8 - remainder));
        }

        // EccLevel reads the format information, so an instance without one is not made
        if (!TryReadFormat(out _))
            throw new InvalidDataException("Invalid rMQR code data: the format information is not a word a generator writes for this version.");
    }

    private static void ValidateQuietZone(int quietZoneSize)
    {
        // Same bounds as the Micro QR data type: negative widths break the virtual
        // quiet-zone translation, and a hard cap keeps size arithmetic overflow-free.
        if (quietZoneSize < 0 || quietZoneSize > 10_000)
            throw new ArgumentOutOfRangeException(nameof(quietZoneSize), $"Quiet zone size must be 0-10000, got {quietZoneSize}");
    }

    /// <summary>How many bytes <see cref="GetRawData()"/> produces for this rMQR code.</summary>
    public int GetRawDataSize() => 6 + (_coreWidth * _coreHeight + 7) / 8;

    /// <summary>
    /// Serializes the rMQR code so it can be stored, sent or cached.
    /// </summary>
    /// <remarks>
    /// Writes a "QRX" header (3 bytes), the symbology (1 byte), the width and height (1 byte each), then the bit-packed modules.
    /// The quiet zone is not written, so pick its width again when restoring.
    /// </remarks>
    public byte[] GetRawData()
    {
        var result = new byte[GetRawDataSize()];
        WriteRawData(result);
        return result;
    }

    /// <summary>
    /// Serializes the rMQR code into a buffer writer, without allocating a byte array.
    /// </summary>
    /// <param name="writer">Where to write the bytes.</param>
    /// <returns>The number of bytes written.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="writer"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="writer"/> hands out a span shorter than <see cref="GetRawDataSize"/>, against the <see cref="IBufferWriter{T}"/> contract.</exception>
    public int GetRawData(IBufferWriter<byte> writer)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));
        var totalSize = GetRawDataSize();
        WriteRawData(BufferWriterSpan.Get(writer, totalSize));
        writer.Advance(totalSize);
        return totalSize;
    }

    private void WriteRawData(Span<byte> destination)
    {
        destination[0] = 0x51; // 'Q'
        destination[1] = 0x52; // 'R'
        destination[2] = 0x58; // 'X'
        destination[3] = RmQRConstants.SymbolTypeRmQR;
        destination[4] = (byte)_coreWidth;
        destination[5] = (byte)_coreHeight;
        _bits.CopyTo(destination.Slice(6));
    }

    /// <summary>
    /// Where the finder pattern is, so a renderer can draw it apart from the other modules.
    /// </summary>
    /// <returns>The pattern's seven by seven modules, light ring included.</returns>
    /// <remarks>
    /// Coordinates match the indexer and <see cref="GetModuleRectangles"/>: one unit is one module and the origin is the top-left corner including the quiet zone.
    /// In a generated symbol, the light separator keeps dark module runs from crossing this edge. Imported raw data can have a damaged separator, so split any run that crosses the edge before styling it.
    /// The finder sub pattern at the bottom right is not part of it.
    /// </remarks>
    public ModuleRect GetFinderPatternRectangle() => new(_quietZoneSize, _quietZoneSize, 7, 7);

    /// <summary>
    /// Gets an upper bound on the number of rectangles <see cref="GetModuleRectangles"/> can return, suitable for sizing a pooled buffer for <see cref="TryGetModuleRectangles"/>.
    /// O(1), no matrix scan.
    /// </summary>
    public int GetModuleRectanglesMaxCount() => ModuleRunScanner.GetMaxRunCount(_coreWidth, _coreHeight);

    /// <summary>
    /// The dark modules as merged rectangles, for drawing the rMQR code with any graphics API: SVG paths, draw calls, vector output.
    /// </summary>
    /// <returns>Rectangles that are disjoint and cover exactly the dark modules.</returns>
    /// <remarks>
    /// <para>
    /// Coordinates match the indexer: one unit is one module, the origin is the top-left corner including the quiet zone, <see cref="ModuleRect.X"/> is the column and <see cref="ModuleRect.Y"/> the row.
    /// Scale by the pixel size of one module. <see cref="Width"/> and <see cref="Height"/> give the total extent in modules.
    /// </para>
    /// <para>
    /// The three guarantees above are contractual, but the shape and order of the decomposition are not, and may change between versions.
    /// Currently they are maximal horizontal runs in row-major order, the same merge the built-in renderer draws for an unstyled symbol. A styled one draws its finder patterns as whole patterns instead.
    /// </para>
    /// </remarks>
    public ModuleRect[] GetModuleRectangles()
    {
        var view = new RmQRMatrixView(this);
        return ModuleRunScanner.ScanToArray(in view);
    }

    /// <summary>
    /// Writes the rectangles of <see cref="GetModuleRectangles"/> into the buffer you provide, without allocating.
    /// </summary>
    /// <param name="destination">Buffer to receive the rectangles. Size it with <see cref="GetModuleRectanglesMaxCount"/>.</param>
    /// <param name="written">The number of rectangles written, or 0 when the buffer is too small.</param>
    /// <returns><c>false</c> only when <paramref name="destination"/> cannot hold every rectangle.</returns>
    public bool TryGetModuleRectangles(Span<ModuleRect> destination, out int written)
    {
        var view = new RmQRMatrixView(this);
        return ModuleRunScanner.TryScan(in view, destination, out written);
    }

    /// <summary>Gets the core matrix width (quiet zone excluded).</summary>
    internal int GetCoreWidth() => _coreWidth;

    /// <summary>Gets the core matrix height (quiet zone excluded).</summary>
    internal int GetCoreHeight() => _coreHeight;

    /// <summary>The core modules as stored: MSB first, row after row, a row as many bits as the core is wide.</summary>
    internal ReadOnlySpan<byte> CoreBits => _bits;

    /// <summary>Reads a core module without quiet-zone translation (caller guarantees bounds).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool GetCoreModule(int coreRow, int coreCol)
    {
        var bitIndex = coreRow * _coreWidth + coreCol;
        return (_bits[bitIndex >> 3] & (1 << (7 - (bitIndex & 7)))) != 0;
    }

    /// <summary>
    /// Whether both copies of the format information are exactly the words a generator writes for this version, and which level they name.
    /// </summary>
    /// <remarks>
    /// Exact, not within the decoder's three bits: a generated code always carries the exact words, and a matrix that needs correcting is not one this type restores.
    /// </remarks>
    private bool TryReadFormat(out RmQREccLevel eccLevel)
    {
        // Each copy's block is five rows of three consecutive modules, bit 5c + r in row r and column c, so a row is a run read in one window.
        // The sub-finder side's last three bits run along one row too. The finder side's last three run down a column, one read each.
        RmQRConstants.GetFormatBlock(subFinderSide: false, _coreHeight, _coreWidth, out var finderRow, out var finderCol);
        RmQRConstants.GetFormatBlock(subFinderSide: true, _coreHeight, _coreWidth, out var subFinderRow, out var subFinderCol);
        var finderSide = 0;
        var subFinderSide = 0;
        for (var r = 0; r < 5; r++)
        {
            // Column c of the block is bit 2 - c of the run
            var f = ModuleBitPacker.ReadRun(_bits, (finderRow + r) * _coreWidth + finderCol, 3);
            finderSide |= (f >> 2 & 1) << r | (f >> 1 & 1) << (5 + r) | (f & 1) << (10 + r);
            var s = ModuleBitPacker.ReadRun(_bits, (subFinderRow + r) * _coreWidth + subFinderCol, 3);
            subFinderSide |= (s >> 2 & 1) << r | (s >> 1 & 1) << (5 + r) | (s & 1) << (10 + r);
        }
        for (var k = 0; k < 3; k++)
        {
            RmQRConstants.GetFormatTail(k, subFinderSide: false, _coreHeight, _coreWidth, out var row, out var col);
            if (GetCoreModule(row, col))
                finderSide |= 1 << (15 + k);
        }
        RmQRConstants.GetFormatTail(0, subFinderSide: true, _coreHeight, _coreWidth, out var tailRow, out var tailCol);
        var tail = ModuleBitPacker.ReadRun(_bits, tailRow * _coreWidth + tailCol, 3);
        subFinderSide |= (tail >> 2 & 1) << 15 | (tail >> 1 & 1) << 16 | (tail & 1) << 17;

        // The level is the finder side's top bit under its XOR mask, so only its words can match
        eccLevel = (RmQREccLevel)((finderSide ^ RmQRConstants.FormatXorFinderSide) >> 17 & 1);
        if (finderSide == RmQRFormatInformationDecoder.Word(Version, eccLevel, subFinderSide: false)
            && subFinderSide == RmQRFormatInformationDecoder.Word(Version, eccLevel, subFinderSide: true))
        {
            return true;
        }

        eccLevel = default;
        return false;
    }

    /// <summary>
    /// Unpacks the core matrix into a byte-per-module buffer (0 = light, 1 = dark), row-major over the core width, the format consumed by the matrix decoder.
    /// </summary>
    internal void GetCoreData(Span<byte> destination)
    {
        var totalModules = _coreWidth * _coreHeight;
        if (destination.Length < totalModules)
            throw new ArgumentException($"Destination span too small: required {totalModules} bytes, got {destination.Length}", nameof(destination));

        ModuleBitPacker.Unpack(_bits, destination.Slice(0, totalModules));
    }

    /// <summary>
    /// Packs a byte-per-module core matrix (0 = light, non-zero = dark, row-major over the core width) into the internal bit representation.
    /// </summary>
    internal void SetCoreData(ReadOnlySpan<byte> source)
    {
        var totalModules = _coreWidth * _coreHeight;
        if (source.Length != totalModules)
            throw new ArgumentException($"Source span size mismatch: expected {totalModules} bytes ({_coreWidth}x{_coreHeight}), got {source.Length} bytes");

        // Replace, don't merge: Pack writes every packed byte (padding bits zero), so
        // repeated calls cannot leak dark modules from an earlier matrix.
        ModuleBitPacker.Pack(source, _bits);
    }
}
