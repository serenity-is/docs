# StructuredReportResult class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The result of an [`IStructuredReport`](./IStructuredReport.md).

```csharp
public class StructuredReportResult
```

## Public Members

| name | description |
| --- | --- |
| [StructuredReportResult](StructuredReportResult/StructuredReportResult.md)() | The default constructor. |
| [Chart](StructuredReportResult/Chart.md) { get; set; } | The chart shown above the tables, if any. |
| [EmptyText](StructuredReportResult/EmptyText.md) { get; set; } | The text to show when the main table has no rows, instead of a generic one. |
| [Kpis](StructuredReportResult/Kpis.md) { get; set; } | The key figures shown above the tables, if any. |
| [Tables](StructuredReportResult/Tables.md) { get; set; } | The tables of the result. The first one is the main table, e.g. the one a CSV export contains, and the others are details, which an Excel export puts on sheets of their own. |

## See Also

* **Source:** *[StructuredReportResult.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/Structured/StructuredReportResult.cs)*