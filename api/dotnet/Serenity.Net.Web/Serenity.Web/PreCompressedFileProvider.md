# PreCompressedFileProvider class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

A file provider that serves the pre-compressed (.br or .gz) variant of a file, which a publish creates, to the browsers that accept it

```csharp
public class PreCompressedFileProvider : IFileProvider
```

| parameter | description |
| --- | --- |
| provider | The provider of the files, e.g. IWebHostEnvironment.WebRootFileProvider |
| httpContextAccessor | HTTP context accessor |
| opt | Options |

## Public Members

| name | description |
| --- | --- |
| [PreCompressedFileProvider](PreCompressedFileProvider/PreCompressedFileProvider.md)(…) | A file provider that serves the pre-compressed (.br or .gz) variant of a file, which a publish creates, to the browsers that accept it |
| [GetDirectoryContents](PreCompressedFileProvider/GetDirectoryContents.md)(…) | Gets the directory contents from the underlying provider. |
| [GetFileInfo](PreCompressedFileProvider/GetFileInfo.md)(…) | Gets the file info for the given path, returning the pre-compressed (.br or .gz) variant when the client supports it and it is up to date. |
| [Watch](PreCompressedFileProvider/Watch.md)(…) | Watches for changes to the given filter using the underlying provider. |

## See Also

* **Source:** *[PreCompressedFileProvider.cs](https://github.com/serenity-is/Serenity/blob/1dcac6a61d3cbfdc540603aad856485e83013e86/src/web/Mvc/StaticAssets/PreCompressedFileProvider.cs)*