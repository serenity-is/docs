# SensitiveTablePattern record
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A name or a pattern of sensitive tables, see [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md).

```csharp
public record SensitiveTablePattern
```

## Public Members

| name | description |
| --- | --- |
| [SensitiveTablePattern](SensitiveTablePattern/SensitiveTablePattern.md)(…) | A name or a pattern of sensitive tables, see [`ISensitiveTableRegistry`](./ISensitiveTableRegistry.md). |
| static [Parse](SensitiveTablePattern/Parse.md)(…) | Parses a pattern, e.g. "aud_*", "dbo.Users" or "[sales].[Payments]". |
| [Name](SensitiveTablePattern/Name.md) { get; set; } | The table name, which may have the wildcards * and ?. |
| [Schema](SensitiveTablePattern/Schema.md) { get; set; } | The schema, or null for the default schema (dbo, public) or a database without schemas. |

## See Also

* **Source:** *[SensitiveTablePattern.cs](https://github.com/serenity-is/Serenity/blob/5c67dd19edec5cada81dc820cb37970a1c87f35a/src/services/Data/Sensitive/SensitiveTablePattern.cs)*