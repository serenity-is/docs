# DataAuditLogAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Indicates whether the entity is audit logged: with no argument or true, it is, and with false, it is not, e.g. a table of a log or a queue when the audit log logs all the entities but the ones that opt out. The configuration of the audit log can still include or exclude an entity whatever its attribute says. This feature is only available in premium app.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class DataAuditLogAttribute : Attribute
```

| parameter | description |
| --- | --- |
| value | Whether the entity is audit logged, true by default. |

## Public Members

| name | description |
| --- | --- |
| [DataAuditLogAttribute](DataAuditLogAttribute/DataAuditLogAttribute.md)(…) | Indicates whether the entity is audit logged: with no argument or true, it is, and with false, it is not, e.g. a table of a log or a queue when the audit log logs all the entities but the ones that opt out. The configuration of the audit log can still include or exclude an entity whatever its attribute says. This feature is only available in premium app. |
| [Value](DataAuditLogAttribute/Value.md) { get; } | Gets whether the entity is audit logged. |

## Remarks

Initializes a new instance of the [`DataAuditLogAttribute`](./DataAuditLogAttribute.md) class.

## See Also

* **Source:** *[DataAuditLogAttribute.cs](https://github.com/serenity-is/Serenity/blob/2f3f3b44da07b46883e5eebd37533bb48449280e/src/services/Data/Mapping/DataAuditLogAttribute.cs)*