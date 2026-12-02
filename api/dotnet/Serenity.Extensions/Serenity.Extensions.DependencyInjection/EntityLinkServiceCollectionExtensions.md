# EntityLinkServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the links of the records.

```csharp
public static class EntityLinkServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddEntityLinks](EntityLinkServiceCollectionExtensions/AddEntityLinks.md)(…) | Adds the [`EntityLinkResolver`](../Serenity.Extensions/EntityLinkResolver.md) as the [`IEntityLinkResolver`](../Serenity.Extensions/IEntityLinkResolver.md), and the [`DefaultEntityLinkProvider`](../Serenity.Extensions/DefaultEntityLinkProvider.md). Register more [`IEntityLinkProvider`](../Serenity.Extensions/IEntityLinkProvider.md)s with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IEntityLinkProvider, MyProvider>())`. |

## See Also

* **Source:** *[EntityLinkServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/67bda642101da950a2d4609cb3829d8846ca7625/common-features/src/extensions/Modules/EntityLinks/EntityLinkServiceCollectionExtensions.cs)*