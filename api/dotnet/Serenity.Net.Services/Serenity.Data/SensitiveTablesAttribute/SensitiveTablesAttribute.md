# SensitiveTablesAttribute constructor

Declares tables of an assembly that hold sensitive or internal data, by their names or patterns, e.g. the tables of a module with a prefix: `[assembly: SensitiveTables("acc_*", "aud_*")]`. A pattern may have the wildcards * and ?, and a schema, e.g. "sales.Payments"; without one, it is a table in the default schema (dbo, public) or in a database without schemas. See [`ISensitiveTableRegistry`](../ISensitiveTableRegistry.md), and [`SensitiveTableAttribute`](../SensitiveTableAttribute.md) for the table of a row.

```csharp
public SensitiveTablesAttribute(params string[] patterns)
```

| parameter | description |
| --- | --- |
| patterns | The names or the patterns of the tables. |

## See Also

* class [SensitiveTablesAttribute](../SensitiveTablesAttribute.md)