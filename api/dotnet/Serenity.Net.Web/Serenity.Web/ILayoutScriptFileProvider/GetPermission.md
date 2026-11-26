# ILayoutScriptFileProvider.GetPermission method

Gets the permission required to include the file, see [`Permission`](../LayoutScriptFileAttribute/Permission.md), or "*" (public) for a provider that does not support permissions.

```csharp
public string? GetPermission(string path)
```

| parameter | description |
| --- | --- |
| path | The app relative file url. |

## See Also

* interface [ILayoutScriptFileProvider](../ILayoutScriptFileProvider.md)