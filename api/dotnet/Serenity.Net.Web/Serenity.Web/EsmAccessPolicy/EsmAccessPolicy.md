# EsmAccessPolicy constructor

Creates a new instance.

```csharp
public EsmAccessPolicy(IFileProvider fileProvider, EsmAccessControlOptions options, 
    ILayoutScriptFileProvider? layoutScripts = null, ILogger? logger = null)
```

| parameter | description |
| --- | --- |
| fileProvider | The file provider of the web root, which serves the `esm` folders |
| options | The options |
| layoutScripts | The layout script file provider, for the permissions of the layout modules |
| logger | The logger |

## See Also

* class [EsmAccessControlOptions](../EsmAccessControlOptions.md)
* interface [ILayoutScriptFileProvider](../ILayoutScriptFileProvider.md)
* class [EsmAccessPolicy](../EsmAccessPolicy.md)