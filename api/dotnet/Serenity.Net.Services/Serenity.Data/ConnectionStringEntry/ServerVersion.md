# ConnectionStringEntry.ServerVersion property

Gets or sets the version of the database server, e.g. "8.0" for MySQL 8, which some capabilities of the dialect depend on, e.g. [`CanUseRowNumber`](../ISqlDialect/CanUseRowNumber.md), or "auto" to read it from the server when a connection is opened for the first time, once for the connection key. Default is null, an unknown version.

```csharp
public string? ServerVersion { get; set; }
```

## See Also

* class [ConnectionStringEntry](../ConnectionStringEntry.md)