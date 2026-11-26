# CustomEditorAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Base attribute class that all other custom editor types derive from.

```csharp
[AttributeUsage(AttributeTargets.All)]
public abstract class CustomEditorAttribute : EditorTypeAttribute
```

| parameter | description |
| --- | --- |
| editorType | Type of the editor. |

## Public Members

| name | description |
| --- | --- |
| override [SetParams](CustomEditorAttribute/SetParams.md)(…) | Sets the parameters for each pair in the editorParams dictionary. |

## Protected Members

| name | description |
| --- | --- |
| [CustomEditorAttribute](CustomEditorAttribute/CustomEditorAttribute.md)(…) | Base attribute class that all other custom editor types derive from. |
| [GetOption&lt;TType&gt;](CustomEditorAttribute/GetOption.md)(…) | Gets the editor option. |
| [RemoveOption](CustomEditorAttribute/RemoveOption.md)(…) | Removes the editor option, so that the editor uses its default, e.g. for a property that unsets it with a value that means none, as an attribute property cannot be set to null. |
| [SetOption](CustomEditorAttribute/SetOption.md)(…) | Sets the editor option. |

## Remarks

Initializes a new instance of the [`CustomEditorAttribute`](./CustomEditorAttribute.md) class.

## See Also

* class [EditorTypeAttribute](./EditorTypeAttribute.md)
* **Source:** *[CustomEditorAttribute.cs](https://github.com/serenity-is/Serenity/blob/61d36dd6c3326b1bdc2aca4af56939e754b4b6b0/src/core/ComponentModel/PropertyGrid/Editing/CustomEditorAttribute.cs)*