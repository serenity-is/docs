# EntityQueryExtensions class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Extensions for objects implementing the [`IFilterableQuery`](./IFilterableQuery.md) interface.

```csharp
public static class EntityQueryExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [SelectForeignFields](EntityQueryExtensions/SelectForeignFields.md)(…) | Adds foreign / calculated table fields in a row to the select list of a query. |
| static [SelectNonTableFields](EntityQueryExtensions/SelectNonTableFields.md)(…) | Adds foreign / calculated table fields in a row to the select list of a query. |
| static [SelectTableFields](EntityQueryExtensions/SelectTableFields.md)(…) | Adds actual table fields in a row to the select list of a query. (2 methods) |
| static [Set&lt;T&gt;](EntityQueryExtensions/Set.md)(…) | Sets all field values in a row with auto named parameters (field name prefixed with '@'). (2 methods) |
| static [WhereEqual&lt;T&gt;](EntityQueryExtensions/WhereEqual.md)(…) | Adds all field values in a row to the where clause with equality operator and auto named parameters (field name prefixed with '@'). An assigned field with a null value matches no record, use the overload with emitIsNull to find the records without a value. (2 methods) |

## See Also

* **Source:** *[EntityQueryExtensions.cs](https://github.com/serenity-is/Serenity/blob/c8e27f7409328b37fd3b0b39bd35691b1bad6a04/src/services/Entity/Extensions/EntityQueryExtensions.cs)*