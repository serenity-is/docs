# BasePermissionService constructor

Base permission service that provides common functionality for permission services.

```csharp
protected BasePermissionService(IUserAccessor userAccessor, IRolePermissionService rolePermissions, 
    IHttpContextItemsAccessor? httpContextItemsAccessor = null, 
    IOptions<PermissionServiceOptions>? options = null)
```

| parameter | description |
| --- | --- |
| userAccessor | User accessor |
| rolePermissions | Role permission service |
| httpContextItemsAccessor | HTTP context items accessor |
| options | The options, with the super admins. Without them, there is no super admin unless [`IsSuperAdmin`](./IsSuperAdmin.md) is overridden. |

## See Also

* interface [IUserAccessor](../../../Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md)
* interface [IRolePermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IRolePermissionService.md)
* interface [IHttpContextItemsAccessor](../../../Serenity.Net.Core/Serenity.Abstractions/IHttpContextItemsAccessor.md)
* class [PermissionServiceOptions](../PermissionServiceOptions.md)
* class [BasePermissionService](../BasePermissionService.md)