# EditLinkAttribute.Quiet property

Gets or sets whether the edit link is a quiet one, which looks like the text of its cell until the row is hovered or the link has the focus, and opens the record all the same. True makes it quiet, e.g. for a column whose link repeats another one of the row, and false a full link, whatever the grid decides for the others. When it is not set, the grid decides: with the "primary" edit links of the grid, only the first visible link to the record of the row is a full link. See [`GetQuiet`](./GetQuiet.md) to tell whether it is set, as an attribute property can not be nullable.

```csharp
public bool Quiet { get; set; }
```

## See Also

* class [EditLinkAttribute](../EditLinkAttribute.md)