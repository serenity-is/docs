# PermissionGrantValidator constructor

The default [`IPermissionGrantValidator`](../IPermissionGrantValidator.md): a permission can be granted by the tier of the [`PermissionGrantOptions`](../PermissionGrantOptions.md) that it and each permission it implies have; a super admin can grant anything. The account of a user can be changed by the user, by a super admin, or by someone who could grant all the permissions that [`IUserGrantedPermissionsProvider`](../IUserGrantedPermissionsProvider.md) gives for the user, but not by anyone else for a super admin. Only the permissions that the IPermissionKeyLister lists can be added, when there is one, and never the key of a role.

```csharp
public PermissionGrantValidator(IPermissionService permissions, IUserAccessor userAccessor, 
    IOptions<PermissionGrantOptions> grantOptions, 
    IOptions<PermissionServiceOptions> serviceOptions, IMemoryCache memoryCache, 
    ITypeSource typeSource, ITextLocalizer localizer, 
    IUserGrantedPermissionsProvider? grantedPermissions = null, 
    IPermissionKeyLister? keyLister = null, IElevationHandler? elevation = null)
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

## See Also

* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* interface [IUserAccessor](../../../Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md)
* class [PermissionGrantOptions](../PermissionGrantOptions.md)
* class [PermissionServiceOptions](../PermissionServiceOptions.md)
* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* interface [ITextLocalizer](../../../Serenity.Net.Core/Serenity/ITextLocalizer.md)
* interface [IUserGrantedPermissionsProvider](../IUserGrantedPermissionsProvider.md)
* interface [IPermissionKeyLister](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionKeyLister.md)
* interface [IElevationHandler](../../Serenity.Abstractions/IElevationHandler.md)
* class [PermissionGrantValidator](../PermissionGrantValidator.md)