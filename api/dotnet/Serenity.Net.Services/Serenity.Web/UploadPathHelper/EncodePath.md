# UploadPathHelper.EncodePath method

Encodes the parts of a path so that it can be used in a URL, as a file name can have characters like # or %.

```csharp
public static string? EncodePath(string? path)
```

| parameter | description |
| --- | --- |
| path | File path, which is not encoded |

## Return Value

The encoded path with forward slashes.

## See Also

* class [UploadPathHelper](../UploadPathHelper.md)