# DefaultReportRenderer.RenderStructuredReportAsync method

Renders a structured report asynchronously with the IStructuredReportRenderer service.

```csharp
protected virtual Task<ReportRenderResult> RenderStructuredReportAsync(IStructuredReport report, 
    ReportRenderOptions renderOptions, CancellationToken cancellationToken)
```

| parameter | description |
| --- | --- |
| report | The report. |
| renderOptions | The options. |
| cancellationToken | The cancellation token. |

## Return Value

The render result.

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | No IStructuredReportRenderer is registered. |

## See Also

* class [ReportRenderResult](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderResult.md)
* interface [IStructuredReport](../../../Serenity.Net.Services/Serenity.Reporting/IStructuredReport.md)
* class [ReportRenderOptions](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md)
* class [DefaultReportRenderer](../DefaultReportRenderer.md)