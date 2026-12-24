# PreCompressedFileProviderOptions class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Options for the [`PreCompressedFileProvider`](./PreCompressedFileProvider.md).

```csharp
public class PreCompressedFileProviderOptions
```

## Public Members

| name | description |
| --- | --- |
| [PreCompressedFileProviderOptions](PreCompressedFileProviderOptions/PreCompressedFileProviderOptions.md)() | The default constructor. |
| [Brotli](PreCompressedFileProviderOptions/Brotli.md) { get; set; } | Gets or sets a value indicating whether Brotli compressed files should be served. Default is `true`. |
| [Extensions](PreCompressedFileProviderOptions/Extensions.md) { get; set; } | Gets or sets the file extensions that should be served pre-compressed. |
| [Gzip](PreCompressedFileProviderOptions/Gzip.md) { get; set; } | Gets or sets a value indicating whether Gzip compressed files should be served. Default is `true`. |

## See Also

* **Source:** *[PreCompressedFileProviderOptions.cs](https://github.com/serenity-is/Serenity/blob/1dcac6a61d3cbfdc540603aad856485e83013e86/src/web/Mvc/StaticAssets/PreCompressedFileProviderOptions.cs)*