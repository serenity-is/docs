# AuditLabelAttribute class
**namespace:** *[Serenity.Data.Mapping](../README.md#serenity.data.mapping-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Names the fields that tell a record in the audit log, when its name field doesn't, or it has none, e.g. the product of a line of an order: `[AuditLabel(nameof(ProductID))]`. The values of the fields are joined in their order. A foreign key is shown with the name of the record it refers to. The fields should be table fields, which are there when a record is updated or deleted; another field is used only when the saved record has its value.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class AuditLabelAttribute : Attribute
```

| parameter | description |
| --- | --- |
| fields | The property names of the fields. |

## Public Members

| name | description |
| --- | --- |
| [AuditLabelAttribute](AuditLabelAttribute/AuditLabelAttribute.md)(…) | Names the fields that tell a record in the audit log, when its name field doesn't, or it has none, e.g. the product of a line of an order: `[AuditLabel(nameof(ProductID))]`. The values of the fields are joined in their order. A foreign key is shown with the name of the record it refers to. The fields should be table fields, which are there when a record is updated or deleted; another field is used only when the saved record has its value. |
| [Fields](AuditLabelAttribute/Fields.md) { get; } | Gets the property names of the fields. |

## See Also

* **Source:** *[AuditLabelAttribute.cs](https://github.com/serenity-is/Serenity/blob/3ca9fd62e0726b8e983f91e409b878dff6abcaa2/src/services/Data/Mapping/AuditLabelAttribute.cs)*