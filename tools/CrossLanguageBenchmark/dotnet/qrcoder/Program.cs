// QRCoder as a CLI of the cross-language benchmark: the protocol in ../cli/Protocol.cs over QRCoderOperations.
//
//   qrcoder-cli <mode> <op> <symbology> <input> [--ecc E] [--version V] [options]

return Protocol.Run(args, Protocol.PackageIdentity("QRCoder", typeof(QRCoder.QRCodeGenerator).Assembly), QRCoderOperations.Load);
