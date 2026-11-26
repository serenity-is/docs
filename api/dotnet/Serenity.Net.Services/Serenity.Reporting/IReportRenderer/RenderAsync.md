# IReportRenderer.RenderAsync method

Renders a report asynchronously, e.g. to PDF, which takes a while. The default implementation calls [`Render`](./Render.md).

```csharp
public Task<ReportRenderResult> RenderAsync(IReport report, ReportRenderOptions renderOptions, 
    CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| report | Report object |
| renderOptions | Report render options |
| cancellationToken | The cancellation token |

## Return Value

The render result.

## See Also

* class [ReportRenderResult](../ReportRenderResult.md)
* interface [IReport](../IReport.md)
* class [ReportRenderOptions](../ReportRenderOptions.md)
* interface [IReportRenderer](../IReportRenderer.md)