# ServiceLookupEditorBaseAttribute.SelectAll property

Whether a checklist, see [`CheckList`](./CheckList.md), has an item that selects all the results that are shown, or clears them when they are all selected. Default is true. Its text tells which: "Select all", "Select all matching" when something is typed, or "Select shown" when there are more results than the ones loaded, e.g. of an asynchronous lookup, whose results come in pages.

```csharp
public bool SelectAll { get; set; }
```

## See Also

* class [ServiceLookupEditorBaseAttribute](../ServiceLookupEditorBaseAttribute.md)