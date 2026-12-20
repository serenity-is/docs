# ColumnGroupInfo class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

A group of columns that the column of a [`PropertyItem`](./PropertyItem.md) is in, see [`ColumnGroupAttribute`](./ColumnGroupAttribute.md).

```csharp
public class ColumnGroupInfo
```

## Public Members

| name | description |
| --- | --- |
| [ColumnGroupInfo](ColumnGroupInfo/ColumnGroupInfo.md)() | The default constructor. |
| [HeaderCssClass](ColumnGroupInfo/HeaderCssClass.md) { get; set; } | Gets or sets the CSS class of the header of the group. |
| [Hint](ColumnGroupInfo/Hint.md) { get; set; } | Gets or sets the tooltip of the header of the group, or its local text key. |
| [Id](ColumnGroupInfo/Id.md) { get; set; } | Gets or sets the id of the group, which is its path, e.g. "2026/Q1". Adjacent columns whose groups have the same id share the header. |
| [Title](ColumnGroupInfo/Title.md) { get; set; } | Gets or sets the title of the group, or its local text key. |

## See Also

* **Source:** *[ColumnGroupInfo.cs](https://github.com/serenity-is/Serenity/blob/0d3542c06896e5ab72352b0f7e0a30dcc590f63e/src/core/ComponentModel/PropertyGrid/ColumnGroupInfo.cs)*