# PermissionGrantOptions.UseDefaultTiers property

Whether the tiers that the permission keys declare with [`PermissionGrantTierAttribute`](../PermissionGrantTierAttribute.md) apply, true by default; a key then gets the most restrictive of its declared tier and the one of these lists. Set it to false to decide every tier by these lists alone, e.g. to let administrators grant a permission that a feature declares as super admin only.

```csharp
public bool UseDefaultTiers { get; set; }
```

## See Also

* class [PermissionGrantOptions](../PermissionGrantOptions.md)