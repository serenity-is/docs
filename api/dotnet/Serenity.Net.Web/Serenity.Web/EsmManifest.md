# EsmManifest class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

The contents of the `build.esm-manifest` file that tsbuild writes to an `esm` folder.

```csharp
public class EsmManifest
```

## Public Members

| name | description |
| --- | --- |
| [EsmManifest](EsmManifest/EsmManifest.md)() | The default constructor. |
| static [Parse](EsmManifest/Parse.md)(…) | Parses a manifest. |
| [Entries](EsmManifest/Entries.md) { get; set; } | The entry point output paths, relative to the `esm` folder. |
| [Files](EsmManifest/Files.md) { get; set; } | The output paths relative to the `esm` folder, mapped to the indexes of the entries (in [`Entries`](./EsmManifest/Entries.md)) that reach them. |
| [Version](EsmManifest/Version.md) { get; set; } | The manifest format version. |
| const [FileName](EsmManifest/FileName.md) | The name of the manifest file in an `esm` folder. |

## See Also

* **Source:** *[EsmManifest.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/EsmAccess/EsmManifest.cs)*