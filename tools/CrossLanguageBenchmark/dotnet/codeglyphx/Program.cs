// CodeGlyphX as a CLI of the cross-language benchmark: the protocol in ../cli/Protocol.cs over CodeGlyphXOperations.
//
//   codeglyphx-cli <mode> <op> <symbology> <input> [--ecc E] [--version V] [options]

return Protocol.Run(args, Protocol.PackageIdentity("CodeGlyphX", typeof(CodeGlyphX.QrCodeEncoder).Assembly), CodeGlyphXOperations.Load);
