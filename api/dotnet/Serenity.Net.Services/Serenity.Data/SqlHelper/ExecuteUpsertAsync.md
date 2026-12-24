# SqlHelper.ExecuteUpsertAsync method

Executes an UPSERT (insert or update) query on the connection asynchronously and returns the number of affected rows. The key fields are used to determine whether an existing record is updated or a new record is inserted.

```csharp
public static Task<int> ExecuteUpsertAsync(this SqlInsert query, IDbConnection connection, 
    IEnumerable<string> keyFields, ExpectedRows expectedRows = ExpectedRows.Ignore, 
    IReadOnlyDictionary<string, object?>? parameters = null, ILogger? logger = null, 
    CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| query | The insert query. |
| connection | The connection. |
| keyFields | List of key fields (e.g. primary key columns) used to match an existing record. |
| expectedRows | The expected rows. Used to validate the expected number of affected rows. |
| parameters | Values that override the query's parameters for this execution. |
| logger | The logger. |
| cancellationToken | The cancellation token. |

## Return Value

A task that represents the asynchronous operation. The task result contains the number of affected rows.

## Remarks

A native dialect-specific upsert is used when supported. Otherwise, and for a null key in PostgreSQL, SQLite and MySQL whose unique indexes ignore nulls, this method falls back to separate UPDATE and INSERT statements. That compatibility fallback is not atomic, so concurrent calls can race; there is no generic way to make this fallback atomic across dialects. Prefer a dialect with native upsert support when atomicity is required. The fallback reports one affected row for a successful logical upsert, and uses that value when checking *expectedRows*. Key matching is null-safe, so a null key value matches another null key value. When several records of these databases have the null key, an exception is thrown and none of them is changed. In MySQL the statement fails when another record has the same value in a different unique index.

## See Also

* class [SqlInsert](../SqlInsert.md)
* enum [ExpectedRows](../ExpectedRows.md)
* class [SqlHelper](../SqlHelper.md)