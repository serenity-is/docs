# DefaultSensitiveTableRegistry class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The default [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md), with the tables of the rows with [`SensitiveTableAttribute`](./SensitiveTableAttribute.md) and the patterns of the [`SensitiveTablesAttribute`](./SensitiveTablesAttribute.md)s of the assemblies of the type source. A pattern without a schema matches a table in the default schema (dbo, public) or in a database without schemas, case insensitively.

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
| static readonly [DefaultSchemas](DefaultSensitiveTableRegistry/DefaultSchemas.md) | The schemas that a pattern without a schema matches, besides none. |

## Protected Members

| name | description |
| --- | --- |
| [DefaultSensitiveTableRegistry](DefaultSensitiveTableRegistry/DefaultSensitiveTableRegistry.md)(…) | Creates a registry of some patterns. It is not public, as the dependency injection would not know which of the constructors to use. |

## See Also

* interface [ISensitiveTableRegistry](./ISensitiveTableRegistry.md)
* **Source:** *[DefaultSensitiveTableRegistry.cs](https://github.com/serenity-is/Serenity/blob/ced4bb66b04b291f55f1b3c0f9bcae353e46de23/src/services/Data/Sensitive/DefaultSensitiveTableRegistry.cs)*