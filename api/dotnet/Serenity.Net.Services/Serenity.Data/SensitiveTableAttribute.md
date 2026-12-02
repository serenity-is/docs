# SensitiveTableAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Marks the table of a row as one that holds sensitive or internal data, e.g. the users, the sessions or a log, so that the features that browse or query the tables of a database, like the Data Explorer and the SQL datasets, leave it out by default. See [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md), and [`SensitiveTablesAttribute`](./SensitiveTablesAttribute.md) for tables without a row.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class SensitiveTableAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [SensitiveTableAttribute](SensitiveTableAttribute/SensitiveTableAttribute.md)() | The default constructor. |

## See Also

* **Source:** *[SensitiveTableAttribute.cs](https://github.com/serenity-is/Serenity/blob/5c67dd19edec5cada81dc820cb37970a1c87f35a/src/services/Data/Mapping/SensitiveTableAttribute.cs)*