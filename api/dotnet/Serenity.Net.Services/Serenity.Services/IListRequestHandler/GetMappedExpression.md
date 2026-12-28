# IListRequestHandler.GetMappedExpression method

Gets the expression that the behaviors of the handler use for a field in place of its own, see [`IListMapFieldExpressionBehavior`](../IListMapFieldExpressionBehavior.md), e.g. its translation. A behavior that adds the field to a query itself needs to use it, so that it sees the same values as the list.

```csharp
public string? GetMappedExpression(IField field, SqlQuery query)
```

| parameter | description |
| --- | --- |
| field | Field |
| query | The query to use the expression in |

## Return Value

The expression, or null for the one of the field

## See Also

* interface [IField](../../Serenity.Data/IField.md)
* class [SqlQuery](../../Serenity.Data/SqlQuery.md)
* interface [IListRequestHandler](../IListRequestHandler.md)