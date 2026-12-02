# DialogAddonEndpoint class
**namespace:** *[Serenity.Extensions.Endpoints](../README.md#serenity.extensions.endpoints-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gives the addons of the dialogs of an entity type from the registered [`IDialogAddonProvider`](../Serenity.Extensions/IDialogAddonProvider.md)s, for the signed-in user.

```csharp
public class DialogAddonEndpoint : ServiceEndpoint
```

## Public Members

| name | description |
| --- | --- |
| [DialogAddonEndpoint](DialogAddonEndpoint/DialogAddonEndpoint.md)() | The default constructor. |
| [List](DialogAddonEndpoint/List.md)(…) | Lists the addons of the dialogs of an entity type, in their order. A key that two providers give is taken from the first one. |

## See Also

* class [ServiceEndpoint](../../Serenity.Net.Web/Serenity.Services/ServiceEndpoint.md)
* **Source:** *[DialogAddonEndpoint.cs](https://github.com/serenity-is/Serenity/blob/e46c4273fea3262d6f99ad1ae4ee81e50ff46d17/common-features/src/extensions/Modules/DialogAddons/DialogAddonEndpoint.cs)*