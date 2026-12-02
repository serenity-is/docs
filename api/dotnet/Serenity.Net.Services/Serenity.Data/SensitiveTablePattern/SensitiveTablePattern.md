# SensitiveTablePattern constructor

A name or a pattern of sensitive tables, see [`ISensitiveTableRegistry`](../ISensitiveTableRegistry.md).

```csharp
public SensitiveTablePattern(string? Schema, string Name)
```

| parameter | description |
| --- | --- |
| Schema | The schema, or null for the default schema (dbo, public) or a database without schemas. |
| Name | The table name, which may have the wildcards * and ?. |

## See Also

* record [SensitiveTablePattern](../SensitiveTablePattern.md)