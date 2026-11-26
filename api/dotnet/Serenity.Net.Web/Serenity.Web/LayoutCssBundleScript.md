# LayoutCssBundleScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

A predefined dynamic CSS bundle that concatenates the layout CSS files declared with [`LayoutCssFileAttribute`](./LayoutCssFileAttribute.md). It is registered under [`ScriptName`](./LayoutCssBundleScript/ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://CssBundle.LayoutCssFiles`) or rendered with `@Html.Stylesheet("dynamic://CssBundle.LayoutCssFiles")`.

```csharp
public class LayoutCssBundleScript : DynamicScript, ICacheSuffix
```

| parameter | description |
| --- | --- |
| fileProvider | The layout CSS file provider. |
| bundleBuilder | The CSS bundle builder. |
| filter | An optional filter applied to the file urls, e.g. to exclude the files of an assembly. |

## Public Members

| name | description |
| --- | --- |
| [LayoutCssBundleScript](LayoutCssBundleScript/LayoutCssBundleScript.md)(…) | A predefined dynamic CSS bundle that concatenates the layout CSS files declared with [`LayoutCssFileAttribute`](./LayoutCssFileAttribute.md). It is registered under [`ScriptName`](./LayoutCssBundleScript/ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://CssBundle.LayoutCssFiles`) or rendered with `@Html.Stylesheet("dynamic://CssBundle.LayoutCssFiles")`. |
| [CacheSuffix](LayoutCssBundleScript/CacheSuffix.md) { get; } |  |
| override [GetScript](LayoutCssBundleScript/GetScript.md)() |  |
| const [ScriptName](LayoutCssBundleScript/ScriptName.md) | The predefined registration name of the layout CSS bundle. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | One of the arguments is `null`. |

## Remarks

The files are the ones [`GetFiles`](./ILayoutCssFileProvider/GetFiles.md) returns for the current request, e.g. filtered by feature toggles and the permissions of the current user. A hash of the file list is the [`CacheSuffix`](./LayoutCssBundleScript/CacheSuffix.md), so each distinct file set is generated and cached separately, and has its own content hash in urls. The bundle itself is public, as it only contains the files the requesting user may load. Initializes a new instance of the [`LayoutCssBundleScript`](./LayoutCssBundleScript.md) class.

## See Also

* class [DynamicScript](../../Serenity.Net.Services/Serenity.Web/DynamicScript.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* **Source:** *[LayoutCssBundleScript.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/Bundling/LayoutCssFiles/LayoutCssBundleScript.cs)*