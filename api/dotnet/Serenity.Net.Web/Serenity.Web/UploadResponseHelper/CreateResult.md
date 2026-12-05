# UploadResponseHelper.CreateResult method

Creates the action result for an existing upload file and appends related response headers. PDF, plain text and image files are served inline with their own content type, others are served as an attachment with the `application/octet-stream` content type. The caller is responsible for validating the path, checking that the file exists, and checking the read access.

```csharp
public static IActionResult CreateResult(IUploadStorage uploadStorage, string pathInfo, 
    IHeaderDictionary responseHeaders)
```

| parameter | description |
| --- | --- |
| uploadStorage | The upload storage. |
| pathInfo | The path of the file in the upload storage. |
| responseHeaders | The response headers. |

## Return Value

An action result based on the file mime type.

## See Also

* interface [IUploadStorage](../../../Serenity.Net.Services/Serenity.Web/IUploadStorage.md)
* class [UploadResponseHelper](../UploadResponseHelper.md)