# IPermissionGrantValidator interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Checks whether the current user can grant or revoke permissions, by the [`PermissionGrantOptions`](./PermissionGrantOptions.md), and can change the account of a user, which only someone who could have granted all the permissions of the user can, so an administrator can't take over the account of someone with more rights, e.g. by setting its password.

```csharp
public interface IPermissionGrantValidator
```

## Members

| name | description |
| --- | --- |
| [IsSuperAdmin](IPermissionGrantValidator/IsSuperAdmin.md) { get; } | Whether the current user is a super admin, who can grant anything and change any account. |
| [GetDenial](IPermissionGrantValidator/GetDenial.md)(…) | Gets why the current user can't grant or revoke a permission, also checking the permissions that it implies, or null when the user can. |
| [GetDenials](IPermissionGrantValidator/GetDenials.md)(…) | Gets which of the permissions the current user can't grant or revoke, and why, see [`GetDenial`](./IPermissionGrantValidator/GetDenial.md). Use it for many permissions, as the default validator reads the permissions of the user once at most for all of them. |
| [GetUserDenial](IPermissionGrantValidator/GetUserDenial.md)(…) | Gets why the current user can't change the account of a user, e.g. its password, two-factor authentication, username, email or status, or null when the user can: the account of the current user, or of a user whose permissions the current user could have granted all. |
| [IsSensitive](IPermissionGrantValidator/IsSensitive.md)(…) | Whether a permission is sensitive: one that is not grantable by anyone who manages permissions, by itself or by a permission that it implies, which needs the user to confirm the password to grant or revoke (see [`IElevationHandler`](../Serenity.Abstractions/IElevationHandler.md)), also a super admin. |
| [ValidateGrants](IPermissionGrantValidator/ValidateGrants.md)(…) | Throws a validation error when the current user can't grant or revoke one of the permissions, or, when one of them is sensitive (see [`IsSensitive`](./IPermissionGrantValidator/IsSensitive.md)), has not confirmed the password lately, with the "RequiresElevation" code, which a page handles by asking for the password and calling the service again. |
| [ValidateListed](IPermissionGrantValidator/ValidateListed.md)(…) | Throws a validation error when one of the permissions is not one that the application lists with its IPermissionKeyLister, e.g. a private one like "ImpersonateAs" that the permission service decides by itself, a marker like "*", a role key like "Role:Administrators", which would give the permissions of a role without being a member, or a typo. It applies to super admins too. Only the permissions that are added need it, so ones that are no longer listed, e.g. of a removed module, can still be removed. |
| [ValidateUser](IPermissionGrantValidator/ValidateUser.md)(…) | Throws a validation error when the current user can't change the account of a user. |

## See Also

* **Source:** *[IPermissionGrantValidator.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Authorization/IPermissionGrantValidator.cs)*