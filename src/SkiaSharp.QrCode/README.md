# SkiaSharp.QrCode

From 2.0.0 this package contains no code. It only depends on [FeatherQR.SkiaSharp](https://www.nuget.org/packages/FeatherQR.SkiaSharp), so that an existing reference still restores:

```xml
<PackageReference Include="SkiaSharp.QrCode" Version="2.0.0" />
```

Code written for 1.x needs changes. The namespaces are now `FeatherQR` (generators, decoders, data types) and `FeatherQR.SkiaSharp` (image builders, `SymbolRenderer`, bitmap decoding), and some types and members have new names. The [Migration Guide](https://github.com/guitarrapc/FeatherQR/blob/main/docs/migration.md) has a prompt for coding agents, a table of the renames, and examples. A library compiled against 1.x does not run with this package.

For new projects, start with [FeatherQR](https://www.nuget.org/packages/FeatherQR), also when your app uses SkiaSharp. Add `FeatherQR.SkiaSharp` for ready-made SkiaSharp builders.

```xml
<PackageReference Include="FeatherQR" Version="2.0.0" />
```
