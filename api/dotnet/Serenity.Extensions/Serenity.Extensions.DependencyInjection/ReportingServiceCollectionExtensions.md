# ReportingServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register reporting services in Extensions

```csharp
public static class ReportingServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddCsvExporter](ReportingServiceCollectionExtensions/AddCsvExporter.md)(…) | Adds the CSV exporter. |
| static [AddExcelExporter](ReportingServiceCollectionExtensions/AddExcelExporter.md)(…) | Adds excel exporter |
| static [AddHtmlToPdf](ReportingServiceCollectionExtensions/AddHtmlToPdf.md)(…) | Adds HTML to PDF rendering services. |
| static [AddListExport](ReportingServiceCollectionExtensions/AddListExport.md)(…) | Adds [`ListExportFilter`](../Serenity.Reporting/ListExportFilter.md) to all the actions, which turns a List call into an Excel or CSV file when its request asks for it, see the filter. Also adds the Excel and CSV exporters. |
| static [AddReporting](ReportingServiceCollectionExtensions/AddReporting.md)(…) | Adds reporting services, including the report registry, factory, renderer, and tree. |

## See Also

* **Source:** *[ReportingServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Reporting/ReportingServiceCollectionExtensions.cs)*