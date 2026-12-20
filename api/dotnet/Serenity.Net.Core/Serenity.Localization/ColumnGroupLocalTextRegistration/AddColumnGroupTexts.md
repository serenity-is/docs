# ColumnGroupLocalTextRegistration.AddColumnGroupTexts method

Adds the texts of the groups that a column is in. A group without a title gets its name, unless it already has a text, as any other column of the group can have the title.

```csharp
public static void AddColumnGroupTexts(this ILocalTextRegistry registry, string languageID, 
    ColumnGroupAttribute attribute, string textPrefix)
```

| parameter | description |
| --- | --- |
| registry | The registry to add the texts to. |
| languageID | The language of the texts. |
| attribute | The attribute of the column. |
| textPrefix | The prefix of the implied keys, e.g. `Columns.Northwind.Order.` |

## See Also

* interface [ILocalTextRegistry](../../Serenity.Abstractions/ILocalTextRegistry.md)
* class [ColumnGroupAttribute](../../Serenity.ComponentModel/ColumnGroupAttribute.md)
* class [ColumnGroupLocalTextRegistration](../ColumnGroupLocalTextRegistration.md)