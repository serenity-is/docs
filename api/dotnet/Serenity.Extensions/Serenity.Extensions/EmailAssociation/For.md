# EmailAssociation.For&lt;TRow&gt; method

An association with the record of a row type with the ID.

```csharp
public static EmailAssociation For<TRow>(object id)
    where TRow : class, IRow, new()
```

| parameter | description |
| --- | --- |
| TRow | The row type. |
| id | The ID of the record. |

## See Also

* interface [IRow](../../../Serenity.Net.Services/Serenity.Data/IRow.md)
* record [EmailAssociation](../EmailAssociation.md)