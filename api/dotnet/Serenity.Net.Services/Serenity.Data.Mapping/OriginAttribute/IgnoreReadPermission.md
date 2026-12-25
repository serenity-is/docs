# OriginAttribute.IgnoreReadPermission property

Set this to `true` to show the property to whoever can read the row, without the read permission of its source. By default a joined field is as protected as its source: it needs the [ReadPermission] of the source property, or the [FieldReadPermission] of the source row, unless the property has a [ReadPermission] of its own.

```csharp
public bool IgnoreReadPermission { get; set; }
```

## See Also

* class [OriginAttribute](../OriginAttribute.md)