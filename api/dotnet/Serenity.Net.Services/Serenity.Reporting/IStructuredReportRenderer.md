# IStructuredReportRenderer interface
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Renders an [`IStructuredReport`](./IStructuredReport.md) to a file, e.g. an Excel workbook with a sheet for each of its tables. The default report renderer uses it, if one is registered, for the structured reports.

```csharp
public interface IStructuredReportRenderer
```

## Members

| name | description |
| --- | --- |
| [RenderAsync](IStructuredReportRenderer/RenderAsync.md)(…) | Renders a structured report in the export format of the options, e.g. "xlsx", "csv" or "pdf". |

## See Also

* **Source:** *[IStructuredReportRenderer.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/src/services/Reporting/Structured/IStructuredReportRenderer.cs)*