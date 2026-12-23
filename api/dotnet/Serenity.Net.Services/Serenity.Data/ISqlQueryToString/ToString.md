# ISqlQueryToString.ToString method

Converts the query to string.

```csharp
public string ToString(ISqlQuery sqlQuery, out string? countQuery)
```

| parameter | description |
| --- | --- |
| sqlQuery | The SQL query to convert. |
| countQuery | The query that returns the number of records, if [`CountRecords`](../ISqlQuery/CountRecords.md) is true, otherwise null. It is a query of its own, so don't add it to the returned text, also when the dialect has [`MultipleResultsets`](../ISqlDialect/MultipleResultsets.md). |

## Return Value

The string representation of the query, without the count query.

## See Also

* interface [ISqlQuery](../ISqlQuery.md)
* interface [ISqlQueryToString](../ISqlQueryToString.md)