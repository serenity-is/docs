# ISqlDialect.ServerVersion property

Gets the version of the database server, or null when it is not known, e.g. when the connection settings don't set one. Some capabilities depend on it, e.g. [`CanUseRowNumber`](./CanUseRowNumber.md) of MySQL, which is true only from 8.0. Dialects that take a version override this and [`WithServerVersion`](./WithServerVersion.md).

```csharp
public Version? ServerVersion { get; }
```

## See Also

* interface [ISqlDialect](../ISqlDialect.md)