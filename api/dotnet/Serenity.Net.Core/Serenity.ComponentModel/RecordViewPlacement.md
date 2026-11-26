# RecordViewPlacement enumeration
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Where a record view of a property is shown, see [`RecordViewTypeAttribute`](./RecordViewTypeAttribute.md).

```csharp
public enum RecordViewPlacement
```

## Values

| name | value | description |
| --- | --- | --- |
| Trigger | `0` | In a popup, e.g. a hover card, that the value of the property opens when it is hovered, focused or long pressed, in a grid cell or wherever the value is shown. |
| Card | `1` | As the card of each record in an alternate view of the rows of a grid, e.g. a list of cards on a phone, on a columns class. The generated attributes of the client side card view classes, which derive from `CardView`, have it as their placement. |

## See Also

* **Source:** *[RecordViewPlacement.cs](https://github.com/serenity-is/Serenity/blob/fcc820fc59fe694cb25c00cd6fbcd0baa78dd9aa/src/core/ComponentModel/RecordViews/RecordViewPlacement.cs)*