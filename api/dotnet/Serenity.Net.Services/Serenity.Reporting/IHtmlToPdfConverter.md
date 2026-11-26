# IHtmlToPdfConverter interface
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Abstraction for service that converts HTML to PDF

```csharp
public interface IHtmlToPdfConverter
```

## Members

| name | description |
| --- | --- |
| [Convert](IHtmlToPdfConverter/Convert.md)(…) | Converts HTML to PDF |
| [ConvertAsync](IHtmlToPdfConverter/ConvertAsync.md)(…) | Converts HTML to PDF asynchronously. The default implementation calls [`Convert`](./IHtmlToPdfConverter/Convert.md), a converter that does its work asynchronously, e.g. by driving a browser, should override it. |

## See Also

* **Source:** *[IHtmlToPdfConverter.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/src/services/Reporting/HtmlToPdf/IHtmlToPdfConverter.cs)*