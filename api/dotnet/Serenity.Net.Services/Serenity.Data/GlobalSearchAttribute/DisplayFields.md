# GlobalSearchAttribute.DisplayFields property

Gets or sets the property names of a few fields that are shown under the name of a record, to tell it from the others, e.g. nameof(CustomerCompanyName) and nameof(OrderDate). They are only shown: the records are searched by the fields with [`QuickSearchAttribute`](../../Serenity.Data.Mapping/QuickSearchAttribute.md). Up to two of those are shown if none is given.

```csharp
public string[] DisplayFields { get; set; }
```

## See Also

* class [GlobalSearchAttribute](../GlobalSearchAttribute.md)