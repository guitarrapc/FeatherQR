// zxing-cpp's .NET package (ZXingCpp) as a CLI of the cross-language benchmark: the protocol in ../cli/Protocol.cs over ZXingCppOperations.
//
//   zxingcpp-net-cli <mode> <op> <symbology> <input> [--ecc E] [--version V] [options]

return Protocol.Run(args, Protocol.PackageIdentity("ZXingCpp", typeof(ZXingCpp.BarcodeReader).Assembly), ZXingCppOperations.Load);
