# AuditLabelAttribute constructor

Names the fields that tell a record in the audit log, when its name field doesn't, or it has none, e.g. the product of a line of an order: `[AuditLabel(nameof(ProductID))]`. The values of the fields are joined in their order. A foreign key is shown with the name of the record it refers to. The fields should be table fields, which are there when a record is updated or deleted; another field is used only when the saved record has its value.

```csharp
public AuditLabelAttribute(params string[] fields)
```

| parameter | description |
| --- | --- |
| fields | The property names of the fields. |

## See Also

* class [AuditLabelAttribute](../AuditLabelAttribute.md)