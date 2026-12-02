# DefaultEntityLinkProvider class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The provider of the links that is asked last: it links a record to the dialog of its row type, whose item type is the row identifier, e.g. "Northwind.Order", when the user has the read permission of the row. The client opens the dialog registered for that type, as an entity grid does, when the page has it, else the page of the row by the convention of Serenity, its module and name, with the record in its hash, e.g. "~/Northwind/Order#edit/11077". A row whose page is elsewhere needs a provider of its own.

```csharp
public class DefaultEntityLinkProvider : IEntityLinkProvider
```

| parameter | description |
| --- | --- |
| rowTypeRegistry | The registry of the row types. |

## Public Members

| name | description |
| --- | --- |
| [DefaultEntityLinkProvider](DefaultEntityLinkProvider/DefaultEntityLinkProvider.md)(…) | The provider of the links that is asked last: it links a record to the dialog of its row type, whose item type is the row identifier, e.g. "Northwind.Order", when the user has the read permission of the row. The client opens the dialog registered for that type, as an entity grid does, when the page has it, else the page of the row by the convention of Serenity, its module and name, with the record in its hash, e.g. "~/Northwind/Order#edit/11077". A row whose page is elsewhere needs a provider of its own. |
| [Order](DefaultEntityLinkProvider/Order.md) { get; } |  |
| [Resolve](DefaultEntityLinkProvider/Resolve.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| virtual [GetPageUrl](DefaultEntityLinkProvider/GetPageUrl.md)(…) | Gets the address of the page of a record by the convention of Serenity: the module and the name of its row, with the record in the hash, e.g. "~/Northwind/Order#edit/11077" for "Northwind.Order". |
| virtual [GetReadPermission](DefaultEntityLinkProvider/GetReadPermission.md)(…) | Gets the read permission of the row of a row identifier, or null when there is no such row, or it has none, as the list of a row without a read permission is denied. |
| virtual [GetRowType](DefaultEntityLinkProvider/GetRowType.md)(…) | Gets the row type of a row identifier, e.g. "Northwind.Order", or null. |

## See Also

* interface [IEntityLinkProvider](./IEntityLinkProvider.md)
* **Source:** *[DefaultEntityLinkProvider.cs](https://github.com/serenity-is/Serenity/blob/f21597cbea0d2ca484910aa57bf6a30fb687ca7c/common-features/src/extensions/Modules/EntityLinks/DefaultEntityLinkProvider.cs)*