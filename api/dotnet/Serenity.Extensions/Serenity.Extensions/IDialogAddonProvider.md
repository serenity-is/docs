# IDialogAddonProvider interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gives the addons of the dialogs of an entity type, e.g. the history tab of the audit log, for the user of a request. Any number of them can be registered, e.g. with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IDialogAddonProvider, MyProvider>())`.

```csharp
public interface IDialogAddonProvider
```

## Members

| name | description |
| --- | --- |
| [GetAddons](IDialogAddonProvider/GetAddons.md)(…) | Gets the addons of the dialogs of an entity type that the user may see. Only the permitted ones should be returned, as the client shows what it gets. |

## See Also

* **Source:** *[IDialogAddonProvider.cs](https://github.com/serenity-is/Serenity/blob/e46c4273fea3262d6f99ad1ae4ee81e50ff46d17/common-features/src/extensions/Modules/DialogAddons/IDialogAddonProvider.cs)*