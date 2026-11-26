# ILayoutCssFileProvider interface
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Abstraction for a provider of layout CSS files declared with [`LayoutCssFileAttribute`](./LayoutCssFileAttribute.md).

```csharp
public interface ILayoutCssFileProvider
```

## Members

| name | description |
| --- | --- |
| [GetAllFiles](ILayoutCssFileProvider/GetAllFiles.md)() | Gets the list of files like [`GetFiles`](./ILayoutCssFileProvider/GetFiles.md), but regardless of the permissions of the current user, e.g. for file watchers. |
| [GetFiles](ILayoutCssFileProvider/GetFiles.md)() | Gets the list of app relative (`~/`) CSS file urls to include in the layout, in the order they should be included, with duplicates removed. Files with a permission the current user lacks are left out. |
| [GetPermission](ILayoutCssFileProvider/GetPermission.md)(…) | Gets the permission required to include the file, see [`Permission`](./LayoutCssFileAttribute/Permission.md), or "*" (public) for a provider that does not support permissions. |

## See Also

* **Source:** *[LayoutCssFileProvider.cs](https://github.com/serenity-is/Serenity/blob/7ad755dabcded95ce7a7bf92731e81be0b506a07/src/web/Mvc/Bundling/LayoutCssFiles/LayoutCssFileProvider.cs)*