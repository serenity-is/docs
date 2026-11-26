# SelectItemAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Declares an item of a "Select" editor, see [`SelectEditorAttribute`](./SelectEditorAttribute.md), on the property that the editor belongs to, e.g. `[SelectItem("low", TextKey = "Controls.Priority.Low")]`. The items of a property imply the editor, so the property does not need a [`SelectEditorAttribute`](./SelectEditorAttribute.md) as well.

```csharp
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
public class SelectItemAttribute : Attribute, IHasTextKey
```

## Public Members

| name | description |
| --- | --- |
| [SelectItemAttribute](SelectItemAttribute/SelectItemAttribute.md)(…) | Creates a new instance of the [`SelectItemAttribute`](./SelectItemAttribute.md) class. |
| [CssClass](SelectItemAttribute/CssClass.md) { get; set; } | The CSS class of the item, e.g. "text-danger", which the editor adds to the item in its results. |
| [Icon](SelectItemAttribute/Icon.md) { get; set; } | The icon of the item, e.g. "fa fa-truck", which the editor shows before its text. |
| [Order](SelectItemAttribute/Order.md) { get; set; } | The order of the item among the items of the property, as the order of the attributes of a property is not guaranteed. Default is zero, and the items with the same order keep the order of their attributes. |
| [Text](SelectItemAttribute/Text.md) { get; set; } | The text of the item, which is shown as it is, and which the local text of [`TextKey`](./SelectItemAttribute/TextKey.md) falls back to when there is no text for it. When neither is set, the value of the item is its text. |
| [TextKey](SelectItemAttribute/TextKey.md) { get; set; } | The local text key of the item, which the editor localizes. When it is not set, an item that has a text takes the key that its form implies for it, e.g. `Forms.Namespace.MyForm.Priority_SelectItem_low`. An empty string leaves the item as it is, which is what an item whose text is a name, e.g. a company, needs. |
| [Value](SelectItemAttribute/Value.md) { get; } | The value of the item, which the editor sets on its field, and which the client knows as the id of the item. |

## See Also

* interface [IHasTextKey](../Serenity.Services/IHasTextKey.md)
* **Source:** *[SelectItemAttribute.cs](https://github.com/serenity-is/Serenity/blob/61d36dd6c3326b1bdc2aca4af56939e754b4b6b0/src/core/ComponentModel/PropertyGrid/EditorTypes/SelectItemAttribute.cs)*