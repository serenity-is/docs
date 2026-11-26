# ServiceLookupEditorBaseAttribute.MaxSummaryItems property

How many of the selected items the summary of a checklist, see [`CheckList`](./CheckList.md), names before it counts the rest, e.g. 3 for "A, B, C +2". [`SummaryCountOnly`](./SummaryCountOnly.md) names none of them, and shows how many are selected, e.g. "4 selected", and [`SummaryNamesAll`](./SummaryNamesAll.md) names them all, and shows how many are selected at the end, e.g. "A, B, C, D (4)", of which the styles cut what does not fit. When it is not set, the editor uses ComboboxEditor.defaults.maxSummaryItems, which is [`SummaryNamesAll`](./SummaryNamesAll.md) unless the application changes it. The other negative values are reserved for summaries to come.

```csharp
public int MaxSummaryItems { get; set; }
```

## See Also

* class [ServiceLookupEditorBaseAttribute](../ServiceLookupEditorBaseAttribute.md)