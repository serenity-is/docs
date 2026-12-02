# AuditChange class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A change of a field in an [`AuditEvent`](./AuditEvent.md), of the record of the event, or of a detail record that was saved with it, e.g. a line of an order.

```csharp
public class AuditChange
```

## Public Members

| name | description |
| --- | --- |
| [AuditChange](AuditChange/AuditChange.md)() | The default constructor. |
| [EntityId](AuditChange/EntityId.md) { get; set; } | Gets or sets the ID of the detail record that changed, or null for the record of the event. |
| [EntityLabel](AuditChange/EntityLabel.md) { get; set; } | Gets or sets a label of the detail record as it was then, e.g. the product of an order line. |
| [EntityType](AuditChange/EntityType.md) { get; set; } | Gets or sets the type of the detail record that changed, the row identifier of its row, or null for the record of the event. |
| [FieldName](AuditChange/FieldName.md) { get; set; } | Gets or sets the name of the field, the property name of its row field, or null for a detail record that was deleted without its fields. |
| [NewText](AuditChange/NewText.md) { get; set; } | Gets or sets the text of the value after the change, as it was then. |
| [NewValue](AuditChange/NewValue.md) { get; set; } | Gets or sets the value after the change in its invariant text, null when it is empty or is not kept. |
| [OldText](AuditChange/OldText.md) { get; set; } | Gets or sets the text of the value before the change, as it was then, e.g. the name of the record that an ID of a foreign key refers to, so that it reads well after that record is renamed or deleted. |
| [OldValue](AuditChange/OldValue.md) { get; set; } | Gets or sets the value before the change in its invariant text, null when it was empty or is not kept, e.g. of a password. |
| [Operation](AuditChange/Operation.md) { get; set; } | Gets or sets what was done to the detail record, [`Insert`](./AuditActions/Insert.md), [`Update`](./AuditActions/Update.md) or [`Delete`](./AuditActions/Delete.md), or null for the record of the event. |

## See Also

* **Source:** *[AuditChange.cs](https://github.com/serenity-is/Serenity/blob/668158679c2aac759f28f92e8f8ec849de3706d0/common-features/src/extensions/Modules/AuditLog/AuditChange.cs)*