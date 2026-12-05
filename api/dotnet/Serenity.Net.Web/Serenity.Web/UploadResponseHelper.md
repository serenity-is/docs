# UploadResponseHelper class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Creates the response for a file read via `/upload/path`. It is shared by [`IUploadFileResponder`](./IUploadFileResponder.md) implementations so that all of them serve uploaded files with the same content type and security headers.

```csharp
public static class UploadResponseHelper
```

## Public Members

| name | description |
| --- | --- |
| const [SandboxContentSecurityPolicy](UploadResponseHelper/SandboxContentSecurityPolicy.md) | The `Content-Security-Policy` header value sent with files that are served inline with a content type that may contain active content, like SVG images. The `sandbox` directive disables scripts and gives the document an opaque origin when the file is opened directly in the browser, so a script in an uploaded file can't run in the application's origin. Displaying such a file in an `img` element is not affected. |
| static [CreateResult](UploadResponseHelper/CreateResult.md)(…) | Creates the action result for an existing upload file and appends related response headers. PDF, plain text and image files are served inline with their own content type, others are served as an attachment with the `application/octet-stream` content type. The caller is responsible for validating the path, checking that the file exists, and checking the read access. |
| static [IsInlineMimeType](UploadResponseHelper/IsInlineMimeType.md)(…) | Returns true if files with the mime type are served inline, e.g. displayed by the browser instead of being downloaded as an attachment. |
| static [IsSandboxedMimeType](UploadResponseHelper/IsSandboxedMimeType.md)(…) | Returns true if the [`SandboxContentSecurityPolicy`](./UploadResponseHelper/SandboxContentSecurityPolicy.md) header should be sent with an inline file of the mime type. That is all inline types except PDF, as the built-in PDF viewers of some browsers do not work in a sandboxed document. |

## See Also

* **Source:** *[UploadResponseHelper.cs](https://github.com/serenity-is/Serenity/blob/1de08b61ee0d23da60ecab24284e168754583b61/src/web/Upload/UploadResponseHelper.cs)*