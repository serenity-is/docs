# RecordViewTypeAttribute.IdField property

Gets or sets the property that has the id of the record the view shows, e.g. "CustomerID" for a "CustomerCompanyName" property. It is determined from the join of the property when not set, as it is for the [`IdField`](../EditLinkAttribute/IdField.md).

```csharp
public string? IdField { get; set; }
```

## See Also

* class [RecordViewTypeAttribute](../RecordViewTypeAttribute.md)