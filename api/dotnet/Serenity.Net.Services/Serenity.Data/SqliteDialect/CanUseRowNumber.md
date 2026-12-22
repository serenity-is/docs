# SqliteDialect.CanUseRowNumber property

True when the [`ServerVersion`](./ServerVersion.md) is known and has ROW_NUMBER() and the other window functions, from SQLite 3.25. The paging of queries doesn't use it, as OFFSET or SKIP come first.

```csharp
public virtual bool CanUseRowNumber { get; }
```

## See Also

* class [SqliteDialect](../SqliteDialect.md)