# EnumKeyAttribute.LazyLoadGroup property

The group of a lazy loaded enum, see [`LazyLoadInclude`](./LazyLoadInclude.md), whose types are loaded together in one chunk, like `LazyLoadInclude<"Group">` of a class. Setting it also makes the enum lazy loaded.

```csharp
public string? LazyLoadGroup { get; set; }
```

## See Also

* class [EnumKeyAttribute](../EnumKeyAttribute.md)