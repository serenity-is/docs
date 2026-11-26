# EsmAccessApplicationBuilderExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Contains the extension to add the ESM access control to the request pipeline

```csharp
public static class EsmAccessApplicationBuilderExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [UseEsmAccessControl](EsmAccessApplicationBuilderExtensions/UseEsmAccessControl.md)(…) | Adds the ESM access control, which serves the files under `esm` folders only to users who may load them, if it is enabled with [`Enabled`](../Serenity.Web/EsmAccessControlOptions/Enabled.md) (the `EsmAccessControl` section of appsettings.json). Call it before `UseStaticFiles`, as it must run before the files are served. See [`EsmAccessControlOptions`](../Serenity.Web/EsmAccessControlOptions.md) for the rules. |

## See Also

* **Source:** *[EsmAccessApplicationBuilderExtensions.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/EsmAccess/EsmAccessApplicationBuilderExtensions.cs)*