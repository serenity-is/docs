# DefaultSensitiveTableRegistry class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The default [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md), with the tables of the rows with [`SensitiveTableAttribute`](./SensitiveTableAttribute.md) and the patterns of the [`SensitiveTablesAttribute`](./SensitiveTablesAttribute.md)s of the assemblies of the type source. A pattern without a schema matches the table in any schema, or in a database without schemas, case insensitively, as the schema may be the name of the user or the database, e.g. in Oracle.

```csharp
public class DefaultSensitiveTableRegistry : ISensitiveTableRegistry
```

## Public Members

| name | description |
| --- | --- |
| [DefaultSensitiveTableRegistry](DefaultSensitiveTableRegistry/DefaultSensitiveTableRegistry.md)(…) | Creates the registry of the rows and the assemblies of a type source. |
| static [FromPatterns](DefaultSensitiveTableRegistry/FromPatterns.md)(…) | Creates a registry of some patterns, e.g. for a test. |
| [Patterns](DefaultSensitiveTableRegistry/Patterns.md) { get; } |  |
| [IsSensitive](DefaultSensitiveTableRegistry/IsSensitive.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| [DefaultSensitiveTableRegistry](DefaultSensitiveTableRegistry/DefaultSensitiveTableRegistry.md)(…) | Creates a registry of some patterns. It is not public, as the dependency injection would not know which of the constructors to use. |

## See Also

* interface [ISensitiveTableRegistry](./ISensitiveTableRegistry.md)
* **Source:** *[DefaultSensitiveTableRegistry.cs](https://github.com/serenity-is/Serenity/blob/987c04edf75508395a4521759422e52c8c889318/src/services/Data/Sensitive/DefaultSensitiveTableRegistry.cs)*