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
| static [EscapeFormula](CsvExporter/EscapeFormula.md)(…) | Puts a ' before a text that a spreadsheet would run as a formula, see [`IsFormula`](./CsvExporter/IsFormula.md), and also after each semicolon, tab and line break in it that such a text follows: a program that expects another separator than the one of the file, e.g. Excel in many European languages, starts a new cell there. As lists and phone numbers can have a - or + there, these two are only escaped when the line goes on like a formula that could do something, with one of `( | !`. |
| static [FormatValue](CsvExporter/FormatValue.md)(…) | Formats a value for CSV in a way that does not depend on a culture. |
| static [IsFormula](CsvExporter/IsFormula.md)(…) | Whether a spreadsheet could run the text as a formula: it starts with one of `= + - @`, also in their full-width form, a tab or a carriage return, after any spaces, as some programs skip them. |

## See Also

* interface [ICsvExporter](./ICsvExporter.md)
* **Source:** *[CsvExporter.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Reporting/DataReport/CsvExporter.cs)*