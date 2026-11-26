# RowSelectionColumnAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Marks a property of a columns class as the column of the check boxes that select the rows of a grid, which the `GridRowSelectionMixin` of the client shows. The property is unbound, so it has no field in the row, and its name is set to [`ColumnName`](./RowSelectionColumnAttribute/ColumnName.md), so that the client tells it apart from the other columns and creates the mixin for it.

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class RowSelectionColumnAttribute : Attribute, IIntrinsicPropertyAttributeProvider
```

## Public Members

| name | description |
| --- | --- |
| [RowSelectionColumnAttribute](RowSelectionColumnAttribute/RowSelectionColumnAttribute.md)() | The default constructor. |
| virtual [PropertyAttributes](RowSelectionColumnAttribute/PropertyAttributes.md) { get; } | The property attributes applied to the row selection column. |
| const [ColumnName](RowSelectionColumnAttribute/ColumnName.md) | The name, and so the column id, a property with this attribute gets, which the client looks for. |

## See Also

* interface [IIntrinsicPropertyAttributeProvider](../Serenity.Reflection/IIntrinsicPropertyAttributeProvider.md)
* **Source:** *[RowSelectionColumnAttribute.cs](https://github.com/serenity-is/Serenity/blob/8725e499bc8d65426649c09c4b213c4b71cfc1d4/src/core/ComponentModel/Columns/RowSelectionColumnAttribute.cs)*