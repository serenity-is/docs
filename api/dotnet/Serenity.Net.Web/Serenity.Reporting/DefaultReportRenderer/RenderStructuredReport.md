# DefaultReportRenderer.RenderStructuredReport method

Renders a structured report with the IStructuredReportRenderer service.

```csharp
protected virtual ReportRenderResult RenderStructuredReport(IStructuredReport report, 
    ReportRenderOptions renderOptions)
```

| parameter | description |
| --- | --- |
| report | The report. |
| renderOptions | The options. |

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