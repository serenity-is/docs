# UploadOptions class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Set of default upload options.

```csharp
public class UploadOptions : IUploadFileConstraints, IUploadFileOptions, IUploadImageConstraints, 
    IUploadImageOptions
```

## Public Members

| name | description |
| --- | --- |
| [UploadOptions](UploadOptions/UploadOptions.md)() | The default constructor. |
| [AllowedExtensions](UploadOptions/AllowedExtensions.md) { get; set; } |  |
| [AllowNonImage](UploadOptions/AllowNonImage.md) { get; set; } |  |
| [CopyToHistory](UploadOptions/CopyToHistory.md) { get; set; } |  |
| [DisplayFileName](UploadOptions/DisplayFileName.md) { get; set; } |  |
| [FilenameFormat](UploadOptions/FilenameFormat.md) { get; set; } |  |
| [IgnoreEmptyImage](UploadOptions/IgnoreEmptyImage.md) { get; set; } |  |
| [IgnoreExtensionMismatch](UploadOptions/IgnoreExtensionMismatch.md) { get; set; } |  |
| [IgnoreInvalidImage](UploadOptions/IgnoreInvalidImage.md) { get; set; } |  |
| [ImageExtensions](UploadOptions/ImageExtensions.md) { get; set; } |  |
| [JsonEncodeValue](UploadOptions/JsonEncodeValue.md) { get; set; } |  |
| [MaxHeight](UploadOptions/MaxHeight.md) { get; set; } |  |
| [MaxSize](UploadOptions/MaxSize.md) { get; set; } |  |
| [MaxWidth](UploadOptions/MaxWidth.md) { get; set; } |  |
| [MinHeight](UploadOptions/MinHeight.md) { get; set; } |  |
| [MinSize](UploadOptions/MinSize.md) { get; set; } |  |
| [MinWidth](UploadOptions/MinWidth.md) { get; set; } |  |
| [OriginalNameProperty](UploadOptions/OriginalNameProperty.md) { get; set; } |  |
| [ScaleBackColor](UploadOptions/ScaleBackColor.md) { get; set; } |  |
| [ScaleHeight](UploadOptions/ScaleHeight.md) { get; set; } |  |
| [ScaleMode](UploadOptions/ScaleMode.md) { get; set; } |  |
| [ScaleQuality](UploadOptions/ScaleQuality.md) { get; set; } |  |
| [ScaleSmaller](UploadOptions/ScaleSmaller.md) { get; set; } |  |
| [ScaleWidth](UploadOptions/ScaleWidth.md) { get; set; } |  |
| [ThumbBackColor](UploadOptions/ThumbBackColor.md) { get; set; } |  |
| [ThumbHeight](UploadOptions/ThumbHeight.md) { get; set; } |  |
| [ThumbMode](UploadOptions/ThumbMode.md) { get; set; } |  |
| [ThumbQuality](UploadOptions/ThumbQuality.md) { get; set; } |  |
| [ThumbSizes](UploadOptions/ThumbSizes.md) { get; set; } |  |
| [ThumbWidth](UploadOptions/ThumbWidth.md) { get; set; } |  |
| static [DefaultImageExtensions](UploadOptions/DefaultImageExtensions.md) | Default list of image extensions: ".gif;.jpg;.jpeg;.png;.webp;" |
| const [DefaultScaleMode](UploadOptions/DefaultScaleMode.md) | Default scale mode. |
| const [DefaultThumbMode](UploadOptions/DefaultThumbMode.md) | Default thumb mode. |
| const [DefaultThumbQuality](UploadOptions/DefaultThumbQuality.md) | Default thumb quality. |

## See Also

* interface [IUploadFileConstraints](./IUploadFileConstraints.md)
* interface [IUploadFileOptions](./IUploadFileOptions.md)
* interface [IUploadImageConstraints](./IUploadImageConstraints.md)
* interface [IUploadImageOptions](./IUploadImageOptions.md)
* **Source:** *[UploadOptions.cs](https://github.com/serenity-is/Serenity/blob/1dcac6a61d3cbfdc540603aad856485e83013e86/src/core/ComponentModel/Upload/UploadOptions.cs)*