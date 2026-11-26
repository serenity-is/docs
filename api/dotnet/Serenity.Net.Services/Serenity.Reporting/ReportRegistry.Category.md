# ReportRegistry.Category class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Model for a report category.

```csharp
public class Category
```

| parameter | description |
| --- | --- |
| key | Category key |
| title | Category title |

## Public Members

| name | description |
| --- | --- |
| [Category](ReportRegistry.Category/Category.md)(…) | Model for a report category. |
| [Description](ReportRegistry.Category/Description.md) { get; set; } | Gets the description of the category, from its [`ReportCategoryAttribute`](./ReportCategoryAttribute.md). |
| [IconClass](ReportRegistry.Category/IconClass.md) { get; set; } | Gets the icon class of the category, from its [`ReportCategoryAttribute`](./ReportCategoryAttribute.md). |
| [Key](ReportRegistry.Category/Key.md) { get; } | Gets the key for the category. |
| [Order](ReportRegistry.Category/Order.md) { get; set; } | Gets the order of the category among its siblings, from its [`ReportCategoryAttribute`](./ReportCategoryAttribute.md). |
| [Title](ReportRegistry.Category/Title.md) { get; } | Gets the category title. |

## Remarks

Initializes a new instance of the class.

## See Also

* class [ReportRegistry](./ReportRegistry.md)