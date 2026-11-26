# DefaultReportRenderer.RenderAsHtmlAsync method

Renders a report as HTML, with its data from CancellationToken).

```csharp
protected virtual Task<ReportRenderResult> RenderAsHtmlAsync(IReport report, 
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
| InvalidOperationException | The report has no design attribute. |

## See Also

* class [ReportRenderResult](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderResult.md)
* interface [IReport](../../../Serenity.Net.Services/Serenity.Reporting/IReport.md)
* class [ReportRenderOptions](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md)
* class [DefaultReportRenderer](../DefaultReportRenderer.md)