# ReportRegistry.Report class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Metadata for a registered report.

```csharp
public class Report
```

## Public Members

| name | description |
| --- | --- |
| [Report](ReportRegistry.Report/Report.md)(…) | Initializes a new instance of the class. |
| [Category](ReportRegistry.Report/Category.md) { get; } | Gets the category. |
| [Description](ReportRegistry.Report/Description.md) { get; } | Gets the description of the report in the current language, from its DescriptionAttribute. |
| [IconClass](ReportRegistry.Report/IconClass.md) { get; } | Gets the icon class of the report, from its IconClassAttribute. |
| [Key](ReportRegistry.Report/Key.md) { get; } | Gets the report key. |
| [Order](ReportRegistry.Report/Order.md) { get; } | Gets the order of the report in its category, from its [`ReportAttribute`](./ReportAttribute.md). |
| [Permission](ReportRegistry.Report/Permission.md) { get; } | Gets the report permission, from the RequiredPermissionAttribute of the report or its base class. When it is null, all signed-in users can use the report. |
| [SchedulePermission](ReportRegistry.Report/SchedulePermission.md) { get; } | Gets the permission a user needs to schedule the report, from its [`ReportAttribute`](./ReportAttribute.md), or null if it has none of its own. |
| [Title](ReportRegistry.Report/Title.md) { get; } | Gets the report title in the current language. |
| [Type](ReportRegistry.Report/Type.md) { get; } | Gets the type of the report. |
| [Unlisted](ReportRegistry.Report/Unlisted.md) { get; } | Gets whether the report is left out of the lists of reports, from its [`ReportAttribute`](./ReportAttribute.md). It is still found by its key. |

## See Also

* class [ReportRegistry](./ReportRegistry.md)