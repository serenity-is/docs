# EntityLink class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

How to open a record that an [`EntityReference`](./EntityReference.md) refers to: a dialog to open in place, or a page to go to. It may open another record than the one referred to, e.g. the order of an order line.

```csharp
public class EntityLink
```

## Public Members

| name | description |
| --- | --- |
| [EntityLink](EntityLink/EntityLink.md)() | The default constructor. |
| [DialogId](EntityLink/DialogId.md) { get; set; } | Gets or sets the ID of the record that the dialog opens. |
| [DialogTab](EntityLink/DialogTab.md) { get; set; } | Gets or sets the tab of the dialog to show, if any, e.g. the tab of the lines of an order. |
| [DialogType](EntityLink/DialogType.md) { get; set; } | Gets or sets the key of the dialog type to open, the item type of the dialog, e.g. "Northwind.Order", as an entity grid opens the dialog of an item type. |
| [Title](EntityLink/Title.md) { get; set; } | Gets or sets a better title of the record than the label of the reference, e.g. "Order 11077, line 3", if any. |
| [Url](EntityLink/Url.md) { get; set; } | Gets or sets the address of a page to go to instead of a dialog, e.g. "~/Northwind/Order#edit/11077". |

## See Also

* **Source:** *[EntityLink.cs](https://github.com/serenity-is/Serenity/blob/4c080dceb5b55f86568a30f105a2126d1d63c0c1/common-features/src/extensions/Modules/EntityLinks/EntityLink.cs)*