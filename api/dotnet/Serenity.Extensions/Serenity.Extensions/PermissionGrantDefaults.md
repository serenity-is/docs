# PermissionGrantDefaults class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Collects the tiers that the permission keys declare with [`PermissionGrantTierAttribute`](./PermissionGrantTierAttribute.md), in the NestedPermissionKeysAttribute classes and the classes nested in them.

```csharp
public static class PermissionGrantDefaults
```

## Public Members

| name | description |
| --- | --- |
| static [Collect](PermissionGrantDefaults/Collect.md)(…) | Collects the tiers the permission keys declare. A key declared more than once gets the most restrictive tier. |
| static [Get](PermissionGrantDefaults/Get.md)(…) | Gets the tiers the permission keys declare, from the cache, which keeps them for the lifetime of the application. |

## See Also

* **Source:** *[PermissionGrantDefaults.cs](https://github.com/serenity-is/Serenity/blob/477edfa8094d780d2ea63ad7a6d97dd960eb6218/common-features/src/extensions/Modules/Authorization/PermissionGrantDefaults.cs)*