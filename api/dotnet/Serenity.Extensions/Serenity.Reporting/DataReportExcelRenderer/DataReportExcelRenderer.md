# DataReportExcelRenderer constructor

Default implementation of IDataReportExcelRenderer that renders a data report to an Excel package.

```csharp
public DataReportExcelRenderer(IOptions<ExcelExportOptions>? options = null, 
    IHttpContextAccessor? httpContextAccessor = null, ITextLocalizer? localizer = null)
```

| parameter | description |
| --- | --- |
| options | The options. |
| httpContextAccessor | Gives the time zone of the user, see [`TimeZoneItemKey`](./TimeZoneItemKey.md). |
| localizer | The text localizer. |

## See Also

* class [ExcelExportOptions](../ExcelExportOptions.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* class [DataReportExcelRenderer](../DataReportExcelRenderer.md)