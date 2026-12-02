# AuditedAttribute class
**namespace:** *[Serenity.Data.Mapping](../README.md#serenity.data.mapping-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Indicates if the field is audited. For DataAuditLog, all fields are audited by default, but if the field has [Audited(false)] it will not be logged. With `[Audited(KeepValues = false)]`, a change of the field is logged, but not its values, e.g. for a field whose values are private, like the ones named like a password or a secret, which are treated so anyway.

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class AuditedAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [AuditedAttribute](AuditedAttribute/AuditedAttribute.md)(…) | Indicates if the field is audited. For DataAuditLog, all fields are audited by default, but if the field has [Audited(false)] it will not be logged. With `[Audited(KeepValues = false)]`, a change of the field is logged, but not its values, e.g. for a field whose values are private, like the ones named like a password or a secret, which are treated so anyway. |
| [KeepValues](AuditedAttribute/KeepValues.md) { get; set; } | Gets or sets whether the old and the new values of a change of the field are kept, true by default. When false, only that the field changed is logged. |
| [Value](AuditedAttribute/Value.md) { get; } | Gets the value of the attribute. |

## Remarks

Initializes a new instance of the attribute.

## See Also

* **Source:** *[AuditedAttribute.cs](https://github.com/serenity-is/Serenity/blob/2f3f3b44da07b46883e5eebd37533bb48449280e/src/services/Data/Mapping/AuditedAttribute.cs)*