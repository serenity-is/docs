# ListExportFilter class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Turns a List call into an Excel or CSV file of the records it returns, when the request has the [`HeaderName`](./ListExportFilter/HeaderName.md) header. The List action runs as it is, with its own request type, handler, permissions and filters, so the file has the records that the list shows. A request for all records (a Take of zero), or for more than [`MaxRows`](./ListExportOptions/MaxRows.md), is limited to that, and an export that has more is refused. The paging limits of the request handler, e.g. MaxPageSize, do not apply to an export, as its own limit replaces them.

```csharp
public class ListExportFilter : IAsyncActionFilter
```

| parameter | description |
| --- | --- |
| options | The options. |
| columnsTypes | Finds the columns types by their keys. |
| permissions | The permission service. |
| localizer | The text localizer. |

## Public Members

| name | description |
| --- | --- |
| [ListExportFilter](ListExportFilter/ListExportFilter.md)(…) | Turns a List call into an Excel or CSV file of the records it returns, when the request has the [`HeaderName`](./ListExportFilter/HeaderName.md) header. The List action runs as it is, with its own request type, handler, permissions and filters, so the file has the records that the list shows. A request for all records (a Take of zero), or for more than [`MaxRows`](./ListExportOptions/MaxRows.md), is limited to that, and an export that has more is refused. The paging limits of the request handler, e.g. MaxPageSize, do not apply to an export, as its own limit replaces them. |
| [OnActionExecutionAsync](ListExportFilter/OnActionExecutionAsync.md)(…) |  |
| const [FilterOrder](ListExportFilter/FilterOrder.md) | The order that [`AddListExport`](../Serenity.Extensions.DependencyInjection/ReportingServiceCollectionExtensions/AddListExport.md) adds the filter with, so that it runs after the action filters of zero order, e.g. [JsonRequest], which reads the request of a service endpoint, and sees the result before them. |
| const [HeaderName](ListExportFilter/HeaderName.md) | The name of the header that asks for an export. |
| const [RowCountItemKey](ListExportFilter/RowCountItemKey.md) | The key of the number of the records of an export in the items of the HTTP context, e.g. for an audit log. |
| static [GetFileName](ListExportFilter/GetFileName.md)(…) | Gets a file name that is safe to use, from the name that the caller asked for, or from the columns key and the current time when it did not ask for one. |

## Protected Members

| name | description |
| --- | --- |
| virtual [IsColumnsOfList](ListExportFilter/IsColumnsOfList.md)(…) | Whether the columns type is of the list that the action returns: the row of the columns type, see BasedOnRowAttribute, and the row of the ListResponse of the action are the same type or have the same table. True when one of them is not known. |
| virtual [PrepareInfoRequest](ListExportFilter/PrepareInfoRequest.md)(…) | Changes the request of the List call for `format=info`: the total count of the records, without the records, and only their keys. |
| virtual [PrepareRequest](ListExportFilter/PrepareRequest.md)(…) | Changes the request of the List call for the export: all the records up to the limit, one more to tell when there are more, and the columns of the export. |

## Remarks

The header has the options of the export in the form of a query string:

* `format`: `xlsx` or `csv`, or `info` to run the List call without returning its records, and get how many records it matches and the limits of the export, see [`ListExportInfoResponse`](./ListExportInfoResponse.md).
* `columns`: the key of the columns script of the list, e.g. `Northwind.Order`, whose columns type gives the titles, formats and types of the columns. The user must have the permission of the script. Optional for `info`.
* `fileName`: the name of the file, without its extension; optional.
* `header`: `false` for a CSV without the line of the titles; optional.
* `timeZone`: the time zone of the user, e.g. `Europe/Istanbul`, that the UTC dates of an Excel file are written in; optional. The one of the request is used when it is not given.

The columns, in their order, are the ExportColumns of the request, or all the columns of the columns type when it has none. The columns whose ReadPermissionAttribute the user doesn't have are left out. A column that the columns type does not have, or the user can't read, is an error. They are added to the IncludeColumns, and removed from its ExcludeColumns. The row of the columns type, see BasedOnRowAttribute, must be of the table of the records that the List action returns, when both are known, so that the columns of one list can't read the properties of another.

## See Also

* **Source:** *[ListExportFilter.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/Reporting/ListExport/ListExportFilter.cs)*