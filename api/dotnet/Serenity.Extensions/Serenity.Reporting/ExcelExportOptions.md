# ExcelExportOptions class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options of the Excel files of [`DataReportExcelRenderer`](./DataReportExcelRenderer.md), read from the "ExcelExport" section of the settings.

```csharp
public class ExcelExportOptions
```

## Public Members

| name | description |
| --- | --- |
| [ExcelExportOptions](ExcelExportOptions/ExcelExportOptions.md)() | The default constructor. |
| [ConvertUtcDates](ExcelExportOptions/ConvertUtcDates.md) { get; set; } | Whether the UTC dates, e.g. the ones of a field with DateTimeKindAttribute, are written in a local time zone, as the grids show them. Defaults to true. When false, they are written in UTC. |
| [LargeExportCells](ExcelExportOptions/LargeExportCells.md) { get; set; } | The number of cells, i.e. rows multiplied by columns, from which a file is a large one. Defaults to 200,000. |
| [LargeExportWaitSeconds](ExcelExportOptions/LargeExportWaitSeconds.md) { get; set; } | How many seconds a large file waits for the others, before the user is asked to try again. Defaults to 60. |
| [MaxParallelLargeExports](ExcelExportOptions/MaxParallelLargeExports.md) { get; set; } | How many large files can be written at once, as they need a lot of memory. The others wait. Defaults to 4. Zero or less is no limit. |
| [TimeZone](ExcelExportOptions/TimeZone.md) { get; set; } | The time zone of the converted dates, e.g. "Europe/Istanbul", when the one of the user is not known, or null for the one of the server. |
| const [SectionKey](ExcelExportOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[ExcelExportOptions.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/Reporting/DataReport/ExcelExportOptions.cs)*