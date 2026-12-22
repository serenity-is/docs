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
| [Schema](SensitiveTablePattern/Schema.md) { get; set; } | The schema, or null for any schema or a database without schemas. |

## See Also

* **Source:** *[SensitiveTablePattern.cs](https://github.com/serenity-is/Serenity/blob/987c04edf75508395a4521759422e52c8c889318/src/services/Data/Sensitive/SensitiveTablePattern.cs)*