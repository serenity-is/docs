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

## See Also

* **Source:** *[SqlTypeNames.cs](https://github.com/serenity-is/Serenity/blob/046dd4f8d15b5661f5d20ce3c33872e20b554fb8/src/services/Data/Schema/SqlTypeNames.cs)*