# ILayoutCssFileProvider.GetPermission method

Gets the permission required to include the file, see [`Permission`](../LayoutCssFileAttribute/Permission.md), or "*" (public) for a provider that does not support permissions.

```csharp
public string? GetPermission(string path)
```

| parameter | description |
| --- | --- |
| path | The app relative file url. |

## See Also

* interface [ILayoutCssFileProvider](../ILayoutCssFileProvider.md)