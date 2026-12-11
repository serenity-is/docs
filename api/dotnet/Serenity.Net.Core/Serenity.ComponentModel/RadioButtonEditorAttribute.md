# RadioButtonEditorAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that the target property should use a "RadioButton" editor.

```csharp
[AttributeUsage(AttributeTargets.All)]
public class RadioButtonEditorAttribute : CustomEditorAttribute
```

## Public Members

| name | description |
| --- | --- |
| [RadioButtonEditorAttribute](RadioButtonEditorAttribute/RadioButtonEditorAttribute.md)() | Initializes a new instance of the [`RadioButtonEditorAttribute`](./RadioButtonEditorAttribute.md) class. |
| [RadioButtonEditorAttribute](RadioButtonEditorAttribute/RadioButtonEditorAttribute.md)(…) | Initializes a new instance of the [`RadioButtonEditorAttribute`](./RadioButtonEditorAttribute.md) class. |
| [EnumKey](RadioButtonEditorAttribute/EnumKey.md) { get; set; } | Gets or sets the enum key. |
| [LookupKey](RadioButtonEditorAttribute/LookupKey.md) { get; set; } | Gets or sets the lookup key. |
| [Segmented](RadioButtonEditorAttribute/Segmented.md) { get; set; } | Gets or sets whether the editor shows its options as a segmented control, a row of joined buttons one of which is on, instead of radio buttons with their texts. It is for a few options with short texts, as they are side by side. The value is the same. |
| const [Key](RadioButtonEditorAttribute/Key.md) | Editor type key |

## See Also

* class [CustomEditorAttribute](./CustomEditorAttribute.md)
* **Source:** *[RadioButtonEditorAttribute.cs](https://github.com/serenity-is/Serenity/blob/6c2c8b9b58eaaa916c9392f8b0aee328f8552488/src/core/ComponentModel/PropertyGrid/EditorTypes/RadioButtonEditorAttribute.cs)*