# UploadSettings.TemporaryUploadPermission property

Permission (or permission expression) required to upload temporary files, e.g. via the "~/File/TemporaryUpload" route in the application templates. Default is "?", e.g. logged-in users. Set to "*" if anonymous users must be able to upload files, for example on a public sign-up form with a file editor.

```csharp
public string? TemporaryUploadPermission { get; set; }
```

## See Also

* class [UploadSettings](../UploadSettings.md)