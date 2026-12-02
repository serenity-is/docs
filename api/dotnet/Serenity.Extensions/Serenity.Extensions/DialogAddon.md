# DialogAddon class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Something that a feature adds to the dialogs of an entity type: a tab, e.g. the history of the record or a dashboard, or a toolbar button or menu item, e.g. a link to a page with the record in its address. The providers ([`IDialogAddonProvider`](./IDialogAddonProvider.md)) give the ones of an entity type for a user, and the client adds them to the dialogs, see `DialogAddons.enableAutoRegister`.

The texts of [`Title`](./DialogAddon/Title.md), [`Url`](./DialogAddon/Url.md) and [`Options`](./DialogAddon/Options.md) may have placeholders of the fields of the record, e.g. "~/Dashboards/customer?f.Customer={CustomerID}", which the client fills from the record as it is edited, URL-encoded in the address. An addon whose placeholder has no value, e.g. as no customer is chosen yet, is not shown until it has one.

```csharp
public class DialogAddon
```

## Public Members

| name | description |
| --- | --- |
| [DialogAddon](DialogAddon/DialogAddon.md)() | The default constructor. |
| [Component](DialogAddon/Component.md) { get; set; } | Gets or sets the key of the client component that a tab shows, or that a button or a menu item opens in a dialog, as it is registered with `DialogAddons.registerComponent`, e.g. "Serenity.Pro.Extensions.AuditHistory". |
| [Hint](DialogAddon/Hint.md) { get; set; } | Gets or sets the hint of a button or a menu item. |
| [Icon](DialogAddon/Icon.md) { get; set; } | Gets or sets the icon, e.g. "fa fa-history". |
| [Key](DialogAddon/Key.md) { get; set; } | Gets or sets the key of the addon, unique in a dialog, e.g. "History", which is the key of its tab. |
| [Options](DialogAddon/Options.md) { get; set; } | Gets or sets the options of the component. |
| [Order](DialogAddon/Order.md) { get; set; } | Gets or sets the order of the addon among the others, lower first. |
| [Placement](DialogAddon/Placement.md) { get; set; } | Gets or sets where it is placed, one of [`DialogAddonPlacements`](./DialogAddonPlacements.md), a tab by default. |
| [ShowForNew](DialogAddon/ShowForNew.md) { get; set; } | Gets or sets whether it is shown for a new record too, false by default, as e.g. a history has nothing to show before the record is saved. |
| [Target](DialogAddon/Target.md) { get; set; } | Gets or sets the target of the address, e.g. "_blank". |
| [Title](DialogAddon/Title.md) { get; set; } | Gets or sets the title of the tab, the button or the menu item, which may be a local text key. |
| [Url](DialogAddon/Url.md) { get; set; } | Gets or sets the address that a button or a menu item opens, instead of a component, e.g. "~/Northwind/Order?f.Customer={CustomerID}". |
| [VisibleOnTab](DialogAddon/VisibleOnTab.md) { get; set; } | Gets or sets the key of the tab of the form that a button or a menu item is shown on only, or null for all of them. |

## See Also

* **Source:** *[DialogAddon.cs](https://github.com/serenity-is/Serenity/blob/e46c4273fea3262d6f99ad1ae4ee81e50ff46d17/common-features/src/extensions/Modules/DialogAddons/DialogAddon.cs)*