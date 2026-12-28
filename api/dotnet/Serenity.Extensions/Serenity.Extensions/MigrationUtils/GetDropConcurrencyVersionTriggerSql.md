# MigrationUtils.GetDropConcurrencyVersionTriggerSql method

Generates the SQL statements that drop the concurrency version trigger for the given database type.

```csharp
public static string GetDropConcurrencyVersionTriggerSql(string serverType, string table, 
    string column, string? schema)
```

| parameter | description |
| --- | --- |
| serverType | The server type, e.g. SqlServer, Postgres, MySql, Oracle, Firebird or Sqlite. |
| table | The table name. |
| column | The version column name. |
| schema | The schema of the table, or null for the default one. |

## Remarks

An older version may have given the trigger of a table with a long name the name that the one of another table has too. It is only dropped when it is of this table, which the statements can't tell in MySQL and SQLite, so they leave it, while [`DropConcurrencyVersionTrigger`](./DropConcurrencyVersionTrigger.md) looks for it.

## See Also

* class [MigrationUtils](../MigrationUtils.md)