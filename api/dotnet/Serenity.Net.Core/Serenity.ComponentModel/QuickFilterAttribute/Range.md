# QuickFilterAttribute.Range property

Gets or sets a value indicating whether the quick filter of a date property edits a range of dates, e.g. the orders of this month, instead of a single date, which matches an exact value, e.g. the orders of a day. Only applicable to properties that have a date quick filter, which edits a range when the value of this property is true, a single date when it is false, and the way the grid decides otherwise, e.g. an application can give a range editor to all of its date columns. See [`GetRange`](./GetRange.md) to tell whether it is set, as an attribute property can not be nullable.

```csharp
public bool Range { get; set; }
```

## Property Value

`true` if the quick filter edits a range; `false` if it edits a single date.

## See Also

* class [QuickFilterAttribute](../QuickFilterAttribute.md)