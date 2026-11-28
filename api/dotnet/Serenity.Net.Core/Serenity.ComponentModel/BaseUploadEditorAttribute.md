# BaseUploadEditorAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets editor type as "ImageUpload", which only allows image files. Make sure you use this attribute in Row.cs, not Form.cs as the image upload behavior only works if it is in the row, otherwise your files will stay in the temporary directory.

```csharp
[AttributeUsage(AttributeTargets.All)]
public abstract class BaseUploadEditorAttribute : CustomEditorAttribute, IUploadEditor, 
    IUploadFileConstraints, IUploadFileOptions, IUploadImageConstraints, IUploadImageOptions
```

| parameter | description |
| --- | --- |
| editorType | Type of the editor. |

## Public Members

| name | description |
| --- | --- |
| [AllowedExtensions](BaseUploadEditorAttribute/AllowedExtensions.md) { get; set; } |  |
| [AllowNonImage](BaseUploadEditorAttribute/AllowNonImage.md) { get; set; } |  |
| [CopyToHistory](BaseUploadEditorAttribute/CopyToHistory.md) { get; set; } |  |
| [DisableDefaultBehavior](BaseUploadEditorAttribute/DisableDefaultBehavior.md) { get; set; } |  |
| [DisplayFileName](BaseUploadEditorAttribute/DisplayFileName.md) { get; set; } |  |
| [DropHint](BaseUploadEditorAttribute/DropHint.md) { get; set; } | The text of the drop box of the editor while it has no file, in place of "Drop a file here or click to choose", as a text or a local text key. |
| [DropHintDetail](BaseUploadEditorAttribute/DropHintDetail.md) { get; set; } | A line under the text of the drop box, e.g. the kind or the size of the files, as a text or a local text key. |
| [FilenameFormat](BaseUploadEditorAttribute/FilenameFormat.md) { get; set; } |  |
| [IgnoreEmptyImage](BaseUploadEditorAttribute/IgnoreEmptyImage.md) { get; set; } |  |
| [IgnoreExtensionMismatch](BaseUploadEditorAttribute/IgnoreExtensionMismatch.md) { get; set; } |  |
| [IgnoreInvalidImage](BaseUploadEditorAttribute/IgnoreInvalidImage.md) { get; set; } |  |
| [ImageExtensions](BaseUploadEditorAttribute/ImageExtensions.md) { get; set; } |  |
| abstract [IsMultiple](BaseUploadEditorAttribute/IsMultiple.md) { get; } |  |
| [JsonEncodeValue](BaseUploadEditorAttribute/JsonEncodeValue.md) { get; set; } |  |
| [MaxHeight](BaseUploadEditorAttribute/MaxHeight.md) { get; set; } |  |
| [MaxSize](BaseUploadEditorAttribute/MaxSize.md) { get; set; } |  |
| [MaxWidth](BaseUploadEditorAttribute/MaxWidth.md) { get; set; } |  |
| [MinHeight](BaseUploadEditorAttribute/MinHeight.md) { get; set; } |  |
| [MinSize](BaseUploadEditorAttribute/MinSize.md) { get; set; } |  |
| [MinWidth](BaseUploadEditorAttribute/MinWidth.md) { get; set; } |  |
| [OriginalNameProperty](BaseUploadEditorAttribute/OriginalNameProperty.md) { get; set; } |  |
| [ScaleBackColor](BaseUploadEditorAttribute/ScaleBackColor.md) { get; set; } |  |
| [ScaleHeight](BaseUploadEditorAttribute/ScaleHeight.md) { get; set; } |  |
| [ScaleMode](BaseUploadEditorAttribute/ScaleMode.md) { get; set; } |  |
| [ScaleQuality](BaseUploadEditorAttribute/ScaleQuality.md) { get; set; } |  |
| [ScaleSmaller](BaseUploadEditorAttribute/ScaleSmaller.md) { get; set; } |  |
| [ScaleWidth](BaseUploadEditorAttribute/ScaleWidth.md) { get; set; } |  |
| [ThumbBackColor](BaseUploadEditorAttribute/ThumbBackColor.md) { get; set; } |  |
| [ThumbHeight](BaseUploadEditorAttribute/ThumbHeight.md) { get; set; } |  |
| [ThumbMode](BaseUploadEditorAttribute/ThumbMode.md) { get; set; } |  |
| [ThumbQuality](BaseUploadEditorAttribute/ThumbQuality.md) { get; set; } |  |
| [ThumbSizes](BaseUploadEditorAttribute/ThumbSizes.md) { get; set; } |  |
| [ThumbWidth](BaseUploadEditorAttribute/ThumbWidth.md) { get; set; } |  |
| [Toolbar](BaseUploadEditorAttribute/Toolbar.md) { get; set; } | Whether the editor shows its toolbar with the select file button, as it did before, instead of a drop box while it has no file and buttons by its files. When not set, the editor shows it only when its toolbar has buttons of its own, see FileUploadEditor.defaults and MultipleFileUploadEditor.defaults on the client. |
| [UploadIntent](BaseUploadEditorAttribute/UploadIntent.md) { get; set; } |  |

## Protected Members

| name | description |
| --- | --- |
| [BaseUploadEditorAttribute](BaseUploadEditorAttribute/BaseUploadEditorAttribute.md)(…) | Sets editor type as "ImageUpload", which only allows image files. Make sure you use this attribute in Row.cs, not Form.cs as the image upload behavior only works if it is in the row, otherwise your files will stay in the temporary directory. |

## Remarks

Initializes a new instance of the [`BaseUploadEditorAttribute`](./BaseUploadEditorAttribute.md) class.

## See Also

* class [CustomEditorAttribute](./CustomEditorAttribute.md)
* interface [IUploadEditor](./IUploadEditor.md)
* interface [IUploadFileConstraints](./IUploadFileConstraints.md)
* interface [IUploadFileOptions](./IUploadFileOptions.md)
* interface [IUploadImageConstraints](./IUploadImageConstraints.md)
* interface [IUploadImageOptions](./IUploadImageOptions.md)
* **Source:** *[BaseUploadEditorAttribute.cs](https://github.com/serenity-is/Serenity/blob/244265eb1bcb5ff3eb6cdf3fba1eb84bff50c9b1/src/core/ComponentModel/Upload/BaseUploadEditorAttribute.cs)*