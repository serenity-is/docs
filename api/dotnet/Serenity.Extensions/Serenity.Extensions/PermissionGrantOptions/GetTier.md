# PermissionGrantOptions.GetTier method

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