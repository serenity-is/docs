# LayoutFilePermissions class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Helpers for the permissions of [`LayoutScriptFileAttribute`](./LayoutScriptFileAttribute.md) and [`LayoutCssFileAttribute`](./LayoutCssFileAttribute.md). As elsewhere, a null or empty permission is invalid and denies access, it does not mean public.

```csharp
public static class LayoutFilePermissions
```

## Public Members

| name | description |
| --- | --- |
| static [ByPath](LayoutFilePermissions/ByPath.md)(…) | Builds a dictionary of the permission of each file path. When a path is declared more than once, it is public if any of the declarations is public, otherwise the permissions are combined with "&#x7C;". Null or empty permissions are kept as "DENY". |
| static [IsGranted](LayoutFilePermissions/IsGranted.md)(…) | Returns true if the file with the permission can be included for the current user. Only public files are included when there is no permission service, and a file with a null or empty permission is never included. |
| static [IsPublic](LayoutFilePermissions/IsPublic.md)(…) | Returns true if the file permission is public ("*"), e.g. the file is included for everyone, including anonymous users. |

## See Also

* **Source:** *[LayoutFilePermissions.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/Bundling/LayoutFilePermissions.cs)*