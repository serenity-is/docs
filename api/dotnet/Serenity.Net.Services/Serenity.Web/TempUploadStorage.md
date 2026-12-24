# TempUploadStorage class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A subclass of [`DiskUploadStorage`](./DiskUploadStorage.md) specialized for the temporary upload folder, allowing to purge temporary files

```csharp
public class TempUploadStorage : DiskUploadStorage
```

## Public Members

| name | description |
| --- | --- |
| [TempUploadStorage](TempUploadStorage/TempUploadStorage.md)(…) | Initializes a new instance of the class. |
| override [PurgeTemporaryFiles](TempUploadStorage/PurgeTemporaryFiles.md)() | Purges the temporary files. Each new upload calls this, and the whole folder is listed for it, so it does nothing while another purge of this storage is running, and in the minute after that. |

## See Also

* class [DiskUploadStorage](./DiskUploadStorage.md)
* **Source:** *[TempUploadStorage.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/src/services/Upload/TempUploadStorage.cs)*