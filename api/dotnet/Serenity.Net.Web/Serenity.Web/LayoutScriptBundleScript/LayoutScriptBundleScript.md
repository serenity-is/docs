# LayoutScriptBundleScript constructor

A predefined dynamic script bundle that concatenates the layout JS files declared with [`LayoutScriptFileAttribute`](../LayoutScriptFileAttribute.md). It is registered under [`ScriptName`](./ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://Bundle.LayoutScriptFiles`) or rendered with `@Html.Script("dynamic://Bundle.LayoutScriptFiles")`.

```csharp
public LayoutScriptBundleScript(ILayoutScriptFileProvider fileProvider, 
    IScriptBundleBuilder bundleBuilder, Func<string, bool>? filter = null)
```

| parameter | description |
| --- | --- |
| fileProvider | The layout script file provider. |
| bundleBuilder | The script bundle builder. |
| filter | An optional filter applied to the file urls, e.g. to exclude the files of an assembly. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | One of the arguments is `null`. |

## Remarks

The files are the ones [`GetFiles`](../ILayoutScriptFileProvider/GetFiles.md) returns for the current request, e.g. filtered by feature toggles and the permissions of the current user. A hash of the file list is the [`CacheSuffix`](./CacheSuffix.md), so each distinct file set is generated and cached separately, and has its own content hash in urls. The bundle itself is public, as it only contains the files the requesting user may load. Initializes a new instance of the [`LayoutScriptBundleScript`](../LayoutScriptBundleScript.md) class.

## See Also

* interface [ILayoutScriptFileProvider](../ILayoutScriptFileProvider.md)
* interface [IScriptBundleBuilder](../IScriptBundleBuilder.md)
* class [LayoutScriptBundleScript](../LayoutScriptBundleScript.md)