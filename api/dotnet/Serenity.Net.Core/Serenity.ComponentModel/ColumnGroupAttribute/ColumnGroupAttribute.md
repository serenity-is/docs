# ColumnGroupAttribute constructor

Puts the column of a property in a group of columns, which has a header of its own over the headers of its columns. Adjacent columns in the same group share the header, so set it on each of them, with the same name.

```csharp
public ColumnGroupAttribute(string? name)
```

| parameter | description |
| --- | --- |
| name | The name of the group, or its path, with the names separated by slashes, if it is in other groups. It is `null` for no group. |

## Remarks

The name is also the title of the group, which can be translated with the `ColumnGroups.{Name}` key of the columns class, e.g. `Columns.Northwind.Order.ColumnGroups.Shipping`. The other properties are optional, and are only needed on one of the columns of the group.

## Examples

```csharp
[ColumnGroup("Shipping", Hint = "Where the order is sent")]
public string ShipCity { get; set; }
[ColumnGroup("Shipping")]
public string ShipCountry { get; set; }

[ColumnGroup("2026/Q1")]                        // a group in another one
[ColumnGroup("Shipping", UntilNext = true)]     // also for the columns after it
[ColumnGroup(null)]                             // not in a group, ends a prior one with UntilNext
```

## See Also

* class [ColumnGroupAttribute](../ColumnGroupAttribute.md)