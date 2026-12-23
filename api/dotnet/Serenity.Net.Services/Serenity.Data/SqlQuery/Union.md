# SqlQuery.Union method

Adds a union to query with the specified union type.

```csharp
public SqlQuery Union(SqlUnionType unionType = SqlUnionType.Union)
```

| parameter | description |
| --- | --- |
| unionType | Type of the union. |

## Return Value

The query itself.

## Remarks

This saves the current SELECT as one leg of the UNION and starts a new SELECT leg. [`Skip`](./Skip.md), [`Take`](./Take.md) and [`OrderBy`](./OrderBy.md) of a leg that is followed by another one apply to that leg. After the last leg, the order applies to the combined result, and so does paging in databases that write it at the end of the statement, e.g. with LIMIT or OFFSET. A TOP only applies to the last leg. [`CountRecords`](./CountRecords.md) counts the last leg. To page or count the complete UNION in every database, use it as a subquery in a parent query and set those options on the parent query.

## See Also

* enum [SqlUnionType](../SqlUnionType.md)
* class [SqlQuery](../SqlQuery.md)