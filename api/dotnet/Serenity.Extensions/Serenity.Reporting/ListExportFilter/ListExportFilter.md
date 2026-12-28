# ListExportFilter constructor

Turns a List call into an Excel or CSV file of the records it returns, when the request has the [`HeaderName`](./HeaderName.md) header. The List action runs as it is, with its own request type, handler, permissions and filters, so the file has the records that the list shows. A request for all records (a Take of zero), or for more than [`MaxRows`](../ListExportOptions/MaxRows.md), is limited to that, and an export that has more is refused. The paging limits of the request handler, e.g. MaxPageSize, do not apply to an export, as its own limit replaces them.

```csharp
public ListExportFilter(IOptions<ListExportOptions> options, ListExportColumnsTypes columnsTypes, 
    IPermissionService permissions, ITextLocalizer localizer)
```

| parameter | description |
| --- | --- |
| options | The options. |
| columnsTypes | Finds the columns types by their keys. |
| permissions | The permission service. |
| localizer | The text localizer. |

## Remarks

The header has the options of the export in the form of a query string:

* `format`: `xlsx` or `csv`, or `info` to run the List call without returning its records, and get how many records it matches and the limits of the export, see [`ListExportInfoResponse`](../ListExportInfoResponse.md).
* `columns`: the key of the columns script of the list, e.g. `Northwind.Order`, whose columns type gives the titles, formats and types of the columns. The user must have the permission of the script. Optional for `info`.
* `fileName`: the name of the file, without its extension; optional.
* `header`: `false` for a CSV without the line of the titles; optional.
* `timeZone`: the time zone of the user, e.g. `Europe/Istanbul`, that the UTC dates of an Excel file are written in; optional. The one of the request is used when it is not given.

The columns, in their order, are the ExportColumns of the request, or all the columns of the columns type when it has none. The columns whose ReadPermissionAttribute the user doesn't have are left out. A column that the columns type does not have, or the user can't read, is an error. They are added to the IncludeColumns, and removed from its ExcludeColumns. The row of the columns type, see BasedOnRowAttribute, must be of the table of the records that the List action returns, when both are known, so that the columns of one list can't read the properties of another.

## See Also

* class [ListExportOptions](../ListExportOptions.md)
* class [ListExportColumnsTypes](../ListExportColumnsTypes.md)
* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [ListExportFilter](../ListExportFilter.md)