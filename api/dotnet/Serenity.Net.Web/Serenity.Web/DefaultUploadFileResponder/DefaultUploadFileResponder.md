# DefaultUploadFileResponder constructor

Default implementation of the upload file responder.

```csharp
public DefaultUploadFileResponder(IUploadStorage uploadStorage, IUserAccessor? userAccessor = null)
```

| parameter | description |
| --- | --- |
| uploadStorage | The upload storage. |
| userAccessor | Gives the user, as a temporary file is only for the user who uploaded it |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | *uploadStorage* is `null`. |

## Remarks

Initializes a new instance of the [`DefaultUploadFileResponder`](../DefaultUploadFileResponder.md) class.

## See Also

* interface [IUploadStorage](../../../Serenity.Net.Services/Serenity.Web/IUploadStorage.md)
* interface [IUserAccessor](../../../Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md)
* class [DefaultUploadFileResponder](../DefaultUploadFileResponder.md)