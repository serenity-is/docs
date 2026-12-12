# ListExportFilter.PrepareRequest method

Changes the request of the List call for the export: all the records up to the limit, one more to tell when there are more, and the columns of the export.

```csharp
protected virtual void PrepareRequest(ListRequest request, int maxRows, 
    IReadOnlyList<ReportColumn> columns)
```

| parameter | description |
| --- | --- |
| request | The request. |
| maxRows | The most rows of the export, zero or less for no limit. |
| columns | The columns of the export. |

## See Also

* class [ListRequest](../../../Serenity.Net.Services/Serenity.Services/ListRequest.md)
* class [ReportColumn](../../../Serenity.Net.Services/Serenity.Reporting/ReportColumn.md)
* class [ListExportFilter](../ListExportFilter.md)