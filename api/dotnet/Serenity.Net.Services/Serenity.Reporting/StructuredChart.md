# StructuredChart class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A chart of a [`StructuredReportResult`](./StructuredReportResult.md), which describes what to show and leaves how to draw it to the client.

```csharp
public class StructuredChart
```

## Public Members

| name | description |
| --- | --- |
| [StructuredChart](StructuredChart/StructuredChart.md)() | The default constructor. |
| [Kind](StructuredChart/Kind.md) { get; set; } | The kind of the values, e.g. money, which is used to format them. |
| [Labels](StructuredChart/Labels.md) { get; set; } | The labels of the chart, e.g. its periods, names, or country codes for a map. |
| [Series](StructuredChart/Series.md) { get; set; } | The series of the chart, each with a value for each label. |
| [Subtitle](StructuredChart/Subtitle.md) { get; set; } | A short line under the title. |
| [Title](StructuredChart/Title.md) { get; set; } | The title of the chart. |
| [Type](StructuredChart/Type.md) { get; set; } | The type of the chart. |

## See Also

* **Source:** *[StructuredChart.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/Structured/StructuredChart.cs)*