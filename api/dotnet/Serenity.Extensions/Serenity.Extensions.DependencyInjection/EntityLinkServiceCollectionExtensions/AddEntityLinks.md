# EntityLinkServiceCollectionExtensions.AddEntityLinks method

Adds the [`EntityLinkResolver`](../../Serenity.Extensions/EntityLinkResolver.md) as the [`IEntityLinkResolver`](../../Serenity.Extensions/IEntityLinkResolver.md), and the [`DefaultEntityLinkProvider`](../../Serenity.Extensions/DefaultEntityLinkProvider.md). Register more [`IEntityLinkProvider`](../../Serenity.Extensions/IEntityLinkProvider.md)s with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IEntityLinkProvider, MyProvider>())`.

```csharp
public static IServiceCollection AddEntityLinks(this IServiceCollection services)
```

| parameter | description |
| --- | --- |
| services | The services. |

## See Also

* class [EntityLinkServiceCollectionExtensions](../EntityLinkServiceCollectionExtensions.md)