# PermissionGrantOptions.GetTier method (1 of 2)

Gets who can grant a permission: the most restrictive tier with a pattern that matches it, else HolderOnly.

```csharp
public PermissionGrantTier GetTier(string permissionKey)
```

| parameter | description |
| --- | --- |
| permissionKey | The permission key. |

## Return Value

The tier.

## See Also

* enum [PermissionGrantTier](../PermissionGrantTier.md)
* class [PermissionGrantOptions](../PermissionGrantOptions.md)

---

# PermissionGrantOptions.GetTier method (2 of 2)

Gets who can grant a permission: the most restrictive of the tier it declares, unless [`UseDefaultTiers`](./UseDefaultTiers.md) is off, and the one of these lists, see [`GetTier`](./GetTier.md).

```csharp
public PermissionGrantTier GetTier(string permissionKey, 
    IReadOnlyDictionary<string, PermissionGrantTier>? defaultTiers)
```

| parameter | description |
| --- | --- |
| permissionKey | The permission key. |
| defaultTiers | The tiers the permission keys declare, see [`PermissionGrantDefaults`](../PermissionGrantDefaults.md). |

## Return Value

The tier.

## See Also

* enum [PermissionGrantTier](../PermissionGrantTier.md)
* class [PermissionGrantOptions](../PermissionGrantOptions.md)