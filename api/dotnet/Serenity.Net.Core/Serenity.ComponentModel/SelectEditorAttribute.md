# SelectEditorAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that the target property should use a "Select" editor, whose items come from the [`SelectItemAttribute`](./SelectItemAttribute.md) attributes of the property, if any. A property with a [`SelectItemAttribute`](./SelectItemAttribute.md) does not need this attribute, as the items imply it.

```csharp
[AttributeUsage(AttributeTargets.All)]
public class SelectEditorAttribute : CustomEditorAttribute
```

## Public Members

| name | description |
| --- | --- |
| [SelectEditorAttribute](SelectEditorAttribute/SelectEditorAttribute.md)() | Initializes a new instance of the [`SelectEditorAttribute`](./SelectEditorAttribute.md) class. |
| [CssClassField](SelectEditorAttribute/CssClassField.md) { get; set; } | The field of an item that holds its CSS class, e.g. "text-danger", which the editor adds to the item in its results. The items of a [`SelectItemAttribute`](./SelectItemAttribute.md) set it themselves when they have one. |
| [TextKeyField](SelectEditorAttribute/TextKeyField.md) { get; set; } | The field of an item that holds its local text key, which the editor localizes, or "text" when the text of an item is its key. When it is not set, the text of an item is shown as it is. The items of a [`SelectItemAttribute`](./SelectItemAttribute.md) set it themselves when they have a text key. |
| const [Key](SelectEditorAttribute/Key.md) | Editor type key |

## See Also

* class [CustomEditorAttribute](./CustomEditorAttribute.md)
* **Source:** *[SelectEditorAttribute.cs](https://github.com/serenity-is/Serenity/blob/61d36dd6c3326b1bdc2aca4af56939e754b4b6b0/src/core/ComponentModel/PropertyGrid/EditorTypes/SelectEditorAttribute.cs)*