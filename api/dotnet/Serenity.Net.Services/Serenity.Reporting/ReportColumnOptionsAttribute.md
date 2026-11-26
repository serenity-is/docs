# ReportColumnOptionsAttribute class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Sets the options of the report column of a property, e.g. the kind of its values and its total, which [`ReportColumnConverter`](./ReportColumnConverter.md) copies to the [`ReportColumn`](./ReportColumn.md) it creates.

```csharp
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class ReportColumnOptionsAttribute : Attribute
```

| parameter | description |
| --- | --- |
| kind | The kind of the values of the column. |

## Public Members

| name | description |
| --- | --- |
| [ReportColumnOptionsAttribute](ReportColumnOptionsAttribute/ReportColumnOptionsAttribute.md)(…) | Sets the options of the report column of a property, e.g. the kind of its values and its total, which [`ReportColumnConverter`](./ReportColumnConverter.md) copies to the [`ReportColumn`](./ReportColumn.md) it creates. |
| [Kind](ReportColumnOptionsAttribute/Kind.md) { get; } | The kind of the values of the column. |
| [Link](ReportColumnOptionsAttribute/Link.md) { get; set; } | The link of the values of the column, with the names of the properties of the row in braces, e.g. "~/Northwind/Customer#view/{CustomerID}". |
| [Tone](ReportColumnOptionsAttribute/Tone.md) { get; set; } | The name of the property of the row that holds the tone of the value, i.e. "ok", "warn", "danger", "info" or "muted", which shows the value as a badge. |
| [Total](ReportColumnOptionsAttribute/Total.md) { get; set; } | How the total of the column is computed. |

## See Also

* **Source:** *[ReportColumnOptionsAttribute.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/DataReport/ReportColumnOptionsAttribute.cs)*