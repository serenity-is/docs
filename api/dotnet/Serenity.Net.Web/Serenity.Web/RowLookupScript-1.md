# RowLookupScript&lt;TRow&gt; class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Generic lookup script type for rows. For a row with a SharedLocalizationAttribute or a LocalizationRowAttribute whose `LocalizeListByDefault` is true, the localizable fields it selects are translated to the language of the user, like the list, so a lookup is generated and cached for each language.

```csharp
public class RowLookupScript<TRow> : LookupScript, ICacheSuffix
    where TRow : class, IRow, new()
```

| parameter | description |
| --- | --- |
| TRow | The row type. |

## Public Members

| name | description |
| --- | --- |
| [RowLookupScript](RowLookupScript-1/RowLookupScript.md)(…) | Initializes a new instance of the [`RowLookupScript`](./RowLookupScript-1.md) class. |
| virtual [CacheSuffix](RowLookupScript-1/CacheSuffix.md) { get; } | Gets the suffix of the cache key of the lookup: the language of the user when its items are translated, for a row with a SharedLocalizationAttribute or a LocalizationRowAttribute whose `LocalizeListByDefault` is true, else an empty string. |

## Protected Members

| name | description |
| --- | --- |
| readonly [sqlConnections](RowLookupScript-1/sqlConnections.md) | The SQL connections. |
| virtual [ApplyOrder](RowLookupScript-1/ApplyOrder.md)(…) | Applies the sort order to the query. |
| virtual [CanInclude](RowLookupScript-1/CanInclude.md)(…) | Returns whether the lookup can have the values of the field. All users of a lookup get the same content, so it can't have the fields that need another permission than the lookup itself, unless they are marked with IgnoreReadPermission, or the ones that are never selected. |
| override [GetItems](RowLookupScript-1/GetItems.md)() |  |
| virtual [PrepareQuery](RowLookupScript-1/PrepareQuery.md)(…) | Prepares the SQL query to select fields. |

## See Also

* class [LookupScript](./LookupScript.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* interface [IRow](../../Serenity.Net.Services/Serenity.Data/IRow.md)
* **Source:** *[RowLookupScript.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/src/web/DynamicScript/DynamicScriptTypes/RowLookupScript.cs)*