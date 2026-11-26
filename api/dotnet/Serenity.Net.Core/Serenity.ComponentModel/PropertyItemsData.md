# PropertyItemsData class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

The data format of a property items script (form or columns).

```csharp
public class PropertyItemsData
```

## Public Members

| name | description |
| --- | --- |
| [PropertyItemsData](PropertyItemsData/PropertyItemsData.md)() | The default constructor. |
| [AdditionalItems](PropertyItemsData/AdditionalItems.md) { get; set; } | List of additional items that are not directly included in the form / columns. These usually include join key fields. |
| [Items](PropertyItemsData/Items.md) { get; set; } | List of items. |
| [RecordViews](PropertyItemsData/RecordViews.md) { get; set; } | The record views of the columns class as a whole, e.g. a card view that is an alternate view of the rows of the grid, from the [`RecordViewTypeAttribute`](./RecordViewTypeAttribute.md)s on the class. The ones of a property are on its item. |
| [Revision](PropertyItemsData/Revision.md) { get; set; } | Optional revision number for the property items (0 or null means no revision). |

## See Also

* **Source:** *[PropertyItemsData.cs](https://github.com/serenity-is/Serenity/blob/fcc820fc59fe694cb25c00cd6fbcd0baa78dd9aa/src/core/ComponentModel/PropertyGrid/PropertyItemsData.cs)*