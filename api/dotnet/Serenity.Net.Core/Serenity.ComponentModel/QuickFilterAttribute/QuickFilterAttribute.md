# QuickFilterAttribute constructor

Indicates that this property should have a quick filter on the grid.

```csharp
public QuickFilterAttribute(bool value = true)
```

| parameter | description |
| --- | --- |
| value | if set to `true` quick filter is enabled. |

## Remarks

Initializes a new instance of the [`QuickFilterAttribute`](../QuickFilterAttribute.md) class. The options of the quick filter that this attribute has, e.g. [`Multiple`](./Multiple.md), [`CheckList`](./CheckList.md), [`CascadeFrom`](./CascadeFrom.md) or [`Placeholder`](./Placeholder.md), are the commonly used ones, and the others are set with [`QuickFilterOptionAttribute`](../QuickFilterOptionAttribute.md), which can also override the ones of this attribute, as it is applied after them, e.g. `[QuickFilter(Multiple = true), QuickFilterOption("multiple", false)]` makes a single filter.

## See Also

* class [QuickFilterOptionAttribute](../QuickFilterOptionAttribute.md)
* class [QuickFilterAttribute](../QuickFilterAttribute.md)