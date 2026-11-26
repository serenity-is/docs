# IStructuredReport interface
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A report that returns a structured result, i.e. one or more tables with an optional set of KPIs and a chart, instead of a design to render or a URL to open. The same result can be shown on a page, exported to Excel with a sheet per table, or to CSV with its main table, so the report does not need a separate design for each.

```csharp
public interface IStructuredReport : IReport
```

## Members

| name | description |
| --- | --- |
| [GetResultAsync](IStructuredReport/GetResultAsync.md)(…) | Runs the report with its current parameters and returns its result. |

## See Also

* interface [IReport](./IReport.md)
* **Source:** *[IStructuredReport.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/src/services/Reporting/Structured/IStructuredReport.cs)*