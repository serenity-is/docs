# DefaultEntityLinkProvider.GetPageUrl method

Gets the address of the page of a record by the convention of Serenity: the module and the name of its row, with the record in the hash, e.g. "~/Northwind/Order#edit/11077" for "Northwind.Order".

```csharp
protected virtual string? GetPageUrl(EntityReference reference)
```

| parameter | description |
| --- | --- |
| reference | The reference of the record. |

## See Also

* record [EntityReference](../EntityReference.md)
* class [DefaultEntityLinkProvider](../DefaultEntityLinkProvider.md)