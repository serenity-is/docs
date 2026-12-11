# HtmlReportPdfRenderer.GetDefaultTitle method

Gets the title of the PDF document for a report whose page has no title of its own, which is the title of the report in the registry, e.g. the one from its DisplayNameAttribute, if it is registered and has one. The converter uses the URL of the page as the title otherwise.

```csharp
protected virtual string? GetDefaultTitle(IReport report, ReportRenderOptions renderOptions)
```

| parameter | description |
| --- | --- |
| report | The report. |
| renderOptions | The render options. |

## See Also

* interface [IReport](../../../Serenity.Net.Services/Serenity.Reporting/IReport.md)
* class [ReportRenderOptions](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md)
* class [HtmlReportPdfRenderer](../HtmlReportPdfRenderer.md)