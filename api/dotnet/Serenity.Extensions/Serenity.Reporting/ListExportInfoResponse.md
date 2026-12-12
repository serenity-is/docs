# ListExportInfoResponse class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The answer of [`ListExportFilter`](./ListExportFilter.md) to a request with `format=info` in its header: how many records the list request matches, and the limits that apply to exporting them. The List call runs without returning its records, so the count has the filters, permissions and handler of the list.

```csharp
public class ListExportInfoResponse : ServiceResponse
```

## Public Members

| name | description |
| --- | --- |
| [ListExportInfoResponse](ListExportInfoResponse/ListExportInfoResponse.md)() | The default constructor. |
| [Formats](ListExportInfoResponse/Formats.md) { get; set; } | The formats that the filter writes, e.g. `xlsx` and `csv`. |
| [MaxListRows](ListExportInfoResponse/MaxListRows.md) { get; set; } | The most records that a List call for all the records (a take of zero) returns, by the DefaultPageSize and MaxPageSize of the request context, or null when there is no limit. It limits the exports that read the records with List calls, e.g. a PDF or a file that the browser writes, and not the ones of the filter. A handler that overrides its settings may return fewer, which the Take of its response tells. |
| [MaxRows](ListExportInfoResponse/MaxRows.md) { get; set; } | The most records that an Excel or CSV file of the list can have, see [`MaxRows`](./ListExportOptions/MaxRows.md) and [`MaxRows`](./ListExportAttribute/MaxRows.md), or null when there is no limit. |
| [TotalCount](ListExportInfoResponse/TotalCount.md) { get; set; } | The number of records that the list request matches. |

## See Also

* class [ServiceResponse](../../Serenity.Net.Services/Serenity.Services/ServiceResponse.md)
* **Source:** *[ListExportInfoResponse.cs](https://github.com/serenity-is/Serenity/blob/1c565a8faeb060a2feb360f782a26353101f66c3/common-features/src/extensions/Modules/Reporting/ListExport/ListExportInfoResponse.cs)*