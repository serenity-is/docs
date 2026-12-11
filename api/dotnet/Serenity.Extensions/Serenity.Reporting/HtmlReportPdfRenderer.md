# HtmlReportPdfRenderer class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Default implementation for IHtmlReportPdfRenderer

```csharp
public class HtmlReportPdfRenderer : IHtmlReportPdfRenderer
```

| parameter | description |
| --- | --- |
| htmlToPdfConverter | The HTML to PDF converter |
| renderUrlBuilder | The render URL builder |
| wkHtmlToPdfConverter | The WKHtmlToPdf converter, for the reports that request it |
| reportRegistry | The report registry, which tells the title of a report, see [`GetDefaultTitle`](./HtmlReportPdfRenderer/GetDefaultTitle.md) |

## Public Members

| name | description |
| --- | --- |
| [HtmlReportPdfRenderer](HtmlReportPdfRenderer/HtmlReportPdfRenderer.md)(…) | Default implementation for IHtmlReportPdfRenderer |
| virtual [Render](HtmlReportPdfRenderer/Render.md)(…) |  |
| virtual [RenderAsync](HtmlReportPdfRenderer/RenderAsync.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| readonly [environmentSettings](HtmlReportPdfRenderer/environmentSettings.md) | The environment settings used to resolve the internal URL of the web site. |
| readonly [htmlToPdfConverter](HtmlReportPdfRenderer/htmlToPdfConverter.md) | The HTML to PDF converter used to render the report. |
| readonly [httpContextAccessor](HtmlReportPdfRenderer/httpContextAccessor.md) | The HTTP context accessor used to access the current request. |
| readonly [renderUrlBuilder](HtmlReportPdfRenderer/renderUrlBuilder.md) | The render URL builder used to build the report callback URL. |
| readonly [reportRegistry](HtmlReportPdfRenderer/reportRegistry.md) | The optional report registry, which tells the title of a report. |
| readonly [wkHtmlToPdfConverter](HtmlReportPdfRenderer/wkHtmlToPdfConverter.md) | The optional WKHtmlToPdf converter used when a report requests it. |
| virtual [ForwardCookies](HtmlReportPdfRenderer/ForwardCookies.md)(…) | Forwards the cookies from the render URL to the converter options. |
| virtual [GetConverterFor](HtmlReportPdfRenderer/GetConverterFor.md)(…) | Gets the converter to use for the specified report, preferring the WKHtmlToPdf converter when the report is marked with UseWKHtmlToPdfAttribute. |
| virtual [GetConverterOptions](HtmlReportPdfRenderer/GetConverterOptions.md)(…) | Gets the converter options for the specified report, building the render URL and forwarding cookies. |
| virtual [GetDefaultTitle](HtmlReportPdfRenderer/GetDefaultTitle.md)(…) | Gets the title of the PDF document for a report whose page has no title of its own, which is the title of the report in the registry, e.g. the one from its DisplayNameAttribute, if it is registered and has one. The converter uses the URL of the page as the title otherwise. |

## See Also

* interface [IHtmlReportPdfRenderer](../../Serenity.Net.Services/Serenity.Reporting/IHtmlReportPdfRenderer.md)
* **Source:** *[HtmlReportPdfRenderer.cs](https://github.com/serenity-is/Serenity/blob/ff4b802503cf350299f29b56a74802988460fe16/common-features/src/extensions/Modules/Reporting/HtmlToPdf/HtmlReportPdfRenderer.cs)*