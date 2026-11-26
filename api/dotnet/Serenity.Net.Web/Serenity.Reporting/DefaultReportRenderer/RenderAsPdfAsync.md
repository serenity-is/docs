# DefaultReportRenderer.RenderAsPdfAsync method

Renders an HTML report as PDF asynchronously.

```csharp
protected virtual Task<ReportRenderResult> RenderAsPdfAsync(IReport report, 
    ReportRenderOptions renderOptions, CancellationToken cancellationToken)
```

| parameter | description |
| --- | --- |
| report | The report. |
| renderOptions | The render options. |
| cancellationToken | The cancellation token. |

## Return Value

The render result.

## See Also

* class [ReportRenderResult](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderResult.md)
* interface [IReport](../../../Serenity.Net.Services/Serenity.Reporting/IReport.md)
* class [ReportRenderOptions](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md)
* class [DefaultReportRenderer](../DefaultReportRenderer.md)