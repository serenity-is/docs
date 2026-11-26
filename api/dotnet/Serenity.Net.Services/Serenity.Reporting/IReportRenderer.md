# IReportRenderer interface
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Abstraction for a report renderer that renders a report.

```csharp
public interface IReportRenderer
```

## Members

| name | description |
| --- | --- |
| [Render](IReportRenderer/Render.md)(…) | Renders a report. |
| [RenderAsync](IReportRenderer/RenderAsync.md)(…) | Renders a report asynchronously, e.g. to PDF, which takes a while. The default implementation calls [`Render`](./IReportRenderer/Render.md). |

## See Also

* **Source:** *[IReportRenderer.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/src/services/Reporting/Rendering/IReportRenderer.cs)*