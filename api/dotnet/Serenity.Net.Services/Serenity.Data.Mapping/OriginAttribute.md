# OriginAttribute class
**namespace:** *[Serenity.Data.Mapping](../README.md#serenity.data.mapping-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Specifies that this column belongs to another table.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = false)]
public class OriginAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [OriginAttribute](OriginAttribute/OriginAttribute.md)(…) | Initializes a new instance of the [`OriginAttribute`](./OriginAttribute.md) class. (2 constructors) |
| [IgnoreReadPermission](OriginAttribute/IgnoreReadPermission.md) { get; set; } | Set this to `true` to show the property to whoever can read the row, without the read permission of its source. By default a joined field is as protected as its source: it needs the [ReadPermission] of the source property, or the [FieldReadPermission] of the source row, unless the property has a [ReadPermission] of its own. |
| [Join](OriginAttribute/Join.md) { get; } | Gets the join alias or the property name of the field to read join alias from via LeftJoin attribute. |
| [Property](OriginAttribute/Property.md) { get; set; } | Gets or sets the property. |

## See Also

* **Source:** *[OriginAttribute.cs](https://github.com/serenity-is/Serenity/blob/d05eb83cd9af39c0511fdccf6f13ed4455e53cb1/src/services/Data/Mapping/OriginAttribute.cs)*