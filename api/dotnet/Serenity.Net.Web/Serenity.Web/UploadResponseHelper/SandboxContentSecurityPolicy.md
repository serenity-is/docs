# UploadResponseHelper.SandboxContentSecurityPolicy field

The `Content-Security-Policy` header value sent with files that are served inline with a content type that may contain active content, like SVG images. The `sandbox` directive disables scripts and gives the document an opaque origin when the file is opened directly in the browser, so a script in an uploaded file can't run in the application's origin. Displaying such a file in an `img` element is not affected.

```csharp
public const string SandboxContentSecurityPolicy;
```

## See Also

* class [UploadResponseHelper](../UploadResponseHelper.md)