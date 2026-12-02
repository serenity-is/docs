# EntityLinkResolver constructor

The default [`IEntityLinkResolver`](../IEntityLinkResolver.md), which asks the providers in their order, each filling the links that are still missing.

```csharp
public EntityLinkResolver(IEnumerable<IEntityLinkProvider> providers)
```

| parameter | description |
| --- | --- |
| providers | The providers. |

## See Also

* interface [IEntityLinkProvider](../IEntityLinkProvider.md)
* class [EntityLinkResolver](../EntityLinkResolver.md)