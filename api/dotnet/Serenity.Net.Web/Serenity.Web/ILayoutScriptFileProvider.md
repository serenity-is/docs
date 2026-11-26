# ILayoutScriptFileProvider interface
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Abstraction for a provider of layout script files declared with [`LayoutScriptFileAttribute`](./LayoutScriptFileAttribute.md).

```csharp
public interface ILayoutScriptFileProvider
```

## Members

| name | description |
| --- | --- |
| [GetAllFiles](ILayoutScriptFileProvider/GetAllFiles.md)(…) | Gets the list of files like [`GetFiles`](./ILayoutScriptFileProvider/GetFiles.md) or [`GetModuleFiles`](./ILayoutScriptFileProvider/GetModuleFiles.md), but regardless of the permissions of the current user, e.g. for file watchers. |
| [GetFiles](ILayoutScriptFileProvider/GetFiles.md)() | Gets the list of app relative (`~/`) JS file urls to include in the layout, in the order they should be included, with duplicates removed. Files with a permission the current user lacks are left out. These don't include the ES modules, see [`GetModuleFiles`](./ILayoutScriptFileProvider/GetModuleFiles.md). |
| [GetModuleFiles](ILayoutScriptFileProvider/GetModuleFiles.md)() | Gets the list of app relative (`~/`) urls of the ES modules to include in the layout, in the order they should be included, with duplicates removed. Files with a permission the current user lacks are left out. |
| [GetPermission](ILayoutScriptFileProvider/GetPermission.md)(…) | Gets the permission required to include the file, see [`Permission`](./LayoutScriptFileAttribute/Permission.md), or "*" (public) for a provider that does not support permissions. |

## See Also

* **Source:** *[LayoutScriptFileProvider.cs](https://github.com/serenity-is/Serenity/blob/7ad755dabcded95ce7a7bf92731e81be0b506a07/src/web/Mvc/Bundling/LayoutScriptFiles/LayoutScriptFileProvider.cs)*