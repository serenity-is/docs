# CsvExportOptions class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options of a CSV export, see [`ICsvExporter`](./ICsvExporter.md).

```csharp
public class CsvExportOptions
```

## Public Members

| name | description |
| --- | --- |
| [CsvExportOptions](CsvExportOptions/CsvExportOptions.md)() | The default constructor. |
| [ByteOrderMark](CsvExportOptions/ByteOrderMark.md) { get; set; } | Whether the file starts with the byte order mark of UTF-8, which Excel needs to read a UTF-8 CSV as one. Defaults to true. |
| [EscapeFormulas](CsvExportOptions/EscapeFormulas.md) { get; set; } | Whether texts that a spreadsheet would run as a formula, which start with =, +, -, @, a tab or a carriage return, get a ' before them, as a CSV of data that users typed could otherwise run their formulas when it is opened. Defaults to true. |
| [IncludeHeader](CsvExportOptions/IncludeHeader.md) { get; set; } | Whether the first line has the titles of the columns. Defaults to true. |
| [Separator](CsvExportOptions/Separator.md) { get; set; } | The separator of the values. Defaults to a comma. |

## See Also

* **Source:** *[CsvExportOptions.cs](https://github.com/serenity-is/Serenity/blob/1c565a8faeb060a2feb360f782a26353101f66c3/common-features/src/extensions/Modules/Reporting/DataReport/CsvExportOptions.cs)*