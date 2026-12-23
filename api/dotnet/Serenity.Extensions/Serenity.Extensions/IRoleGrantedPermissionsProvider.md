# IRoleGrantedPermissionsProvider interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gives the permissions that roles grant, so that the ones who give a role can be checked to be able to grant them all, e.g. by [`IInvitationPolicy`](./IInvitationPolicy.md)s for the roles of an invitation. The application implements it with its own tables.

```csharp
public interface IRoleGrantedPermissionsProvider
```

## Members

| name | description |
| --- | --- |
| [GetGrantedPermissions](IRoleGrantedPermissionsProvider/GetGrantedPermissions.md)(…) | Gets the permission keys that any of the roles grants. |

## See Also

* **Source:** *[IRoleGrantedPermissionsProvider.cs](https://github.com/serenity-is/Serenity/blob/5deb3fc7e16635ee5c3145ce3a3ad88d1ec54c17/common-features/src/extensions/Modules/Authorization/IRoleGrantedPermissionsProvider.cs)*