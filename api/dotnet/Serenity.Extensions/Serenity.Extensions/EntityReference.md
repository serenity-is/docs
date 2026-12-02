# EntityReference record
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A reference to a record by its type and ID, e.g. the record of an entry of the audit log, which [`IEntityLinkResolver`](./IEntityLinkResolver.md) turns into a link that opens it.

```csharp
public record EntityReference
```

## Public Members

| name | description |
| --- | --- |
| [EntityReference](EntityReference/EntityReference.md)(…) | A reference to a record by its type and ID, e.g. the record of an entry of the audit log, which [`IEntityLinkResolver`](./IEntityLinkResolver.md) turns into a link that opens it. |
| [EntityId](EntityReference/EntityId.md) { get; set; } | The ID of the record, in its invariant text. |
| [EntityType](EntityReference/EntityType.md) { get; set; } | The type of the record, the row identifier of its row, e.g. "Northwind.Order". |
| [Label](EntityReference/Label.md) { get; set; } | A label of the record, if known, e.g. its name. |

## See Also

* **Source:** *[EntityReference.cs](https://github.com/serenity-is/Serenity/blob/67bda642101da950a2d4609cb3829d8846ca7625/common-features/src/extensions/Modules/EntityLinks/EntityReference.cs)*