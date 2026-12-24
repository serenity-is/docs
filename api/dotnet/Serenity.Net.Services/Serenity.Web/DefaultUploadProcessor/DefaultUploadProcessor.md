# DefaultUploadProcessor constructor

Default implementation for [`IUploadProcessor`](../IUploadProcessor.md).

```csharp
public DefaultUploadProcessor(IImageProcessor imageProcessor, IUploadStorage uploadStorage, 
    IUploadValidator uploadValidator, ILogger<DefaultUploadProcessor>? logger = null, 
    IUploadAVScanner? avScanner = null, IOptions<UploadSettings>? uploadSettings = null, 
    ITextLocalizer? localizer = null)
```

| parameter | description |
| --- | --- |
| imageProcessor | Image processor |
| uploadStorage | Upload storage |
| uploadValidator | Upload validator |
| logger | Logger |
| avScanner | Optional antivirus scanner |
| uploadSettings | Upload settings, with the number of images that are processed at the same time |
| localizer | Text localizer |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | *imageProcessor*, *uploadStorage* or *uploadValidator* is `null`. |

## Remarks

Initializes a new instance of the class.

## See Also

* interface [IImageProcessor](../IImageProcessor.md)
* interface [IUploadStorage](../IUploadStorage.md)
* interface [IUploadValidator](../IUploadValidator.md)
* interface [IUploadAVScanner](../IUploadAVScanner.md)
* class [UploadSettings](../UploadSettings.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [DefaultUploadProcessor](../DefaultUploadProcessor.md)