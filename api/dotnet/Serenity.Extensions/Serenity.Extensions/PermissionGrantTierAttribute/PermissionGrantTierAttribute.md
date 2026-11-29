# PermissionGrantTierAttribute constructor

Declares who can grant or revoke a permission by default, on the constant of its key in a NestedPermissionKeysAttribute class, so a feature brings the tier of its permissions with it instead of each application listing them in the "PermissionGrants" settings, e.g.

```csharp
[DescriptionText("Schedule reports without limits")]
[PermissionGrantTier(PermissionGrantTier.SuperAdminOnly)]
public const string ScheduleUnlimited = "Reports:ScheduleUnlimited";
```

The settings lists add to these tiers, and the most restrictive one applies, see [`UseDefaultTiers`](../PermissionGrantOptions/UseDefaultTiers.md).

```csharp
public PermissionGrantTierAttribute(PermissionGrantTier tier)
```

| parameter | description |
| --- | --- |
| tier | The tier of the permission. |

## See Also

* enum [PermissionGrantTier](../PermissionGrantTier.md)
* class [PermissionGrantTierAttribute](../PermissionGrantTierAttribute.md)