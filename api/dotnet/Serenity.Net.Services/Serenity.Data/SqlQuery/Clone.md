# SqlQuery.Clone method

Creates a clone of the query.

```csharp
public SqlQuery Clone()
```

## Return Value

A cloned query.

## Remarks

Clones states like TrackAssignments, AssignedFields etc, creates a copy of Params dictionary. The key of [`PageByKey`](./PageByKey.md) is not copied, as a clone is usually for something else, e.g. a total.

## See Also

* class [SqlQuery](../SqlQuery.md)