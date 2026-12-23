# SqlTypeNames.IsRowVersion method

Returns whether the type is the row version of SQL Server. Its provider doesn't use the older name of it, which is timestamp, as that is a date in the other databases.

```csharp
public static bool IsRowVersion(string? sqlTypeName)
```

| parameter | description |
| --- | --- |
| sqlTypeName | The type of the column. |

## See Also

* class [SqlTypeNames](../SqlTypeNames.md)