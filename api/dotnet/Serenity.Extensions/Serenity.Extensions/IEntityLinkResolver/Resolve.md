# IEntityLinkResolver.Resolve method

Gets the links of references, null for a reference that no provider can open, or that the user can't read.

```csharp
public EntityLink?[] Resolve(IReadOnlyList<EntityReference> references, IRequestContext context)
```

| parameter | description |
| --- | --- |
| references | The references, e.g. the records of a page of a list, which are resolved together, so that a provider can load what it needs for all of them at once. |
| context | The request context, for the permissions of the user. |

## Return Value

The links, in the order of the references.

## See Also

* class [EntityLink](../EntityLink.md)
* record [EntityReference](../EntityReference.md)
* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* interface [IEntityLinkResolver](../IEntityLinkResolver.md)