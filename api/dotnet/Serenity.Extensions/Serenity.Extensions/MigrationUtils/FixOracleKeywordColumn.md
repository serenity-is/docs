# MigrationUtils.FixOracleKeywordColumn method

Renames an Oracle column to its name in capital letters, if it was created with its name as it is. That happens for a name that is a keyword there, e.g. `Date`, as it is quoted, while the queries always use capital letters. It does nothing for other databases, or when there is no such column.

```csharp
public static void FixOracleKeywordColumn(this MigrationBase migration, string table, string column)
```

| parameter | description |
| --- | --- |
| migration | The migration reference. |
| table | The table name. |
| column | The column name, as it was created. |

## See Also

* class [MigrationUtils](../MigrationUtils.md)