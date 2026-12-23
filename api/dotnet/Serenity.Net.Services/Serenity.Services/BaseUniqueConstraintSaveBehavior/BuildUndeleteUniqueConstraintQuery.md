# BaseUniqueConstraintSaveBehavior.BuildUndeleteUniqueConstraintQuery method

Builds the query that is used to check the unique constraint before an undelete. If a derived class overrides [`BuildUniqueConstraintQuery`](./BuildUniqueConstraintQuery.md), e.g. to apply tenant scoping, it should override this too.

```csharp
protected virtual SqlQuery BuildUndeleteUniqueConstraintQuery(IUndeleteRequestHandler handler, 
    IEnumerable<Field> fields, BaseCriteria? groupCriteria)
```

| parameter | description |
| --- | --- |
| handler | The undelete request handler |
| fields | The list of unique constraint fields |
| groupCriteria | The criteria for the records to check |

## Return Value

The query to run.

## See Also

* class [SqlQuery](../../Serenity.Data/SqlQuery.md)
* interface [IUndeleteRequestHandler](../IUndeleteRequestHandler.md)
* class [Field](../../Serenity.Data/Field.md)
* class [BaseCriteria](../../Serenity.Data/BaseCriteria.md)
* class [BaseUniqueConstraintSaveBehavior](../BaseUniqueConstraintSaveBehavior.md)