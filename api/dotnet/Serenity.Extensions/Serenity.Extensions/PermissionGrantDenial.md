# PermissionGrantDenial enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Why the current user can't grant a permission, or change the account of a user, see [`IPermissionGrantValidator`](./IPermissionGrantValidator.md).

```csharp
public enum PermissionGrantDenial
```

## Values

| name | value | description |
| --- | --- | --- |
| SuperAdminOnly | `1` | Only a super admin can, e.g. a SuperAdminOnly permission, or the account of a super admin. |
| NotHeld | `2` | The current user does not have the permission, which is HolderOnly, or the user whose account it is has such a permission. |

## See Also

* **Source:** *[PermissionGrantDenial.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionGrantDenial.cs)*