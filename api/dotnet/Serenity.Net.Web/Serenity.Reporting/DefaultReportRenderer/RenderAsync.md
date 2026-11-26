# DefaultReportRenderer.RenderAsync method

```csharp
public Task<ReportRenderResult> RenderAsync(IReport report, ReportRenderOptions renderOptions, 
    CancellationToken cancellationToken = default)
```

## Remarks

An HTML report, with its data from CancellationToken), its PDF, and a structured report, are rendered asynchronously, the others as [`Render`](./Render.md) does.

## See Also

* class [ReportRenderResult](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderResult.md)
* interface [IReport](../../../Serenity.Net.Services/Serenity.Reporting/IReport.md)
* class [ReportRenderOptions](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md)
* class [DefaultReportRenderer](../DefaultReportRenderer.md)