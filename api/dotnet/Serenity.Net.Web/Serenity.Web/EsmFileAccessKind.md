# EsmFileAccessKind enumeration
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

The kind of access to a file that [`EsmAccessPolicy`](./EsmAccessPolicy.md) determines.

```csharp
public enum EsmFileAccessKind
```

## Values

| name | value | description |
| --- | --- | --- |
| NotHandled | `0` | Not an ESM file the policy handles, e.g. outside an `esm` folder or in one without a manifest (unless [`MissingManifestPermission`](./EsmAccessControlOptions/MissingManifestPermission.md) says otherwise), which is served as usual. |
| Hidden | `1` | A file that is never served, e.g. the manifest itself. |
| Public | `2` | A file that is served to everyone, including anonymous users. |
| Restricted | `3` | A file that is served only to users with one of the permissions. |

## See Also

* **Source:** *[EsmFileAccessKind.cs](https://github.com/serenity-is/Serenity/blob/4ea74892cec9f10e8958960922d2145792261713/src/web/Mvc/EsmAccess/EsmFileAccessKind.cs)*