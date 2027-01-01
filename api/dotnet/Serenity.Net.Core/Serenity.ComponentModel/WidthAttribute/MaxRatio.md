# WidthAttribute.MaxRatio property

Gets or sets the ratio of its width that the column grows to at most while the columns are fit to the width of the grid, e.g. 2 for twice its width, or 1 to never grow. It is the ratio of the width that is set here, also when the column is auto sized, or of its current width when the width here is 0. It replaces the limit of the grid for this column, and the default of 0 leaves it. Users can still make the column wider. If [`Max`](./Max.md) is also set, the smaller one is used.

```csharp
public double MaxRatio { get; set; }
```

## See Also

* class [WidthAttribute](../WidthAttribute.md)