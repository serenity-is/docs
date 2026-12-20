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
| [SchedulePermission](ReportAttribute/SchedulePermission.md) { get; set; } | Gets or sets the permission a user needs to schedule the report, e.g. to be sent by email, where the application has such a feature, like the scheduled reports of StartSharp. It is besides the permission to run the report, and the general one to schedule reports. Null, the default, means that no other permission is needed. |
| [Unlisted](ReportAttribute/Unlisted.md) { get; set; } | Gets or sets whether the report is left out of the lists of reports, e.g. of a reports page, as it is run from somewhere else, such as the minutes of a meeting from the page of the meeting. It still runs by its key. |

## Remarks

Initializes a new instance of the attribute.

## See Also

* **Source:** *[ReportAttribute.cs](https://github.com/serenity-is/Serenity/blob/ba13548a7c431b698d59706b48b60feeb1caea72/src/services/Reporting/ReportAttribute.cs)*