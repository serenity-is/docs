# ValueCriteria.RawValue property

Gets the value as it was in the source, which is the same as [`Value`](./Value.md) except for a criteria read from JSON: a string that looks like a date is a DateTime in [`Value`](./Value.md), and still the original string here. Use this one to compare with a text column.

```csharp
public object? RawValue { get; set; }
```

## See Also

* class [ValueCriteria](../ValueCriteria.md)