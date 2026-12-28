# ListRequestHandlerBase&lt;TRow,TListRequest,TListResponse&gt;.ApplyPageByKey method

Lets the query read the keys of the page before the columns of its records, see [`PageByKey`](../../Serenity.Data/SqlQuery/PageByKey.md). It is called just before the query is executed. Override it and do nothing if the query of the handler can have the same ID more than once.

```csharp
protected virtual void ApplyPageByKey(SqlQuery query)
```

| parameter | description |
| --- | --- |
| query | Query |

## See Also

* class [SqlQuery](../../Serenity.Data/SqlQuery.md)
* class [ListRequestHandlerBase&lt;TRow,TListRequest,TListResponse&gt;](../ListRequestHandlerBase-3.md)