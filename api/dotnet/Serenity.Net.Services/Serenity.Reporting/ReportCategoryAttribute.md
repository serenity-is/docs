# ReportCategoryAttribute class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Describes a report category, e.g. "Northwind/Sales", for a page that lists reports in groups. It is placed on an assembly, as a category has no type of its own.

```csharp
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public class ReportCategoryAttribute : Attribute
```

| parameter | description |
| --- | --- |
| key | The key of the category, e.g. "Northwind/Sales". |

## Public Members

| name | description |
| --- | --- |
| [ReportCategoryAttribute](ReportCategoryAttribute/ReportCategoryAttribute.md)(…) | Describes a report category, e.g. "Northwind/Sales", for a page that lists reports in groups. It is placed on an assembly, as a category has no type of its own. |
| [Description](ReportCategoryAttribute/Description.md) { get; set; } | A short description of the category. A "Report.Category.{Key}.Description" text overrides it. |
| [IconClass](ReportCategoryAttribute/IconClass.md) { get; set; } | The icon class of the category, which is also the icon of its reports that have none. |
| [Key](ReportCategoryAttribute/Key.md) { get; } | The key of the category. |
| [Order](ReportCategoryAttribute/Order.md) { get; set; } | The order of the category among its siblings. |
| [Title](ReportCategoryAttribute/Title.md) { get; set; } | The title of the category, if it is not the last part of its key. A "Report.Category.{Key}" text, with dots in place of the slashes of its key, overrides it. |

## Examples

[assembly: ReportCategory("Northwind/Sales", Description = "Revenue over time", IconClass = "fa fa-chart-bar", Order = 1)]

## See Also

* **Source:** *[ReportCategoryAttribute.cs](https://github.com/serenity-is/Serenity/blob/a866a39f743ce5ea53af93438356f4c55337001b/src/services/Reporting/Registry/ReportCategoryAttribute.cs)*