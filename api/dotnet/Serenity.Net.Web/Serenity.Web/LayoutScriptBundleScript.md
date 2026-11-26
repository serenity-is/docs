# LayoutScriptBundleScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

A predefined dynamic script bundle that concatenates the layout JS files declared with [`LayoutScriptFileAttribute`](./LayoutScriptFileAttribute.md). It is registered under [`ScriptName`](./LayoutScriptBundleScript/ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://Bundle.LayoutScriptFiles`) or rendered with `@Html.Script("dynamic://Bundle.LayoutScriptFiles")`.

```csharp
public class LayoutScriptBundleScript : DynamicScript, ICacheSuffix
```

| parameter | description |
| --- | --- |
| fileProvider | The layout script file provider. |
| bundleBuilder | The script bundle builder. |
| filter | An optional filter applied to the file urls, e.g. to exclude the files of an assembly. |

## Public Members

| name | description |
| --- | --- |
| [LayoutScriptBundleScript](LayoutScriptBundleScript/LayoutScriptBundleScript.md)(…) | A predefined dynamic script bundle that concatenates the layout JS files declared with [`LayoutScriptFileAttribute`](./LayoutScriptFileAttribute.md). It is registered under [`ScriptName`](./LayoutScriptBundleScript/ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://Bundle.LayoutScriptFiles`) or rendered with `@Html.Script("dynamic://Bundle.LayoutScriptFiles")`. |
| [CacheSuffix](LayoutScriptBundleScript/CacheSuffix.md) { get; } |  |
| override [GetScript](LayoutScriptBundleScript/GetScript.md)() |  |
| const [ScriptName](LayoutScriptBundleScript/ScriptName.md) | The predefined registration name of the layout script bundle. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | One of the arguments is `null`. |

## Remarks

The files are the ones [`GetFiles`](./ILayoutScriptFileProvider/GetFiles.md) returns for the current request, e.g. filtered by feature toggles and the permissions of the current user. A hash of the file list is the [`CacheSuffix`](./LayoutScriptBundleScript/CacheSuffix.md), so each distinct file set is generated and cached separately, and has its own content hash in urls. The bundle itself is public, as it only contains the files the requesting user may load. Initializes a new instance of the [`LayoutScriptBundleScript`](./LayoutScriptBundleScript.md) class.

## See Also

* class [DynamicScript](../../Serenity.Net.Services/Serenity.Web/DynamicScript.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* **Source:** *[LayoutScriptBundleScript.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/Bundling/LayoutScriptFiles/LayoutScriptBundleScript.cs)*