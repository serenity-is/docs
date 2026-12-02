# IEntityLinkProvider.Resolve method

Fills the links of the references that it knows, in the same index of *links*, leaving the others as they are. A link that is already filled by a provider before it should be left as it is. It should only link a record that the user of the context can read.

```csharp
public void Resolve(IReadOnlyList<EntityReference> references, EntityLink?[] links, 
    IRequestContext context)
```

| parameter | description |
| --- | --- |
| references | The references, all of them, e.g. the records of a page of a list. |
| links | The links of the references, null for the ones that no provider has filled yet. |
| context | The request context, for the permissions of the user. |

## See Also

* record [EntityReference](../EntityReference.md)
* class [EntityLink](../EntityLink.md)
* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* interface [IEntityLinkProvider](../IEntityLinkProvider.md)