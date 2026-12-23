# SqlTypeNames.ToFieldType method

Returns the type of the field for a column, e.g. String for `varchar(50)`.

```csharp
public static string ToFieldType(string sqlTypeName, int size, out string? dataType)
```

| parameter | description |
| --- | --- |
| sqlTypeName | The type of the column, with or without its length. |
| size | The size of the column. |
| dataType | The type of the value when its name is not the one of the field type. |

## Return Value

The name of the field type without the Field suffix, which is Stream for an unknown type.

## See Also

* class [SqlTypeNames](../SqlTypeNames.md)