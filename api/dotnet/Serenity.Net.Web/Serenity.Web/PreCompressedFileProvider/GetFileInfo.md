# PreCompressedFileProvider.GetFileInfo method

Gets the file info for the given path, returning the pre-compressed (.br or .gz) variant when the client supports it and it is up to date.

```csharp
public IFileInfo GetFileInfo(string subpath)
```

| parameter | description |
| --- | --- |
| subpath | The path of the file. |

## Return Value

The file info, possibly for a pre-compressed variant.

## See Also

* class [PreCompressedFileProvider](../PreCompressedFileProvider.md)