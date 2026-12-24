# RowLookupScript&lt;TRow&gt;.CanInclude method

Returns whether the lookup can have the values of the field. All users of a lookup get the same content, so it can't have the fields that need another permission than the lookup itself, unless they are marked with IgnoreReadPermission, or the ones that are never selected.

```csharp
protected virtual bool CanInclude(Field field, IRow row)
```

| parameter | description |
| --- | --- |
| field | The field. |
| row | The row. |

## See Also

* class [Field](../../../Serenity.Net.Services/Serenity.Data/Field.md)
* interface [IRow](../../../Serenity.Net.Services/Serenity.Data/IRow.md)
* class [RowLookupScript&lt;TRow&gt;](../RowLookupScript-1.md)