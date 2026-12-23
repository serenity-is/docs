# FilePageBase class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Base page for the uploaded files. It serves them, and takes the temporary uploads of the upload editors and of the HTML editor. The derived page gets the routes too, so don't repeat them on an action that you override.

```csharp
public abstract class FilePageBase : Controller
```

| parameter | description |
| --- | --- |
| uploadStorage | Upload storage |
| uploadProcessor | Upload processor |
| permissions | Permission service |
| uploadSettings | Upload settings, with the permission for the temporary uploads |
| localizer | Text localizer |

## Public Members

| name | description |
| --- | --- |
| virtual [Read](FilePageBase/Read.md)(…) | Serves an uploaded file. |
| virtual [TemporaryUpload](FilePageBase/TemporaryUpload.md)() | Takes a temporary upload of an upload editor. |
| virtual [TemporaryUploadCK](FilePageBase/TemporaryUploadCK.md)() | Takes a temporary upload of the HTML editor, which expects a response of its own. |

## Protected Members

| name | description |
| --- | --- |
| [FilePageBase](FilePageBase/FilePageBase.md)(…) | Base page for the uploaded files. It serves them, and takes the temporary uploads of the upload editors and of the HTML editor. The derived page gets the routes too, so don't repeat them on an action that you override. |
| virtual [GetUploadOptions](FilePageBase/GetUploadOptions.md)(…) | Gets the options for a temporary upload, e.g. the size of the thumbnail. |
| virtual [HandleUploadRequest](FilePageBase/HandleUploadRequest.md)() | Checks the permission and processes the file of the request. |
| class [UploadResponse](FilePageBase.UploadResponse.md) | The response for a temporary upload. |

## See Also

* **Source:** *[FilePageBase.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Upload/FilePageBase.cs)*