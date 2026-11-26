# RowActionsColumnAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Marks a property of a columns class as the column of the buttons that open the menu of the actions of each row, which the `RowActionsMixin` of Serenity.Pro.Extensions shows. It places the column where the property is, instead of the mixin adding it at an edge of the grid. The property is unbound, so it has no field in the row, and it must be named [`ColumnName`](./RowActionsColumnAttribute/ColumnName.md), so that the client tells it apart from the other columns.

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class RowActionsColumnAttribute : Attribute, IIntrinsicPropertyAttributeProvider
```

## Public Members

| name | description |
| --- | --- |
| [RowActionsColumnAttribute](RowActionsColumnAttribute/RowActionsColumnAttribute.md)() | The default constructor. |
| virtual [PropertyAttributes](RowActionsColumnAttribute/PropertyAttributes.md) { get; } | The property attributes applied to the row actions column. |
| const [ColumnName](RowActionsColumnAttribute/ColumnName.md) | The name a property with this attribute must have, which the client looks for. |

## See Also

* interface [IIntrinsicPropertyAttributeProvider](../Serenity.Reflection/IIntrinsicPropertyAttributeProvider.md)
* **Source:** *[RowActionsColumnAttribute.cs](https://github.com/serenity-is/Serenity/blob/9655de582f30c04635fddf7c9c8ee6114db6b40e/src/core/ComponentModel/Columns/RowActionsColumnAttribute.cs)*