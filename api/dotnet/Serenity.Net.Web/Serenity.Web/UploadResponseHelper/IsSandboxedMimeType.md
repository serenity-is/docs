# UploadResponseHelper.IsSandboxedMimeType method

Returns true if the [`SandboxContentSecurityPolicy`](./SandboxContentSecurityPolicy.md) header should be sent with an inline file of the mime type. That is all inline types except PDF, as the built-in PDF viewers of some browsers do not work in a sandboxed document.

```csharp
public static bool IsSandboxedMimeType(string? mimeType)
```

| parameter | description |
| --- | --- |
| mimeType | The mime type. |

## See Also

* class [UploadResponseHelper](../UploadResponseHelper.md)