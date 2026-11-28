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

* **Source:** *[IRoleGrantedPermissionsProvider.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Authorization/IRoleGrantedPermissionsProvider.cs)*