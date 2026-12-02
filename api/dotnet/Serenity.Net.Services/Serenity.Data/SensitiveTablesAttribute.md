# SensitiveTablesAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Declares tables of an assembly that hold sensitive or internal data, by their names or patterns, e.g. the tables of a module with a prefix: `[assembly: SensitiveTables("acc_*", "aud_*")]`. A pattern may have the wildcards * and ?, and a schema, e.g. "sales.Payments"; without one, it is a table in the default schema (dbo, public) or in a database without schemas. See [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md), and [`SensitiveTableAttribute`](./SensitiveTableAttribute.md) for the table of a row.

```csharp
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public class SensitiveTablesAttribute : Attribute
```

| parameter | description |
| --- | --- |
| patterns | The names or the patterns of the tables. |

## Public Members

| name | description |
| --- | --- |
| [SensitiveTablesAttribute](SensitiveTablesAttribute/SensitiveTablesAttribute.md)(…) | Declares tables of an assembly that hold sensitive or internal data, by their names or patterns, e.g. the tables of a module with a prefix: `[assembly: SensitiveTables("acc_*", "aud_*")]`. A pattern may have the wildcards * and ?, and a schema, e.g. "sales.Payments"; without one, it is a table in the default schema (dbo, public) or in a database without schemas. See [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md), and [`SensitiveTableAttribute`](./SensitiveTableAttribute.md) for the table of a row. |
| [Patterns](SensitiveTablesAttribute/Patterns.md) { get; } | Gets the names or the patterns of the tables. |

## See Also

* **Source:** *[SensitiveTablesAttribute.cs](https://github.com/serenity-is/Serenity/blob/5c67dd19edec5cada81dc820cb37970a1c87f35a/src/services/Data/Mapping/SensitiveTablesAttribute.cs)*