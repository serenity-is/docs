# IReport interface
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The basic interface for all reports.

```csharp
public interface IReport
```

## Members

| name | description |
| --- | --- |
| [GetData](IReport/GetData.md)() | Returns the data for the report. |
| [GetDataAsync](IReport/GetDataAsync.md)(…) | Returns the data for the report asynchronously. The default implementation calls [`GetData`](./IReport/GetData.md), a report that gets its data asynchronously, e.g. from a database or a service, should override it. |

## See Also

* **Source:** *[IReport.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/src/services/Reporting/IReport.cs)*