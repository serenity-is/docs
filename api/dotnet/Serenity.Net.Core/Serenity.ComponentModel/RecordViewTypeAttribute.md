# RecordViewTypeAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Adds a record view to a property, a client side component that shows something about the record of the property, e.g. a card with the details of the customer of an order when its customer name is hovered in a grid. The view is shown where its [`Placement`](./RecordViewTypeAttribute/Placement.md) says, which the host of the property, e.g. a grid, supports or not. The view classes generate their own attributes, which derive from this one, with their options as properties. A property may have more than one view. A view that is not about the value of a property, but about the records of the whole grid, e.g. a card view, is added to its columns class instead.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
public class RecordViewTypeAttribute : Attribute
```

| parameter | description |
| --- | --- |
| viewType | The key of the view type, e.g. "MyProject.Northwind.CustomerHoverCard". |

## Public Members

| name | description |
| --- | --- |
| [RecordViewTypeAttribute](RecordViewTypeAttribute/RecordViewTypeAttribute.md)(…) | Adds a record view to a property, a client side component that shows something about the record of the property, e.g. a card with the details of the customer of an order when its customer name is hovered in a grid. The view is shown where its [`Placement`](./RecordViewTypeAttribute/Placement.md) says, which the host of the property, e.g. a grid, supports or not. The view classes generate their own attributes, which derive from this one, with their options as properties. A property may have more than one view. A view that is not about the value of a property, but about the records of the whole grid, e.g. a card view, is added to its columns class instead. |
| [Below](RecordViewTypeAttribute/Below.md) { get; set; } | Gets or sets the width of the screen below which the view is shown instead of the table, when it is on a columns class, e.g. a card view on a phone: the name of a Bootstrap breakpoint, "sm", "md", "lg", "xl" or "xxl", for the screens that are narrower than it, or a width in pixels, e.g. "700". It applies until the user chooses a view of the grid, which they then keep. |
| [Default](RecordViewTypeAttribute/Default.md) { get; set; } | Gets or sets whether the view is the one that is shown first, when it is on a columns class, e.g. a card view that a grid opens with instead of its table. A user who has chosen another view of the grid keeps it. |
| [HideSwitch](RecordViewTypeAttribute/HideSwitch.md) { get; set; } | Gets or sets whether the buttons that switch between the views of the grid are hidden, when the view is on a columns class, e.g. a card view: the grid only follows the width of the screen, with [`Below`](./RecordViewTypeAttribute/Below.md), or keeps the view that is shown first, with [`Default`](./RecordViewTypeAttribute/Default.md), and does not save the view in its settings. Without them the grid shows its table. |
| [IdField](RecordViewTypeAttribute/IdField.md) { get; set; } | Gets or sets the property that has the id of the record the view shows, e.g. "CustomerID" for a "CustomerCompanyName" property. It is determined from the join of the property when not set, as it is for the [`IdField`](./EditLinkAttribute/IdField.md). |
| [Placement](RecordViewTypeAttribute/Placement.md) { get; set; } | Gets or sets where the view is shown (default: Trigger). |
| [SwitchPlacement](RecordViewTypeAttribute/SwitchPlacement.md) { get; set; } | Gets or sets where the buttons that switch between the views of the grid go, when the view is on a columns class, e.g. a card view: Closest, the default, which is at the end of the quick filters, else of the toolbar, else in the title bar, or a part of the grid to put them in. A grid that lacks the part it names puts the buttons in the closest one it has. |
| [ViewType](RecordViewTypeAttribute/ViewType.md) { get; } | Gets the key of the view type. |
| virtual [SetParams](RecordViewTypeAttribute/SetParams.md)(…) | Copies the options of the view to the parameters of its [`RecordViewInfo`](./RecordViewInfo.md). |

## Protected Members

| name | description |
| --- | --- |
| [GetOption&lt;TType&gt;](RecordViewTypeAttribute/GetOption.md)(…) | Gets an option of the view. |
| [SetOption](RecordViewTypeAttribute/SetOption.md)(…) | Sets an option of the view. |

## See Also

* **Source:** *[RecordViewTypeAttribute.cs](https://github.com/serenity-is/Serenity/blob/fc7c88e0c4d4149f1c8c735360745a64cfbf6526/src/core/ComponentModel/RecordViews/RecordViewTypeAttribute.cs)*