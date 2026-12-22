# DefaultSqlConnections.DetectServerVersionOnOpen method

Reads the version of the server when the connection is opened, for a connection key whose ServerVersion setting is "auto". It is read once for the key, as the provider gives it after opening without a query, and the connection and the later ones of the key get the dialect for that version. Queries that the connection made before it was opened use the dialect without a version.

```csharp
protected virtual void DetectServerVersionOnOpen(IDbConnection connection, 
    ConnectionStringInfo info)
```

| parameter | description |
| --- | --- |
| connection | The new connection. |
| info | The connection string of its key. |

## See Also

* class [ConnectionStringInfo](../ConnectionStringInfo.md)
* class [DefaultSqlConnections](../DefaultSqlConnections.md)