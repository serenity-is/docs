# CsvExporter class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Default implementation of [`ICsvExporter`](./ICsvExporter.md).

```csharp
public class CsvExporter : ICsvExporter
```

## Public Members

| name | description |
| --- | --- |
| [CsvExporter](CsvExporter/CsvExporter.md)() | The default constructor. |
| [Export](CsvExporter/Export.md)(…) |  |
| static [FormatValue](CsvExporter/FormatValue.md)(…) | Formats a value for CSV in a way that does not depend on a culture. |
| static [IsFormula](CsvExporter/IsFormula.md)(…) | Whether a spreadsheet could run the text as a formula: it starts with one of `= + - @`, a tab or a carriage return, after any spaces, as some programs skip them. |

## See Also

* interface [ICsvExporter](./ICsvExporter.md)
* **Source:** *[CsvExporter.cs](https://github.com/serenity-is/Serenity/blob/db6097f4508182f32ca00f9935b23aee0786c264/common-features/src/extensions/Modules/Reporting/DataReport/CsvExporter.cs)*