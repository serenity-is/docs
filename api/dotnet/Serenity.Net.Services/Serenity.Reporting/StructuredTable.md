# StructuredTable class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A table of a [`StructuredReportResult`](./StructuredReportResult.md).

```csharp
public class StructuredTable
```

## Public Members

| name | description |
| --- | --- |
| [StructuredTable](StructuredTable/StructuredTable.md)() | The default constructor. |
| [Columns](StructuredTable/Columns.md) { get; set; } | The columns of the table. [`ObjectTypeToList`](./ReportColumnConverter/ObjectTypeToList.md) can create them from the type of its rows. |
| [Key](StructuredTable/Key.md) { get; set; } | The key of the table, which should be unique in its result. |
| [Rows](StructuredTable/Rows.md) { get; set; } | The rows of the table, e.g. objects, entity rows or dictionaries, which have a value for the name of each column. |
| [Title](StructuredTable/Title.md) { get; set; } | The title of the table, e.g. the name of its sheet in an Excel export. |
| [Totals](StructuredTable/Totals.md) { get; set; } | The totals of the columns by their names, which are used instead of the ones [`Total`](./ReportColumn/Total.md) computes, e.g. for a column whose total is a ratio of the totals of two others, like an average order value. |

## See Also

* **Source:** *[StructuredTable.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/Structured/StructuredTable.cs)*