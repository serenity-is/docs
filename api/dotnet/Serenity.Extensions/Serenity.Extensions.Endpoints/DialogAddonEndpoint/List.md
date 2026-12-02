# DialogAddonEndpoint.List method

Lists the addons of the dialogs of an entity type, in their order. A key that two providers give is taken from the first one.

```csharp
public DialogAddonListResponse List(DialogAddonListRequest request, 
    IEnumerable<IDialogAddonProvider> providers, IRequestContext context)
```

| parameter | description |
| --- | --- |
| request | The request. |
| providers | The providers. |
| context | The request context. |

## See Also

* class [DialogAddonListResponse](../../Serenity.Extensions/DialogAddonListResponse.md)
* class [DialogAddonListRequest](../../Serenity.Extensions/DialogAddonListRequest.md)
* interface [IDialogAddonProvider](../../Serenity.Extensions/IDialogAddonProvider.md)
* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* class [DialogAddonEndpoint](../DialogAddonEndpoint.md)