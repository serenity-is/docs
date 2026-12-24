# PermissionGrantValidator class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The default [`IPermissionGrantValidator`](./IPermissionGrantValidator.md): a permission can be granted by the tier of the [`PermissionGrantOptions`](./PermissionGrantOptions.md) that it and each permission it implies have; a super admin can grant anything. The account of a user can be changed by the user, by a super admin, or by someone who could grant all the permissions that [`IUserGrantedPermissionsProvider`](./IUserGrantedPermissionsProvider.md) gives for the user, but not by anyone else for a super admin. Only the permissions that the IPermissionKeyLister lists can be added, when there is one, and never the key of a role.

```csharp
public class PermissionGrantValidator : IPermissionGrantValidator
```

| parameter | description |
| --- | --- |
| permissions | The permission service, for the permissions of the current user. |
| userAccessor | Gives the current user. |
| grantOptions | The rules of who can grant what. |
| serviceOptions | The options of the permission service, with the super admins. |
| memoryCache | The cache of the implicit permissions. |
| typeSource | The types, for the implicit permissions. |
| localizer | The localizer of the messages. |
| grantedPermissions | Gives the permissions of a user, without which only super admins are protected. |
| keyLister | Lists the permissions that can be added, without which any key can, other than the key of a role. |
| elevation | Checks that the user confirmed the password lately, for the sensitive permissions, without which it is not asked for. |

## Public Members

| name | description |
| --- | --- |
| [PermissionGrantValidator](PermissionGrantValidator/PermissionGrantValidator.md)(…) | The default [`IPermissionGrantValidator`](./IPermissionGrantValidator.md): a permission can be granted by the tier of the [`PermissionGrantOptions`](./PermissionGrantOptions.md) that it and each permission it implies have; a super admin can grant anything. The account of a user can be changed by the user, by a super admin, or by someone who could grant all the permissions that [`IUserGrantedPermissionsProvider`](./IUserGrantedPermissionsProvider.md) gives for the user, but not by anyone else for a super admin. Only the permissions that the IPermissionKeyLister lists can be added, when there is one, and never the key of a role. |
| [IsSuperAdmin](PermissionGrantValidator/IsSuperAdmin.md) { get; } |  |
| [GetDenial](PermissionGrantValidator/GetDenial.md)(…) |  |
| [GetDenials](PermissionGrantValidator/GetDenials.md)(…) |  |
| [GetUserDenial](PermissionGrantValidator/GetUserDenial.md)(…) |  |
| [IsSensitive](PermissionGrantValidator/IsSensitive.md)(…) |  |
| [ValidateGrants](PermissionGrantValidator/ValidateGrants.md)(…) |  |
| [ValidateListed](PermissionGrantValidator/ValidateListed.md)(…) |  |
| [ValidateUser](PermissionGrantValidator/ValidateUser.md)(…) |  |

## See Also

* interface [IPermissionGrantValidator](./IPermissionGrantValidator.md)
* **Source:** *[PermissionGrantValidator.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Authorization/PermissionGrantValidator.cs)*