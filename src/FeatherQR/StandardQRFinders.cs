using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR;

/// <summary>
/// What the Micro QR and rMQR image decoders are given to tell a Standard QR symbol's finders from their own: Standard QR's test of three finders (<see cref="QRImageDecoder.AreSymbolFinders"/>).
/// </summary>
/// <remarks>
/// It composes symbologies, so it sits outside the internals, beside the public decoders that hand it over (qrcode-symbologies.md, Internal organization).
/// </remarks>
internal static class StandardQRFinders
{
    /// <summary>One instance for every call, so a decode allocates none.</summary>
    internal static readonly ThreeFinderSymbolTest AreSymbolFinders = QRImageDecoder.AreSymbolFinders;
}
