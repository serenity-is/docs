# IReportRegistry.GetCategory method

Gets a category with its title, and its description, icon and order from its [`ReportCategoryAttribute`](../ReportCategoryAttribute.md), if any.

```csharp
public Category GetCategory(string categoryKey)
```

| parameter | description |
| --- | --- |
| categoryKey | The category key, e.g. "Northwind/Sales". |

## See Also

* class [Category](../ReportRegistry.Category.md)
* interface [IReportRegistry](../IReportRegistry.md)