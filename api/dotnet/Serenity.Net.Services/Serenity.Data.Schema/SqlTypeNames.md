# SqlTypeNames class
**namespace:** *[Serenity.Data.Schema](../README.md#serenity.data.schema-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Finds the field types for the type names that the schema providers give.

```csharp
public static class SqlTypeNames
```

## Public Members

| name | description |
| --- | --- |
| static [IsRowVersion](SqlTypeNames/IsRowVersion.md)(…) | Returns whether the type is the row version of SQL Server. Its provider doesn't use the older name of it, which is timestamp, as that is a date in the other databases. |
| static [ToFieldType](SqlTypeNames/ToFieldType.md)(…) | Returns the type of the field for a column, e.g. String for `varchar(50)`. |
| static [ToText](SqlTypeNames/ToText.md)(…) | Gets the expression that reads a column as text, when its values can't be read, sorted or compared as they are, e.g. the ones of a `geography` column of SQL Server, which need another assembly, or an `xml` one. |

## See Also

* **Source:** *[SqlTypeNames.cs](https://github.com/serenity-is/Serenity/blob/4afbcf70fd221c23f466a52f1ee9e16cd1c4245c/src/services/Data/Schema/SqlTypeNames.cs)*