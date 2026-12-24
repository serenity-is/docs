# DistinctValuesScript&lt;TRow&gt; class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

A dynamic script type for distinct values of a field.

```csharp
public class DistinctValuesScript<TRow> : LookupScript
    where TRow : class, IRow, new()
```

| parameter | description |
| --- | --- |
| TRow | The row type. |

## Public Members

| name | description |
| --- | --- |
| [DistinctValuesScript](DistinctValuesScript-1/DistinctValuesScript.md)(…) | Initializes a new instance of the [`DistinctValuesScript`](./DistinctValuesScript-1.md) class. |
| override [GetScript](DistinctValuesScript-1/GetScript.md)() |  |
| override [HasPermission](DistinctValuesScript-1/HasPermission.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| virtual [ApplyOrder](DistinctValuesScript-1/ApplyOrder.md)(…) | Applies the sort order to the query. |
| override [GetItems](DistinctValuesScript-1/GetItems.md)() |  |
| virtual [PrepareQuery](DistinctValuesScript-1/PrepareQuery.md)(…) | Prepares the SQL query. |

## See Also

* class [LookupScript](./LookupScript.md)
* interface [IRow](../../Serenity.Net.Services/Serenity.Data/IRow.md)
* **Source:** *[DistinctValuesScript.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/src/web/DynamicScript/DynamicScriptTypes/DistinctValuesScript.cs)*