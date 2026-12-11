# HtmlReportPdfRenderer constructor

Default implementation for IHtmlReportPdfRenderer

```csharp
public HtmlReportPdfRenderer(IHtmlToPdfConverter htmlToPdfConverter, 
    IHtmlReportRenderUrlBuilder renderUrlBuilder, 
    IWKHtmlToPdfConverter? wkHtmlToPdfConverter = null, IReportRegistry? reportRegistry = null)
```

| parameter | description |
| --- | --- |
| htmlToPdfConverter | The HTML to PDF converter |
| renderUrlBuilder | The render URL builder |
| wkHtmlToPdfConverter | The WKHtmlToPdf converter, for the reports that request it |
| reportRegistry | The report registry, which tells the title of a report, see [`GetDefaultTitle`](./GetDefaultTitle.md) |

## See Also

* interface [IHtmlToPdfConverter](../../../Serenity.Net.Services/Serenity.Reporting/IHtmlToPdfConverter.md)
* interface [IHtmlReportRenderUrlBuilder](../../../Serenity.Net.Services/Serenity.Reporting/IHtmlReportRenderUrlBuilder.md)
* interface [IWKHtmlToPdfConverter](../../../Serenity.Net.Services/Serenity.Reporting/IWKHtmlToPdfConverter.md)
* interface [IReportRegistry](../../../Serenity.Net.Services/Serenity.Reporting/IReportRegistry.md)
* class [HtmlReportPdfRenderer](../HtmlReportPdfRenderer.md)