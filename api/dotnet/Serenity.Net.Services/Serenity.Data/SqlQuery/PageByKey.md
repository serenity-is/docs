# SqlQuery.PageByKey method

Sets the expression of a unique key, so that a page of the query may be read in two steps in the same statement: the keys of the page first, and the columns of only the records with these keys after. Otherwise some databases read the joined tables also for all the records that are skipped or sorted.

```csharp
public SqlQuery PageByKey(string? keyExpression)
```

| parameter | description |
| --- | --- |
| keyExpression | The expression, e.g. `T0.[OrderID]`, which must have a different value in each record of the query, or null to turn it off. |

## Return Value

The query itself.

## Remarks

The result is the same. The query is written as usual when it can't be split, e.g. when it has no [`Take`](./Take.md), it is distinct, grouped or a union, it has a join or a table that is not declared by the row it is from, or a window function, and in the databases where it isn't known to be faster. It is not copied by [`Clone`](./Clone.md).

## See Also

* class [SqlQuery](../SqlQuery.md)