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

## Remarks

Initializes a new instance of the attribute.

## See Also

* **Source:** *[ReportAttribute.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/ReportAttribute.cs)*