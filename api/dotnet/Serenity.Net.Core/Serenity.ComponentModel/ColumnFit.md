# ColumnFit enumeration
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Tells how a column takes part when the columns are fit to the width of a grid.

```csharp
public enum ColumnFit
```

## Values

| name | value | description |
| --- | --- | --- |
| Auto | `0` | By the data type of the column: the ones that a cut value would make misleading, e.g. dates, numbers, check boxes and enums, are rigid, and the others are flexible. A flexible one whose width is set in code shrinks after the others. |
| Flexible | `1` | The column shrinks and grows before the others, also when its width is set in code. |
| Rigid | `2` | The column does not shrink below what its values need, and grows only after the flexible ones can't grow more. |
| Manual | `3` | Fitting never changes the width of the column. Unlike with [`FixedWidthAttribute`](./FixedWidthAttribute.md), users can still resize it. |

## Remarks

It decides the turn of a column, while [`MinRatio`](./WidthAttribute/MinRatio.md) and [`MaxRatio`](./WidthAttribute/MaxRatio.md) decide how far it shrinks or grows.

## See Also

* **Source:** *[ColumnFit.cs](https://github.com/serenity-is/Serenity/blob/92b6218abb4bb74b967a112ecbe55392302f30c6/src/core/ComponentModel/Columns/ColumnFit.cs)*