# IEntityLinkResolver interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Turns references to records into links that open them, with the registered [`IEntityLinkProvider`](./IEntityLinkProvider.md)s.

```csharp
public interface IEntityLinkResolver
```

## Members

| name | description |
| --- | --- |
| [Resolve](IEntityLinkResolver/Resolve.md)(…) | Gets the links of references, null for a reference that no provider can open, or that the user can't read. |

## See Also

* **Source:** *[IEntityLinkResolver.cs](https://github.com/serenity-is/Serenity/blob/67bda642101da950a2d4609cb3829d8846ca7625/common-features/src/extensions/Modules/EntityLinks/IEntityLinkResolver.cs)*