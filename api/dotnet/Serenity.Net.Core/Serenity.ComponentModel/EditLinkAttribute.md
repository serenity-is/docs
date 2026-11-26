# EditLinkAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that the property this attribute is placed on should have an edit link.

```csharp
[AttributeUsage(AttributeTargets.All)]
public sealed class EditLinkAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [EditLinkAttribute](EditLinkAttribute/EditLinkAttribute.md)() | Creates a new EditLinkAttribute. |
| [EditLinkAttribute](EditLinkAttribute/EditLinkAttribute.md)(…) | Creates a new EditLinkAttribute with enable/disable option. |
| [CssClass](EditLinkAttribute/CssClass.md) { get; set; } | Gets or sets the optional CSS class to add to edit links. |
| [IdField](EditLinkAttribute/IdField.md) { get; set; } | Gets or sets the property from which this edit link should get its ID value to edit. |
| [ItemType](EditLinkAttribute/ItemType.md) { get; set; } | Optional item type that this edit link should open. It should match the dialog namespace / class name. |
| [Quiet](EditLinkAttribute/Quiet.md) { get; set; } | Gets or sets whether the edit link is a quiet one, which looks like the text of its cell until the row is hovered or the link has the focus, and opens the record all the same. True makes it quiet, e.g. for a column whose link repeats another one of the row, and false a full link, whatever the grid decides for the others. When it is not set, the grid decides: with the "primary" edit links of the grid, only the first visible link to the record of the row is a full link. See [`GetQuiet`](./EditLinkAttribute/GetQuiet.md) to tell whether it is set, as an attribute property can not be nullable. |
| [Value](EditLinkAttribute/Value.md) { get; } | Gets or sets the edit link enable state. |
| [GetQuiet](EditLinkAttribute/GetQuiet.md)() | Returns the value of [`Quiet`](./EditLinkAttribute/Quiet.md), or null when it is not set, so that the grid decides. |

## See Also

* **Source:** *[EditLinkAttribute.cs](https://github.com/serenity-is/Serenity/blob/a9ed85a575c07e722f1cefa6b320805722bfb8c4/src/core/ComponentModel/Columns/EditLinkAttribute.cs)*