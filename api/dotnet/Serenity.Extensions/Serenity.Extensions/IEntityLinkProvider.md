# IEntityLinkProvider interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Turns references to records into links that open them, for the types of records it knows, e.g. one that opens the order of an order line on its lines tab. Any number of them can be registered; [`IEntityLinkResolver`](./IEntityLinkResolver.md) asks them in their [`Order`](./IEntityLinkProvider/Order.md), and each fills the links that are still missing. The [`DefaultEntityLinkProvider`](./DefaultEntityLinkProvider.md), which opens the dialog of the row type, is asked last.

```csharp
public interface IEntityLinkProvider
```

## Members

| name | description |
| --- | --- |
| [Order](IEntityLinkProvider/Order.md) { get; } | Gets the order the provider is asked in, lower first. The default provider has MaxValue. |
| [Resolve](IEntityLinkProvider/Resolve.md)(…) | Fills the links of the references that it knows, in the same index of *links*, leaving the others as they are. A link that is already filled by a provider before it should be left as it is. It should only link a record that the user of the context can read. |

## See Also

* **Source:** *[IEntityLinkProvider.cs](https://github.com/serenity-is/Serenity/blob/67bda642101da950a2d4609cb3829d8846ca7625/common-features/src/extensions/Modules/EntityLinks/IEntityLinkProvider.cs)*