# BasePermissionService class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Base permission service that provides common functionality for permission services.

```csharp
public abstract class BasePermissionService : IPermissionService, ITransientGrantor
```

| parameter | description |
| --- | --- |
| userAccessor | User accessor |
| rolePermissions | Role permission service |
| httpContextItemsAccessor | HTTP context items accessor |
| options | The options, with the super admins. Without them, there is no super admin unless [`IsSuperAdmin`](./BasePermissionService/IsSuperAdmin.md) is overridden. |

## Public Members

| name | description |
| --- | --- |
| virtual [GetGranted](BasePermissionService/GetGranted.md)() |  |
| virtual [Grant](BasePermissionService/Grant.md)(…) |  |
| virtual [GrantAll](BasePermissionService/GrantAll.md)() |  |
| [HasPermission](BasePermissionService/HasPermission.md)(…) | Returns true if the current user has the permission. The permission may also be a logical expression with `!`, `&`, `|` and parentheses, e.g. "A&#x7C;B", in which case each permission key in it is checked separately with [`HasPermissionKey`](./BasePermissionService/HasPermissionKey.md). Override [`HasPermissionKey`](./BasePermissionService/HasPermissionKey.md) to change how a single permission key is checked, so that the checks apply to each key in an expression. |
| virtual [IsAllGranted](BasePermissionService/IsAllGranted.md)() |  |
| virtual [UndoGrant](BasePermissionService/UndoGrant.md)() |  |
| static [GetImplicitPermissions](BasePermissionService/GetImplicitPermissions.md)(…) | Gets implicit permissions defined in the application. |

## Protected Members

| name | description |
| --- | --- |
| [BasePermissionService](BasePermissionService/BasePermissionService.md)(…) | Base permission service that provides common functionality for permission services. |
| virtual [AnonymousUsersHavePermission](BasePermissionService/AnonymousUsersHavePermission.md)(…) | Checks if anonymous users have the specified permission. By default, they don't have any permission. |
| abstract [GetUserRoles](BasePermissionService/GetUserRoles.md)(…) | Gets the roles of the specified user. |
| virtual [HasImpersonationPermission](BasePermissionService/HasImpersonationPermission.md)(…) | Returns true if the provided user has the permission to impersonate as another user. Unless overridden, no user have this permission. |
| virtual [HasPermissionKey](BasePermissionService/HasPermissionKey.md)(…) | Returns true if the current user has a single permission key, e.g. not an expression. |
| virtual [IsAsterisk](BasePermissionService/IsAsterisk.md)(…) | Gets whether the specified permission is an asterisk, e.g. "*" that grants permission to all including anonymous users. |
| virtual [IsDeny](BasePermissionService/IsDeny.md)(…) | Gets whether the specified permission is "DENY", which denies access to all users including super administrators. |
| virtual [IsImpersonationPermission](BasePermissionService/IsImpersonationPermission.md)(…) | Gets whether the specified permission is an impersonation permission. By default, impersonation permissions are permissions that start with "ImpersonateAs". |
| virtual [IsQuestionMark](BasePermissionService/IsQuestionMark.md)(…) | Gets whether the specified permission is a question mark, e.g. "?" that grants permission to logged in users. |
| virtual [IsSuperAdmin](BasePermissionService/IsSuperAdmin.md)(…) | Gets whether the specified user is a super admin: one of the [`SuperAdmins`](./PermissionServiceOptions/SuperAdmins.md) when the options are given, otherwise no one. |
| virtual [IsTransientlyGranted](BasePermissionService/IsTransientlyGranted.md)(…) | Checks if the transient grantor has the specified permission. |
| virtual [IsValidKey](BasePermissionService/IsValidKey.md)(…) | Gets whether the specified permission is a valid permission key. By default, a permission key is valid if it is not null or empty. |
| virtual [SuperAdminHasPermission](BasePermissionService/SuperAdminHasPermission.md)(…) | Checks if the super admin has the specified permission. By default, super admin has all permissions. |
| abstract [UserHasPermission](BasePermissionService/UserHasPermission.md)(…) | Gets if user has the specified permission directly, not via roles. Returns null if permission is not granted or denied directly. |

## See Also

* interface [IPermissionService](../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* interface [ITransientGrantor](../../Serenity.Net.Core/Serenity.Abstractions/ITransientGrantor.md)
* **Source:** *[BasePermissionService.cs](https://github.com/serenity-is/Serenity/blob/4110a5642cc167a068e5bec7f78999a545ebb241/common-features/src/extensions/Modules/Authorization/BasePermissionService.cs)*