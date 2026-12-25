# UploadStorageExtensions.ValidateTemporaryFile method

Throws an access denied error if [`CanUseTemporaryFile`](./CanUseTemporaryFile.md) returns false.

```csharp
public static void ValidateTemporaryFile(this IUploadStorage uploadStorage, string path, 
    ClaimsPrincipal? user, ITextLocalizer? localizer)
```

| parameter | description |
| --- | --- |
| uploadStorage | Upload storage |
| path | Path of the file |
| user | The user |
| localizer | Text localizer |

## See Also

* interface [IUploadStorage](../IUploadStorage.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [UploadStorageExtensions](../UploadStorageExtensions.md)