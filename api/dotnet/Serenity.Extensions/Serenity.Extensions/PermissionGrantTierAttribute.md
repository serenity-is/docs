# PermissionGrantTierAttribute class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Declares who can grant or revoke a permission by default, on the constant of its key in a NestedPermissionKeysAttribute class, so a feature brings the tier of its permissions with it instead of each application listing them in the "PermissionGrants" settings, e.g.

```csharp
[DescriptionText("Schedule reports without limits")]
[PermissionGrantTier(PermissionGrantTier.SuperAdminOnly)]
public const string ScheduleUnlimited = "Reports:ScheduleUnlimited";
```

The settings lists add to these tiers, and the most restrictive one applies, see [`UseDefaultTiers`](./PermissionGrantOptions/UseDefaultTiers.md).

```csharp
[AttributeUsage(AttributeTargets.Field)]
public sealed class PermissionGrantTierAttribute : Attribute
```

| parameter | description |
| --- | --- |
| tier | The tier of the permission. |

## Public Members

| name | description |
| --- | --- |
| [PermissionGrantTierAttribute](PermissionGrantTierAttribute/PermissionGrantTierAttribute.md)(…) | Declares who can grant or revoke a permission by default, on the constant of its key in a NestedPermissionKeysAttribute class, so a feature brings the tier of its permissions with it instead of each application listing them in the "PermissionGrants" settings, e.g. |
| [Tier](PermissionGrantTierAttribute/Tier.md) { get; } | The tier of the permission. |

## See Also

* **Source:** *[PermissionGrantTierAttribute.cs](https://github.com/serenity-is/Serenity/blob/477edfa8094d780d2ea63ad7a6d97dd960eb6218/common-features/src/extensions/Modules/Authorization/PermissionGrantTierAttribute.cs)*