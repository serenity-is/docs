# BasePermissionService.IsSuperAdmin method

Gets whether the specified user is a super admin: one of the [`SuperAdmins`](../PermissionServiceOptions/SuperAdmins.md) when the options are given, otherwise no one.

```csharp
protected virtual bool IsSuperAdmin(ClaimsPrincipal user)
```

| parameter | description |
| --- | --- |
| user | User |

## See Also

* class [BasePermissionService](../BasePermissionService.md)