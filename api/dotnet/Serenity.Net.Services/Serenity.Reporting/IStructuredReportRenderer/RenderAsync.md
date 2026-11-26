# IStructuredReportRenderer.RenderAsync method

Renders a structured report in the export format of the options, e.g. "xlsx", "csv" or "pdf".

```csharp
public Task<ReportRenderResult> RenderAsync(IStructuredReport report, 
    ReportRenderOptions renderOptions, CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| report | The report. |
| renderOptions | The render options. |
| cancellationToken | The cancellation token. |

## Return Value

The render result.

## See Also

* class [ReportRenderResult](../ReportRenderResult.md)
* interface [IStructuredReport](../IStructuredReport.md)
* class [ReportRenderOptions](../ReportRenderOptions.md)
* interface [IStructuredReportRenderer](../IStructuredReportRenderer.md)