# StructuredChartType enumeration
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

The type of a [`StructuredChart`](./StructuredChart.md).

```csharp
public enum StructuredChartType
```

## Values

| name | value | description |
| --- | --- | --- |
| Columns | `0` | Vertical bars for each label, e.g. a period, with a bar for each series side by side. |
| Bars | `1` | Horizontal bars for each label, e.g. a ranking. |
| Line | `2` | A line for each series, e.g. a trend. |
| Donut | `3` | The share of each label in the total of the first series. |
| Map | `4` | A tile map whose labels are country or state codes. |
| Segments | `5` | A single bar with a segment for each label, e.g. for age brackets. |

## See Also

* **Source:** *[StructuredChartType.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/Reporting/Structured/StructuredChartType.cs)*