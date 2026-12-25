# UploadPathHelper.IsSecureFileName method

Returns true if the path passes [`CheckFileNameSecurity`](./CheckFileNameSecurity.md). Use it for an address that anyone can type, to answer that there is no such file, instead of with an error.

```csharp
public static bool IsSecureFileName(string? path)
```

| parameter | description |
| --- | --- |
| path | The file path to check. |

## See Also

* class [UploadPathHelper](../UploadPathHelper.md)