# DeleteRequest class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Service object for delete requests

```csharp
public class DeleteRequest : ServiceRequest
```

## Public Members

| name | description |
| --- | --- |
| [DeleteRequest](DeleteRequest/DeleteRequest.md)() | The default constructor. |
| [EntityId](DeleteRequest/EntityId.md) { get; set; } | The ID of the entity to delete. |
| [IgnoreDisplayOrder](DeleteRequest/IgnoreDisplayOrder.md) { get; set; } | Gets or sets a value indicating whether the display orders of the remaining records in the group should be left as they are. This is a server side only option and is ignored in client JSON, intended for services that delete all records of the group. |

## See Also

* class [ServiceRequest](./ServiceRequest.md)
* **Source:** *[DeleteRequest.cs](https://github.com/serenity-is/Serenity/blob/f70b4fb2e851606d7aa0b48022f2ffc6edb92d90/src/services/Models/DeleteRequest.cs)*