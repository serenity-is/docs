# FilePageBase constructor

Base page for the uploaded files. It serves them, and takes the temporary uploads of the upload editors and of the HTML editor. The derived page gets the routes too, so don't repeat them on an action that you override.

```csharp
protected FilePageBase(IUploadStorage uploadStorage, IUploadProcessor uploadProcessor, 
    IPermissionService permissions, IOptions<UploadSettings> uploadSettings, 
    ITextLocalizer localizer)
```

| parameter | description |
| --- | --- |
| uploadStorage | Upload storage |
| uploadProcessor | Upload processor |
| permissions | Permission service |
| uploadSettings | Upload settings, with the permission for the temporary uploads |
| localizer | Text localizer |

## See Also

* interface [IUploadStorage](../../../Serenity.Net.Services/Serenity.Web/IUploadStorage.md)
* interface [IUploadProcessor](../../../Serenity.Net.Services/Serenity.Web/IUploadProcessor.md)
* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* class [UploadSettings](../../../Serenity.Net.Services/Serenity.Web/UploadSettings.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [FilePageBase](../FilePageBase.md)