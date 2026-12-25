# ITemporaryUploadLimiter interface
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Limits the temporary uploads that are kept for each user, see [`MaxTemporaryFilesPerUser`](./UploadSettings/MaxTemporaryFilesPerUser.md) and [`MaxTemporaryMegabytesPerUser`](./UploadSettings/MaxTemporaryMegabytesPerUser.md). The upload processor counts the files that it takes. Code that writes a temporary file for a user in another way counts it with this.

```csharp
public interface ITemporaryUploadLimiter
```

## Members

| name | description |
| --- | --- |
| [Add](ITemporaryUploadLimiter/Add.md)(…) | Counts a new temporary file of a user, and deletes the oldest ones of the same user when there are too many of them. A file of a user who is not signed in is not counted. |

## See Also

* **Source:** *[ITemporaryUploadLimiter.cs](https://github.com/serenity-is/Serenity/blob/d60f0f08addb4bd7854c0058677cacc25089a560/src/services/Upload/ITemporaryUploadLimiter.cs)*