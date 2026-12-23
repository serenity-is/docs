# BaseUserPasswordValidator&lt;TUserRow&gt; constructor

Base user password validator. It limits the wrong passwords, renews the hashes of earlier versions, and can also ask a directory, e.g. LDAP, whose users are added to the application when they sign in for the first time.

```csharp
protected BaseUserPasswordValidator(ITwoLevelCache cache, ISqlConnections sqlConnections, 
    IUserRetrieveService userRetriever, IPasswordHashService passwordHash, ILogger? log = null, 
    IOptions<PermissionServiceOptions>? permissionOptions = null, 
    IOptions<UserEntityOptions>? userEntityOptions = null, 
    IHttpContextAccessor? httpContextAccessor = null)
```

| parameter | description |
| --- | --- |
| TUserRow | User row type |
| cache | Cache |
| sqlConnections | SQL connections |
| userRetriever | User retrieve service |
| passwordHash | Password hash service |
| log | Logger |
| permissionOptions | The permission options, with the super admins |
| userEntityOptions | The user options, with the user that the users of the directory are inserted by |
| httpContextAccessor | HTTP context accessor, for the address of the client. Without it, the attempts are counted as if they are all from the same address. |

## Remarks

The IUserRetrieveService must return users that implement [`IPasswordUserDefinition`](../IPasswordUserDefinition.md). The username is the name field of the row. To use a directory, override [`HasDirectory`](./HasDirectory.md) and [`ValidateInDirectory`](./ValidateInDirectory.md), and implement [`IDirectoryUserRow`](../IDirectoryUserRow.md) in the row.

## See Also

* interface [ITwoLevelCache](../../../Serenity.Net.Core/Serenity.Abstractions/ITwoLevelCache.md)
* interface [ISqlConnections](../../../Serenity.Net.Services/Serenity.Data/ISqlConnections.md)
* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* interface [IPasswordHashService](../IPasswordHashService.md)
* class [PermissionServiceOptions](../PermissionServiceOptions.md)
* class [UserEntityOptions](../../../Serenity.Net.Services/Serenity.Data/UserEntityOptions.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)