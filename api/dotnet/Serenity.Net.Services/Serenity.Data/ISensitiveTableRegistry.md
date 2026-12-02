# ISensitiveTableRegistry interface
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The tables that hold sensitive or internal data, which the features that browse or query the tables of a database, like the Data Explorer and the SQL datasets, leave out by default. Each module declares its own, with [`SensitiveTableAttribute`](./SensitiveTableAttribute.md) on its rows and [`SensitiveTablesAttribute`](./SensitiveTablesAttribute.md) on its assembly.

```csharp
public interface ISensitiveTableRegistry
```

## Members

| name | description |
| --- | --- |
| [Patterns](ISensitiveTableRegistry/Patterns.md) { get; } | Gets the names and the patterns of the sensitive tables. |
| [IsSensitive](ISensitiveTableRegistry/IsSensitive.md)(…) | Gets whether a table is sensitive. |

## See Also

* **Source:** *[ISensitiveTableRegistry.cs](https://github.com/serenity-is/Serenity/blob/5c67dd19edec5cada81dc820cb37970a1c87f35a/src/services/Data/Sensitive/ISensitiveTableRegistry.cs)*