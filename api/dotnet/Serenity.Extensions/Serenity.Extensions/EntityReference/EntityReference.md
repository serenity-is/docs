# EntityReference constructor

A reference to a record by its type and ID, e.g. the record of an entry of the audit log, which [`IEntityLinkResolver`](../IEntityLinkResolver.md) turns into a link that opens it.

```csharp
public EntityReference(string EntityType, string? EntityId, string? Label = null)
```

| parameter | description |
| --- | --- |
| EntityType | The type of the record, the row identifier of its row, e.g. "Northwind.Order". |
| EntityId | The ID of the record, in its invariant text. |
| Label | A label of the record, if known, e.g. its name. |

## See Also

* record [EntityReference](../EntityReference.md)