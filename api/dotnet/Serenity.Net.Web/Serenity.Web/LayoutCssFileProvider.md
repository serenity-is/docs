# LayoutCssFileProvider class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Default implementation of [`ILayoutCssFileProvider`](./ILayoutCssFileProvider.md), which discovers [`LayoutCssFileAttribute`](./LayoutCssFileAttribute.md)s from the type source, filters them by the registered IFeatureToggles and an optional filter, and returns them ordered with duplicates removed.

```csharp
public class LayoutCssFileProvider : ILayoutCssFileProvider
```

| parameter | description |
| --- | --- |
| typeSource | The type source. |
| serviceProvider | The service provider, used to resolve the optional IFeatureToggles. |
| options | The layout CSS file options. |

## Public Members

| name | description |
| --- | --- |
| [LayoutCssFileProvider](LayoutCssFileProvider/LayoutCssFileProvider.md)(…) | Default implementation of [`ILayoutCssFileProvider`](./ILayoutCssFileProvider.md), which discovers [`LayoutCssFileAttribute`](./LayoutCssFileAttribute.md)s from the type source, filters them by the registered IFeatureToggles and an optional filter, and returns them ordered with duplicates removed. |
| [GetAllFiles](LayoutCssFileProvider/GetAllFiles.md)() |  |
| [GetFiles](LayoutCssFileProvider/GetFiles.md)() |  |
| [GetPermission](LayoutCssFileProvider/GetPermission.md)(…) |  |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | One of the required arguments is `null`. |

## Remarks

Initializes a new instance of the [`LayoutCssFileProvider`](./LayoutCssFileProvider.md) class.

## See Also

* interface [ILayoutCssFileProvider](./ILayoutCssFileProvider.md)
* **Source:** *[LayoutCssFileProvider.cs](https://github.com/serenity-is/Serenity/blob/7ad755dabcded95ce7a7bf92731e81be0b506a07/src/web/Mvc/Bundling/LayoutCssFiles/LayoutCssFileProvider.cs)*