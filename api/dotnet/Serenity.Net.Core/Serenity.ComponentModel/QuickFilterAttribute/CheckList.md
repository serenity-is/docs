# QuickFilterAttribute.CheckList property

Gets or sets a value indicating whether this [`QuickFilterAttribute`](../QuickFilterAttribute.md) should use a checklist for multiple selections. Only applicable to quick filters that support multiple selection. When it is not set, the quick filter is a checklist when its editor is, so false makes the quick filter of a checklist editor a regular multiple one. See [`GetCheckList`](./GetCheckList.md) to tell whether it is set, as an attribute property can not be nullable.

```csharp
public bool CheckList { get; set; }
```

## Property Value

`true` if checklist is enabled; otherwise, `false`.

## See Also

* class [QuickFilterAttribute](../QuickFilterAttribute.md)