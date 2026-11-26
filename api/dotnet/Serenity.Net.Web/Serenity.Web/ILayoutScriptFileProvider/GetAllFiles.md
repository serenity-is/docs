# ILayoutScriptFileProvider.GetAllFiles method

Gets the list of files like [`GetFiles`](./GetFiles.md) or [`GetModuleFiles`](./GetModuleFiles.md), but regardless of the permissions of the current user, e.g. for file watchers.

```csharp
public IReadOnlyList<string> GetAllFiles(bool module)
```

| parameter | description |
| --- | --- |
| module | True to get the ES modules, false for the other files. |

## See Also

* interface [ILayoutScriptFileProvider](../ILayoutScriptFileProvider.md)