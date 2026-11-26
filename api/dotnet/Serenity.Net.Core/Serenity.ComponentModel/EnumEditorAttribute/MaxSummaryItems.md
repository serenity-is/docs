# EnumEditorAttribute.MaxSummaryItems property

How many of the selected members the summary of a checklist, see [`CheckList`](./CheckList.md), names before it counts the rest, see [`MaxSummaryItems`](../LookupEditorBaseAttribute/MaxSummaryItems.md), of which [`SummaryCountOnly`](./SummaryCountOnly.md) names none and shows only how many are selected, and [`SummaryNamesAll`](./SummaryNamesAll.md) names them all, which is what ComboboxEditor.defaults.maxSummaryItems, that the editor uses when it is not set, is by default. The other negative values are reserved for summaries to come.

```csharp
public int MaxSummaryItems { get; set; }
```

## See Also

* class [EnumEditorAttribute](../EnumEditorAttribute.md)