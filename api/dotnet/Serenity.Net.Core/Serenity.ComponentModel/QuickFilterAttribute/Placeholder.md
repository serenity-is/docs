# QuickFilterAttribute.Placeholder property

Gets or sets the placeholder of the quick filter, which is shown in its editor when it has no value. It is only for the quick filter, so the placeholder of the property in a form, see [`PlaceholderAttribute`](../PlaceholderAttribute.md), is not changed. Like the one of [`PlaceholderAttribute`](../PlaceholderAttribute.md), it is a local text, whose key is the one of the property with a "_QuickFilter_Placeholder" suffix, e.g. "Db.Northwind.Order.ShipCity_QuickFilter_Placeholder" for a row field, or "Columns.Northwind.Order.ShipCity_QuickFilter_Placeholder" for a columns class, unless [`PlaceholderKey`](./PlaceholderKey.md) gives one. An empty text shows no placeholder.

```csharp
public string? Placeholder { get; set; }
```

## Property Value

The placeholder text to display in the quick filter input.

## See Also

* class [QuickFilterAttribute](../QuickFilterAttribute.md)