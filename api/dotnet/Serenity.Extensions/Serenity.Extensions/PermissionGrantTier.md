# PermissionGrantTier enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Who can grant or revoke a permission, from the least to the most restrictive, see [`PermissionGrantOptions`](./PermissionGrantOptions.md).

```csharp
public enum PermissionGrantTier
```

## Values

| name | value | description |
| --- | --- | --- |
| Grantable | `0` | Any administrator who can manage permissions, also one who does not have it. |
| HolderOnly | `1` | Only an administrator who has it, e.g. a sensitive one that should not be handed out by someone without it. |
| SuperAdminOnly | `2` | Only a super admin, e.g. the permission of managing users, so that its holders can't make others like them. |

## See Also

* **Source:** *[PermissionGrantTier.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionGrantTier.cs)*