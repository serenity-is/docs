# TemporaryUploadLimiter class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Limits the temporary uploads that are kept for each user, see [`MaxTemporaryFilesPerUser`](./UploadSettings/MaxTemporaryFilesPerUser.md).

```csharp
public class TemporaryUploadLimiter : ITemporaryUploadLimiter
```

| parameter | description |
| --- | --- |
| uploadStorage | The upload storage. |
| maxFiles | The most files of a user, or zero for any number. |
| maxSize | The most bytes of a user, or zero for any size. |

## Public Members

| name | description |
| --- | --- |
| [TemporaryUploadLimiter](TemporaryUploadLimiter/TemporaryUploadLimiter.md)(…) | Limits the temporary uploads that are kept for each user, see [`MaxTemporaryFilesPerUser`](./UploadSettings/MaxTemporaryFilesPerUser.md). (2 constructors) |
| [Add](TemporaryUploadLimiter/Add.md)(…) |  (2 methods) |

## See Also

* interface [ITemporaryUploadLimiter](./ITemporaryUploadLimiter.md)
* **Source:** *[TemporaryUploadLimiter.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/Upload/TemporaryUploadLimiter.cs)*