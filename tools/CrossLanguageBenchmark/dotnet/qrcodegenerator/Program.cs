// QR Code generator for .NET (Net.Codecrete.QrCodeGenerator) as a CLI of the cross-language benchmark: the protocol in ../cli/Protocol.cs
// over QrCodeGeneratorOperations.
//
//   qrcodegenerator-cli <mode> <op> <symbology> <input> [--ecc E] [--version V] [options]

return Protocol.Run(args, Protocol.PackageIdentity("Net.Codecrete.QrCodeGenerator", typeof(Net.Codecrete.QrCodeGenerator.QrCode).Assembly), QrCodeGeneratorOperations.Load);
