# QuickFilterAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that this property should have a quick filter on the grid.

```csharp
[AttributeUsage(AttributeTargets.All)]
public class QuickFilterAttribute : Attribute
```

| parameter | description |
| --- | --- |
| value | if set to `true` quick filter is enabled. |

## Public Members

| name | description |
| --- | --- |
| [QuickFilterAttribute](QuickFilterAttribute/QuickFilterAttribute.md)(…) | Indicates that this property should have a quick filter on the grid. |
| [CascadeFrom](QuickFilterAttribute/CascadeFrom.md) { get; set; } | Gets or sets the field from which the quick filter should cascade. Only applicable to quick filters that support cascade from selection. |
| [CheckList](QuickFilterAttribute/CheckList.md) { get; set; } | Gets or sets a value indicating whether this [`QuickFilterAttribute`](./QuickFilterAttribute.md) should use a checklist for multiple selections. Only applicable to quick filters that support multiple selection. When it is not set, the quick filter is a checklist when its editor is, so false makes the quick filter of a checklist editor a regular multiple one. See [`GetCheckList`](./QuickFilterAttribute/GetCheckList.md) to tell whether it is set, as an attribute property can not be nullable. |
| [CssClass](QuickFilterAttribute/CssClass.md) { get; set; } | Gets or sets the CSS class for generated quick filter div. |
| [Multiple](QuickFilterAttribute/Multiple.md) { get; set; } | Gets or sets a value indicating whether this [`QuickFilterAttribute`](./QuickFilterAttribute.md) allows multiple selections. Only applicable to quick filters that support multiple selection. When it is not set, the quick filter is multiple when its editor is, e.g. a lookup editor with its Multiple option, so false makes the quick filter of such an editor a single one. See [`GetMultiple`](./QuickFilterAttribute/GetMultiple.md) to tell whether it is set, as an attribute property can not be nullable. |
| [Pinned](QuickFilterAttribute/Pinned.md) { get; set; } | Gets or sets a value indicating whether the quick filter stays visible while the quick filter bar is collapsed behind its "Filters" button, which it is when it is narrow, e.g. on a phone. Use it for the one or two filters that are used most. |
| [Placeholder](QuickFilterAttribute/Placeholder.md) { get; set; } | Gets or sets the placeholder of the quick filter, which is shown in its editor when it has no value. It is only for the quick filter, so the placeholder of the property in a form, see [`PlaceholderAttribute`](./PlaceholderAttribute.md), is not changed. Like the one of [`PlaceholderAttribute`](./PlaceholderAttribute.md), it is a local text, whose key is the one of the property with a "_QuickFilter_Placeholder" suffix, e.g. "Db.Northwind.Order.ShipCity_QuickFilter_Placeholder" for a row field, or "Columns.Northwind.Order.ShipCity_QuickFilter_Placeholder" for a columns class, unless [`PlaceholderKey`](./QuickFilterAttribute/PlaceholderKey.md) gives one. An empty text shows no placeholder. |
| [PlaceholderKey](QuickFilterAttribute/PlaceholderKey.md) { get; set; } | Gets or sets the local text key of the placeholder of the quick filter, see [`Placeholder`](./QuickFilterAttribute/Placeholder.md), which is used instead of the one the property implies. When [`Placeholder`](./QuickFilterAttribute/Placeholder.md) is set too, it is the default text of the key. |
| [Range](QuickFilterAttribute/Range.md) { get; set; } | Gets or sets a value indicating whether the quick filter of a date property edits a range of dates, e.g. the orders of this month, instead of a single date, which matches an exact value, e.g. the orders of a day. Only applicable to properties that have a date quick filter, which edits a range when the value of this property is true, a single date when it is false, and the way the grid decides otherwise, e.g. an application can give a range editor to all of its date columns. See [`GetRange`](./QuickFilterAttribute/GetRange.md) to tell whether it is set, as an attribute property can not be nullable. |
| [Separator](QuickFilterAttribute/Separator.md) { get; set; } | Gets or sets a value indicating whether this [`QuickFilterAttribute`](./QuickFilterAttribute.md) should have a separator before others, e.g. wrap onto a new line. |
| [Value](QuickFilterAttribute/Value.md) { get; } | Gets a value indicating whether this [`QuickFilterAttribute`](./QuickFilterAttribute.md) is enabled. |
| [GetCheckList](QuickFilterAttribute/GetCheckList.md)() | Returns the value of [`CheckList`](./QuickFilterAttribute/CheckList.md), or null when it is not set, so that the editor decides. |
| [GetMultiple](QuickFilterAttribute/GetMultiple.md)() | Returns the value of [`Multiple`](./QuickFilterAttribute/Multiple.md), or null when it is not set, so that the editor decides. |
| [GetRange](QuickFilterAttribute/GetRange.md)() | Returns the value of [`Range`](./QuickFilterAttribute/Range.md), or null when it is not set, so that the grid decides. |

## Remarks

Initializes a new instance of the [`QuickFilterAttribute`](./QuickFilterAttribute.md) class. The options of the quick filter that this attribute has, e.g. [`Multiple`](./QuickFilterAttribute/Multiple.md), [`CheckList`](./QuickFilterAttribute/CheckList.md), [`CascadeFrom`](./QuickFilterAttribute/CascadeFrom.md) or [`Placeholder`](./QuickFilterAttribute/Placeholder.md), are the commonly used ones, and the others are set with [`QuickFilterOptionAttribute`](./QuickFilterOptionAttribute.md), which can also override the ones of this attribute, as it is applied after them, e.g. `[QuickFilter(Multiple = true), QuickFilterOption("multiple", false)]` makes a single filter.

## See Also

* class [QuickFilterOptionAttribute](./QuickFilterOptionAttribute.md)
* **Source:** *[QuickFilterAttribute.cs](https://github.com/serenity-is/Serenity/blob/8f92c00496de6527406662b10f8b9d9f0fd69982/src/core/ComponentModel/Columns/Filtering/QuickFilterAttribute.cs)*