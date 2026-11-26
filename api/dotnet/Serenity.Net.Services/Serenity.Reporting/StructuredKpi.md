# StructuredKpi class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A key figure of a [`StructuredReportResult`](./StructuredReportResult.md), e.g. the revenue in the period of a report.

```csharp
public class StructuredKpi
```

## Public Members

| name | description |
| --- | --- |
| [StructuredKpi](StructuredKpi/StructuredKpi.md)() | The default constructor. |
| [Kind](StructuredKpi/Kind.md) { get; set; } | The kind of the value, e.g. money or percent. |
| [Label](StructuredKpi/Label.md) { get; set; } | The label of the figure. |
| [Note](StructuredKpi/Note.md) { get; set; } | A short note shown under the value, e.g. a comparison with a prior period. |
| [Tone](StructuredKpi/Tone.md) { get; set; } | The tone of the figure, i.e. "ok", "warn", "danger", "info" or "muted", if it should stand out. |
| [Value](StructuredKpi/Value.md) { get; set; } | The value of the figure, which is formatted by its [`Kind`](./StructuredKpi/Kind.md). |

## See Also

* **Source:** *[StructuredKpi.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/Structured/StructuredKpi.cs)*