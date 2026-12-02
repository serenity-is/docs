# DefaultEntityLinkProvider constructor

The provider of the links that is asked last: it links a record to the dialog of its row type, whose item type is the row identifier, e.g. "Northwind.Order", when the user has the read permission of the row. The client opens the dialog registered for that type, as an entity grid does, when the page has it, else the page of the row by the convention of Serenity, its module and name, with the record in its hash, e.g. "~/Northwind/Order#edit/11077". A row whose page is elsewhere needs a provider of its own.

```csharp
public DefaultEntityLinkProvider(IRowTypeRegistry rowTypeRegistry)
```

| parameter | description |
| --- | --- |
| rowTypeRegistry | The registry of the row types. |

## See Also

* interface [IRowTypeRegistry](../../../Serenity.Net.Services/Serenity.Data/IRowTypeRegistry.md)
* class [DefaultEntityLinkProvider](../DefaultEntityLinkProvider.md)