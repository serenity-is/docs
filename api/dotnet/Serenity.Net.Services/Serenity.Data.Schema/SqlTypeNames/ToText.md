# SqlTypeNames.ToText method

Gets the expression that reads a column as text, when its values can't be read, sorted or compared as they are, e.g. the ones of a `geography` column of SQL Server, which need another assembly, or an `xml` one.

```csharp
public static string? ToText(string expression, string? sqlTypeName, ISqlDialect dialect)
```

| parameter | description |
| --- | --- |
| expression | The expression of the column, e.g. its quoted name with an alias. |
| sqlTypeName | The type of the column, as the schema provider gives it. |
| dialect | The dialect. |

## Return Value

The expression, or null when the column can be read as it is.

## See Also

* interface [ISqlDialect](../../Serenity.Data/ISqlDialect.md)
* class [SqlTypeNames](../SqlTypeNames.md)