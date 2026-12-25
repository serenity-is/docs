# UploadStorageExtensions.CanUseTemporaryFile method

Returns false if the file is a temporary file, or a thumbnail of it, that another signed-in user uploaded. Any user can use one that is uploaded without signing in, as only the one who uploaded it knows its name.

```csharp
public static bool CanUseTemporaryFile(this IUploadStorage uploadStorage, string path, 
    ClaimsPrincipal? user)
```

| parameter | description |
| --- | --- |
| uploadStorage | Upload storage |
| path | Path of the file |
| user | The user, or null if there is none, e.g. in a background job, which can use all of them |

## See Also

* interface [IUploadStorage](../IUploadStorage.md)
* class [UploadStorageExtensions](../UploadStorageExtensions.md)