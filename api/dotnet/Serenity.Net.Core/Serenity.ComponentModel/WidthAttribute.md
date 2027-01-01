# WidthAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets column width

```csharp
[AttributeUsage(AttributeTargets.All)]
public class WidthAttribute : Attribute
```

| parameter | description |
| --- | --- |
| value | The value. |

## Public Members

| name | description |
| --- | --- |
| [WidthAttribute](WidthAttribute/WidthAttribute.md)(…) | Sets column width |
| [Fit](WidthAttribute/Fit.md) { get; set; } | Gets or sets how the column takes part when the columns are fit to the width of the grid. The default is Auto, by its data type. To set it without a width, use 0 as the width, which keeps the default width for the data type. |
| [Max](WidthAttribute/Max.md) { get; set; } | Gets or sets the maximum width. |
| [MaxRatio](WidthAttribute/MaxRatio.md) { get; set; } | Gets or sets the ratio of its width that the column grows to at most while the columns are fit to the width of the grid, e.g. 2 for twice its width, or 1 to never grow. It is the ratio of the width that is set here, also when the column is auto sized, or of its current width when the width here is 0. It replaces the limit of the grid for this column, and the default of 0 leaves it. Users can still make the column wider. If [`Max`](./WidthAttribute/Max.md) is also set, the smaller one is used. |
| [Min](WidthAttribute/Min.md) { get; set; } | Gets or sets the minimum width. |
| [MinRatio](WidthAttribute/MinRatio.md) { get; set; } | Gets or sets the ratio of its width that the column shrinks to at most while the columns are fit to the width of the grid, e.g. 0.6 for 60%, or 1 to never shrink. It is the ratio of the width that is set here, also when the column is auto sized, or of its current width when the width here is 0. It replaces the limit of the grid for this column, and the default of 0 leaves it. Users can still make the column narrower. If [`Min`](./WidthAttribute/Min.md) is also set, the larger one is used. |
| [Value](WidthAttribute/Value.md) { get; } | Gets the column width. |

## Remarks

Initializes a new instance of the [`WidthAttribute`](./WidthAttribute.md) class.

## See Also

* **Source:** *[WidthAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4a79257bd213fa966f4d093e98e1eac684499f6/src/core/ComponentModel/Columns/WidthAttribute.cs)*