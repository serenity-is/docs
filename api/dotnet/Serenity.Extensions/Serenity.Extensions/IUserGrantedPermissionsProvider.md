# IUserGrantedPermissionsProvider interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gives the permissions that a user is granted, from the roles and the user's own grants, without the revoked ones, so that [`IPermissionGrantValidator`](./IPermissionGrantValidator.md) can tell whether the current user could have granted them all before changing the account of the user, e.g. its password. The application implements it with its own tables.

```csharp
public interface IUserGrantedPermissionsProvider
```

## Members

| name | description |
| --- | --- |
| [GetGrantedPermissions](IUserGrantedPermissionsProvider/GetGrantedPermissions.md)(…) | Gets the permission keys that a user is granted. |

## See Also

* **Source:** *[IUserGrantedPermissionsProvider.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/IUserGrantedPermissionsProvider.cs)*