# ReportingServiceCollectionExtensions.AddListExport method

Adds [`ListExportFilter`](../../Serenity.Reporting/ListExportFilter.md) to all the actions, which turns a List call into an Excel or CSV file when its request asks for it, see the filter. Also adds the Excel and CSV exporters.

```csharp
public static void AddListExport(this IServiceCollection services)
```

| parameter | description |
| --- | --- |
| services | The service collection. |

## See Also

* class [ReportingServiceCollectionExtensions](../ReportingServiceCollectionExtensions.md)