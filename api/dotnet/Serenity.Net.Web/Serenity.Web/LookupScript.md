# LookupScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Dynamic script type for lookup scripts.

```csharp
public abstract class LookupScript : DynamicScript, IGetScriptData, INamedDynamicScript
```

## Public Members

| name | description |
| --- | --- |
| [CssClassField](LookupScript/CssClassField.md) { get; set; } | Gets or sets the name of the field that holds the CSS class of an item, e.g. "text-danger", which the editors that show the class of an item add to it. |
| [IconField](LookupScript/IconField.md) { get; set; } | Gets or sets the lookup icon field. |
| [IdField](LookupScript/IdField.md) { get; set; } | Gets or sets the lookup ID field. |
| [IncludeDeleted](LookupScript/IncludeDeleted.md) { get; set; } | Gets or sets whether the lookup of a row that supports soft delete has the deleted records too, e.g. to show the names of the ones that older records refer to. False by default. |
| [LookupKey](LookupScript/LookupKey.md) { get; set; } | Gets or sets the lookup key. |
| [LookupParams](LookupScript/LookupParams.md) { get; } | Gets the lookup parameters dictionary. |
| [ParentIdField](LookupScript/ParentIdField.md) { get; set; } | Gets or sets the lookup parent ID field. |
| [ScriptName](LookupScript/ScriptName.md) { get; } |  |
| [TextField](LookupScript/TextField.md) { get; set; } | Gets or sets the lookup text field. |
| [TextKeyField](LookupScript/TextKeyField.md) { get; set; } | Gets or sets the name of the field that holds the local text key of an item, which the editors localize, or "text" when the text of an item is its key. |
| override [GetScript](LookupScript/GetScript.md)() |  |
| [GetScriptData](LookupScript/GetScriptData.md)() |  |
| const [NewLookupFormat](LookupScript/NewLookupFormat.md) | Format string for `new Lookup({0}, {1})`. |
| record [Data](LookupScript.Data.md) | Data format for a lookup script. |

## Protected Members

| name | description |
| --- | --- |
| [LookupScript](LookupScript/LookupScript.md)() | Initializes a new instance of the [`LookupScript`](./LookupScript.md) class. |
| abstract [GetItems](LookupScript/GetItems.md)() |  |

## See Also

* class [DynamicScript](../../Serenity.Net.Services/Serenity.Web/DynamicScript.md)
* interface [IGetScriptData](../../Serenity.Net.Core/Serenity.Web/IGetScriptData.md)
* interface [INamedDynamicScript](../../Serenity.Net.Core/Serenity.Web/INamedDynamicScript.md)
* **Source:** *[LookupScript.cs](https://github.com/serenity-is/Serenity/blob/a0f0aa1b6b32d98f970367c7994967eafc23839d/src/web/DynamicScript/DynamicScriptTypes/LookupScript.cs)*