# ReportAttribute class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Marks a class as a report.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class ReportAttribute : Attribute
```

| parameter | description |
| --- | --- |
| reportKey | The report key. If not passed it is calculated from the class name. |

## Public Members

| name | description |
| --- | --- |
| [ReportAttribute](ReportAttribute/ReportAttribute.md)(…) | Marks a class as a report. |
| [Order](ReportAttribute/Order.md) { get; set; } | Gets or sets the order of the report in its category, for a page that lists reports in groups. |
| [ReportKey](ReportAttribute/ReportKey.md) { get; } | Gets the report key. |
| [Unlisted](ReportAttribute/Unlisted.md) { get; set; } | Gets or sets whether the report is left out of the lists of reports, e.g. of a reports page, as it is run from somewhere else, such as the minutes of a meeting from the page of the meeting. It still runs by its key. |

## Remarks

Initializes a new instance of the attribute.

## See Also

* **Source:** *[ReportAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4b50d73a1eab57e48ddca5bd05681a1a5bf7774/src/services/Reporting/ReportAttribute.cs)*