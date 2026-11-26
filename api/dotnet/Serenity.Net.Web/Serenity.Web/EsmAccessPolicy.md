# EsmAccessPolicy class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Determines who can load the files under an `esm` folder from the `build.esm-manifest` in the folder and [`EsmAccessControlOptions`](./EsmAccessControlOptions.md). See [`EsmAccessControlOptions`](./EsmAccessControlOptions.md) for the rules.

```csharp
public class EsmAccessPolicy
```

## Public Members

| name | description |
| --- | --- |
| [EsmAccessPolicy](EsmAccessPolicy/EsmAccessPolicy.md)(…) | Creates a new instance. |
| [ManifestCheckInterval](EsmAccessPolicy/ManifestCheckInterval.md) { get; set; } | How often the manifest of an `esm` folder is checked for changes, e.g. while tsbuild is watching in development. Default is 2 seconds. |
| [GetAccess](EsmAccessPolicy/GetAccess.md)(…) | Gets the access to the file at the request path. |
| [GetEntryPermission](EsmAccessPolicy/GetEntryPermission.md)(…) | Gets the permission of an entry point, see [`EsmAccessControlOptions`](./EsmAccessControlOptions.md) for the rules. |

## See Also

* **Source:** *[EsmAccessPolicy.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/EsmAccess/EsmAccessPolicy.cs)*