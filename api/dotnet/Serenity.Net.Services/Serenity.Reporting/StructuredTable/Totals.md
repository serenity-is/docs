# StructuredTable.Totals property

The totals of the columns by their names, which are used instead of the ones [`Total`](../ReportColumn/Total.md) computes, e.g. for a column whose total is a ratio of the totals of two others, like an average order value.

```csharp
public Dictionary<string, object?>? Totals { get; set; }
```

## See Also

* class [StructuredTable](../StructuredTable.md)