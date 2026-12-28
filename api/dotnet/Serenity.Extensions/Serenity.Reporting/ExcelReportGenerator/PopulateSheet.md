# ExcelReportGenerator.PopulateSheet method

Populates the specified worksheet with the given columns and rows.

```csharp
public static void PopulateSheet(IXLWorksheet worksheet, List<ReportColumn> columns, IList rows, 
    string tableName = "Table1", XLTableTheme? tableStyle = null, int startRow = 1, 
    int startCol = 1, int autoFitRows = 250, TimeZoneInfo? utcTimeZone = null)
```

| parameter | description |
| --- | --- |
| worksheet | The worksheet to populate. |
| columns | The report columns. |
| rows | The data rows. |
| tableName | The table name. |
| tableStyle | The table theme. |
| startRow | The starting row. |
| startCol | The starting column. |
| autoFitRows | The number of rows to auto-fit. |
| utcTimeZone | The time zone to show UTC dates in, or null to write them as they are. |

## See Also

* class [ReportColumn](../../../Serenity.Net.Services/Serenity.Reporting/ReportColumn.md)
* class [ExcelReportGenerator](../ExcelReportGenerator.md)