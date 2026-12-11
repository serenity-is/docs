# LabelPlacementAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets where the labels of the fields of a form are: beside the editors, which is the default unless the application changes it (`PropertyGrid.defaultOptions.labelPlacement` of the client), or over them, which suits a form whose fields are in columns, e.g. with [`HalfWidthAttribute`](./HalfWidthAttribute.md). It goes on the form class.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class LabelPlacementAttribute : Attribute
```

| parameter | description |
| --- | --- |
| value | The placement, see [`LabelPlacements`](./LabelPlacements.md). |

## Public Members

| name | description |
| --- | --- |
| [LabelPlacementAttribute](LabelPlacementAttribute/LabelPlacementAttribute.md)(…) | Sets where the labels of the fields of a form are: beside the editors, which is the default unless the application changes it (`PropertyGrid.defaultOptions.labelPlacement` of the client), or over them, which suits a form whose fields are in columns, e.g. with [`HalfWidthAttribute`](./HalfWidthAttribute.md). It goes on the form class. |
| [Value](LabelPlacementAttribute/Value.md) { get; } | The placement, see [`LabelPlacements`](./LabelPlacements.md). |

## See Also

* **Source:** *[LabelPlacementAttribute.cs](https://github.com/serenity-is/Serenity/blob/2fc7635689c95c42a9a1cf9f1ced37dfcffefed5/src/core/ComponentModel/PropertyGrid/Layout/LabelPlacementAttribute.cs)*