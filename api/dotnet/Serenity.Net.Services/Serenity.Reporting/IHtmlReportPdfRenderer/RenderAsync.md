# IHtmlReportPdfRenderer.RenderAsync method

Renders the specified report to PDF asynchronously. The default implementation calls [`Render`](./Render.md).

```csharp
public Task<byte[]> RenderAsync(IReport report, ReportRenderOptions renderOptions, 
    CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| report | The report. |
| renderOptions | Report render options |
| cancellationToken | The cancellation token |

## See Also

* interface [IReport](../IReport.md)
* class [ReportRenderOptions](../ReportRenderOptions.md)
* interface [IHtmlReportPdfRenderer](../IHtmlReportPdfRenderer.md)