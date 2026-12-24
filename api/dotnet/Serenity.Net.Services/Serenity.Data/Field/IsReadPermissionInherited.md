# Field.IsReadPermissionInherited property

Gets whether [`ReadPermission`](./ReadPermission.md) is only the one of the source of a joined field, see [`OriginAttribute`](../../Serenity.Data.Mapping/OriginAttribute.md), as neither the field nor its row has one for it. Unlike a permission of its own, it doesn't open the field to a user who only has the lookup permission of the row.

```csharp
public bool IsReadPermissionInherited { get; }
```

## See Also

* class [Field](../Field.md)