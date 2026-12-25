# UploadStorageExtensions class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Extension methods for [`IUploadStorage`](./IUploadStorage.md) and related classes

```csharp
public static class UploadStorageExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [CanUseTemporaryFile](UploadStorageExtensions/CanUseTemporaryFile.md)(…) | Returns false if the file is a temporary file, or a thumbnail of it, that another signed-in user uploaded. Any user can use one that is uploaded without signing in, as only the one who uploaded it knows its name. |
| static [CopyTemporaryFile](UploadStorageExtensions/CopyTemporaryFile.md)(…) | Copies a temporary file to its target location. |
| static [GetOriginalName](UploadStorageExtensions/GetOriginalName.md)(…) | Gets original name of a file. |
| static [GetPrimaryFileFromThumb](UploadStorageExtensions/GetPrimaryFileFromThumb.md)(…) | Gets the primary file path from a thumbnail path |
| static [GetThumbnailFiles](UploadStorageExtensions/GetThumbnailFiles.md)(…) | Gets thumbnail files for a source file |
| static [GetThumbnailUrl](UploadStorageExtensions/GetThumbnailUrl.md)(…) | Gets thumbnail URL for the file path. |
| static [ReadAllFileBytes](UploadStorageExtensions/ReadAllFileBytes.md)(…) | Reads all file bytes. |
| static [SetOriginalName](UploadStorageExtensions/SetOriginalName.md)(…) | Sets original name for a file. |
| static [SetTemporaryOwner](UploadStorageExtensions/SetTemporaryOwner.md)(…) | Keeps the user who uploads a temporary file, so that only this user can use it, see [`CanUseTemporaryFile`](./UploadStorageExtensions/CanUseTemporaryFile.md). There is nothing to keep for one who is not signed in. |
| static [ValidateTemporaryFile](UploadStorageExtensions/ValidateTemporaryFile.md)(…) | Throws an access denied error if [`CanUseTemporaryFile`](./UploadStorageExtensions/CanUseTemporaryFile.md) returns false. |

## See Also

* **Source:** *[UploadStorageExtensions.cs](https://github.com/serenity-is/Serenity/blob/d05eb83cd9af39c0511fdccf6f13ed4455e53cb1/src/services/Upload/UploadStorageExtensions.cs)*