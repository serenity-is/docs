# QuickFilterAttribute.Multiple property

Gets or sets a value indicating whether this [`QuickFilterAttribute`](../QuickFilterAttribute.md) allows multiple selections. Only applicable to quick filters that support multiple selection. When it is not set, the quick filter is multiple when its editor is, e.g. a lookup editor with its Multiple option, so false makes the quick filter of such an editor a single one. See [`GetMultiple`](./GetMultiple.md) to tell whether it is set, as an attribute property can not be nullable.

```csharp
public bool Multiple { get; set; }
```

## Property Value

`true` if multiple selections are allowed; otherwise, `false`.

## See Also

* class [QuickFilterAttribute](../QuickFilterAttribute.md)