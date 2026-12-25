# DefaultUploadFileResponder class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Default implementation of the upload file responder.

```csharp
public class DefaultUploadFileResponder : IUploadFileResponder
```

| parameter | description |
| --- | --- |
| uploadStorage | The upload storage. |
| userAccessor | Gives the user, as a temporary file is only for the user who uploaded it |

## Public Members

| name | description |
| --- | --- |
| [DefaultUploadFileResponder](DefaultUploadFileResponder/DefaultUploadFileResponder.md)(…) | Default implementation of the upload file responder. |
| [Read](DefaultUploadFileResponder/Read.md)(…) |  |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | *uploadStorage* is `null`. |

## Remarks

Initializes a new instance of the [`DefaultUploadFileResponder`](./DefaultUploadFileResponder.md) class.

## See Also

* interface [IUploadFileResponder](./IUploadFileResponder.md)
* **Source:** *[DefaultUploadFileResponder.cs](https://github.com/serenity-is/Serenity/blob/d05eb83cd9af39c0511fdccf6f13ed4455e53cb1/src/web/Upload/DefaultUploadFileResponder.cs)*