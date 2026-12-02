# IDialogAddonProvider.GetAddons method

Gets the addons of the dialogs of an entity type that the user may see. Only the permitted ones should be returned, as the client shows what it gets.

```csharp
public IEnumerable<DialogAddon> GetAddons(string entityType, IRequestContext context)
```

| parameter | description |
| --- | --- |
| entityType | The entity type of the dialog, the row identifier of its row, e.g. "Northwind.Order". |
| context | The request context, for the permissions of the user. |

## See Also

* class [DialogAddon](../DialogAddon.md)
* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* interface [IDialogAddonProvider](../IDialogAddonProvider.md)