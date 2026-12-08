// ZXing.Net as a CLI of the cross-language benchmark: the protocol in ../cli/Protocol.cs over ZXingNetOperations.
//
//   zxing-net-cli <mode> <op> <symbology> <input> [--ecc E] [--version V] [options]

return Protocol.Run(args, Protocol.PackageIdentity("ZXing.Net", typeof(ZXing.BarcodeFormat).Assembly), ZXingNetOperations.Load);
