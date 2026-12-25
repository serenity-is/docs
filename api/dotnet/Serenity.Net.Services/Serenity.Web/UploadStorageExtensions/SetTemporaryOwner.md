# UploadStorageExtensions.SetTemporaryOwner method

Keeps the user who uploads a temporary file, so that only this user can use it, see [`CanUseTemporaryFile`](./CanUseTemporaryFile.md). There is nothing to keep for one who is not signed in.

```csharp
public static void SetTemporaryOwner(this IUploadStorage uploadStorage, string path, 
    ClaimsPrincipal? user)
```

| parameter | description |
| --- | --- |
| uploadStorage | Upload storage |
| path | Path of the temporary file |
| user | The user |

## See Also

* interface [IUploadStorage](../IUploadStorage.md)
* class [UploadStorageExtensions](../UploadStorageExtensions.md)