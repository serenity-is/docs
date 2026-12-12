# ListExportFilter.FilterOrder field

The order that [`AddListExport`](../../Serenity.Extensions.DependencyInjection/ReportingServiceCollectionExtensions/AddListExport.md) adds the filter with, so that it runs after the action filters of zero order, e.g. [JsonRequest], which reads the request of a service endpoint, and sees the result before them.

```csharp
public const int FilterOrder;
```

## See Also

* class [ListExportFilter](../ListExportFilter.md)