# ReportCategoryAttribute constructor

Describes a report category, e.g. "Northwind/Sales", for a page that lists reports in groups. It is placed on an assembly, as a category has no type of its own.

```csharp
public ReportCategoryAttribute(string key)
```

| parameter | description |
| --- | --- |
| key | The key of the category, e.g. "Northwind/Sales". |

## Examples

[assembly: ReportCategory("Northwind/Sales", Description = "Revenue over time", IconClass = "fa fa-chart-bar", Order = 1)]

## See Also

* class [ReportCategoryAttribute](../ReportCategoryAttribute.md)