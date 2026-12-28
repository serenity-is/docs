# DataReportExcelRenderer class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Default implementation of IDataReportExcelRenderer that renders a data report to an Excel package.

```csharp
public class DataReportExcelRenderer : IDataReportExcelRenderer
```

| parameter | description |
| --- | --- |
| options | The options. |
| httpContextAccessor | Gives the time zone of the user, see [`TimeZoneItemKey`](./DataReportExcelRenderer/TimeZoneItemKey.md). |
| localizer | The text localizer. |

## Public Members

| name | description |
| --- | --- |
| [DataReportExcelRenderer](DataReportExcelRenderer/DataReportExcelRenderer.md)(…) | Default implementation of IDataReportExcelRenderer that renders a data report to an Excel package. |
| [Render](DataReportExcelRenderer/Render.md)(…) | Renders the specified data report to Excel bytes. |
| const [TimeZoneItemKey](DataReportExcelRenderer/TimeZoneItemKey.md) | The key of the time zone of the user, a TimeZoneInfo, in the items of the HTTP context. |

## Protected Members

| name | description |
| --- | --- |
| virtual [GetTimeZone](DataReportExcelRenderer/GetTimeZone.md)() | Gets the time zone that UTC dates are written in, or null to write them in UTC. |

## See Also

* interface [IDataReportExcelRenderer](../../Serenity.Net.Services/Serenity.Reporting/IDataReportExcelRenderer.md)
* **Source:** *[DataReportExcelRenderer.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/Reporting/DataReport/DataReportExcelRenderer.cs)*