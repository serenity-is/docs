# DataAuditLogAttribute constructor

Indicates whether the entity is audit logged: with no argument or true, it is, and with false, it is not, e.g. a table of a log or a queue when the audit log logs all the entities but the ones that opt out. The configuration of the audit log can still include or exclude an entity whatever its attribute says. This feature is only available in premium app.

```csharp
public DataAuditLogAttribute(bool value = true)
```

| parameter | description |
| --- | --- |
| value | Whether the entity is audit logged, true by default. |

## Remarks

Initializes a new instance of the [`DataAuditLogAttribute`](../DataAuditLogAttribute.md) class.

## See Also

* class [DataAuditLogAttribute](../DataAuditLogAttribute.md)