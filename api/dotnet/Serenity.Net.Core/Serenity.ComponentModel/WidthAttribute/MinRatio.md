# WidthAttribute.MinRatio property

Gets or sets the ratio of its width that the column shrinks to at most while the columns are fit to the width of the grid, e.g. 0.6 for 60%, or 1 to never shrink. It is the ratio of the width that is set here, also when the column is auto sized, or of its current width when the width here is 0. It replaces the limit of the grid for this column, and the default of 0 leaves it. Users can still make the column narrower. If [`Min`](./Min.md) is also set, the larger one is used.

```csharp
public double MinRatio { get; set; }
```

## See Also

* class [WidthAttribute](../WidthAttribute.md)