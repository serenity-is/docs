# ServiceQueryHelper.GetNotDeletedCriteria method (1 of 2)

Gets not deleted criteria for a row type, e.g. for rows that support soft delete.

```csharp
public static BaseCriteria? GetNotDeletedCriteria(IRow row)
```

| parameter | description |
| --- | --- |
| row | Row instance |

## See Also

* class [BaseCriteria](../../Serenity.Data/BaseCriteria.md)
* interface [IRow](../../Serenity.Data/IRow.md)
* class [ServiceQueryHelper](../ServiceQueryHelper.md)

---

# ServiceQueryHelper.GetNotDeletedCriteria method (2 of 2)

Gets not deleted criteria for a row type, e.g. for rows that support soft delete.

```csharp
public static BaseCriteria? GetNotDeletedCriteria(IRow row, Alias? alias)
```

| parameter | description |
| --- | --- |
| row | Row instance |
| alias | The alias of the table of the row in the query. The default is the one of the fields (T0). |

## See Also

* class [BaseCriteria](../../Serenity.Data/BaseCriteria.md)
* interface [IRow](../../Serenity.Data/IRow.md)
* class [Alias](../../Serenity.Data/Alias.md)
* class [ServiceQueryHelper](../ServiceQueryHelper.md)