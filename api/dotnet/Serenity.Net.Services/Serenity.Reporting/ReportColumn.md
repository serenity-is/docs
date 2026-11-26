# ReportColumn class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Information about a report column.

```csharp
public class ReportColumn
```

## Public Members

| name | description |
| --- | --- |
| [ReportColumn](ReportColumn/ReportColumn.md)() | The default constructor. |
| [DataType](ReportColumn/DataType.md) { get; set; } | Gets or sets the data type of values for the column. |
| [Decorator](ReportColumn/Decorator.md) { get; set; } | Gets or sets the decorator to use for the column. |
| [Format](ReportColumn/Format.md) { get; set; } | Gets or sets the format string to use. |
| [Kind](ReportColumn/Kind.md) { get; set; } | Gets or sets the kind of the values of the column, e.g. money, which decides how they are formatted when the column has no [`Format`](./ReportColumn/Format.md). |
| [Link](ReportColumn/Link.md) { get; set; } | Gets or sets the link of the values of the column, with the names of the properties of the row in braces, e.g. "~/Northwind/Customer#view/{CustomerID}". Only a report that is shown on a page uses it. |
| [Name](ReportColumn/Name.md) { get; set; } | Gets or sets the property name or field name of the column. |
| [Title](ReportColumn/Title.md) { get; set; } | Gets or sets the title for the column. |
| [Tone](ReportColumn/Tone.md) { get; set; } | Gets or sets the name of the property of the row that holds the tone of the value, i.e. "ok", "warn", "danger", "info" or "muted", which shows the value as a badge. Only a report that is shown on a page uses it. |
| [Total](ReportColumn/Total.md) { get; set; } | Gets or sets how the total of the column is computed. |
| [Width](ReportColumn/Width.md) { get; set; } | Gets or sets the preferred width of the column. |
| [WrapText](ReportColumn/WrapText.md) { get; set; } | Gets or sets a value indicating whether the text should be wrapped. |

## See Also

* **Source:** *[ReportColumn.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/DataReport/ReportColumn.cs)*