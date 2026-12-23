# BaseUserPasswordValidator&lt;TUserRow&gt; class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Base user password validator. It limits the wrong passwords, renews the hashes of earlier versions, and can also ask a directory, e.g. LDAP, whose users are added to the application when they sign in for the first time.

```csharp
public abstract class BaseUserPasswordValidator<TUserRow> : IUserPasswordValidator
    where TUserRow : class, IRow, IIdRow, INameRow, IPasswordRow, new()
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

## Public Members

| name | description |
| --- | --- |
| virtual [Validate](BaseUserPasswordValidator-1/Validate.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| [BaseUserPasswordValidator](BaseUserPasswordValidator-1/BaseUserPasswordValidator.md)(…) | Base user password validator. It limits the wrong passwords, renews the hashes of earlier versions, and can also ask a directory, e.g. LDAP, whose users are added to the application when they sign in for the first time. |
| [Cache](BaseUserPasswordValidator-1/Cache.md) { get; } | Gets the cache. |
| virtual [HasDirectory](BaseUserPasswordValidator-1/HasDirectory.md) { get; } | Gets whether there is a directory. Without one, the copy of a password is the password. Default is false. |
| [Log](BaseUserPasswordValidator-1/Log.md) { get; } | Gets the logger. |
| [PasswordHash](BaseUserPasswordValidator-1/PasswordHash.md) { get; } | Gets the password hash service. |
| [SqlConnections](BaseUserPasswordValidator-1/SqlConnections.md) { get; } | Gets the SQL connections. |
| [UserRetriever](BaseUserPasswordValidator-1/UserRetriever.md) { get; } | Gets the user retrieve service. |
| virtual [CreateThrottler](BaseUserPasswordValidator-1/CreateThrottler.md)(…) | Creates the throttler that limits the wrong passwords. By default, there can be 50 in 30 minutes for a user from the same address, and 500 from all of them. |
| virtual [GetDefaultEmail](BaseUserPasswordValidator-1/GetDefaultEmail.md)(…) | Gets the email address for a user of the directory that has none there. Default is null. |
| virtual [GetDirectoryPasswordDuration](BaseUserPasswordValidator-1/GetDirectoryPasswordDuration.md)() | Gets how long the copy of a password is used without asking the directory again. Default is an hour. |
| virtual [ImportDirectoryUser](BaseUserPasswordValidator-1/ImportDirectoryUser.md)(…) | Adds a user of the directory who signs in for the first time. |
| virtual [InsertUser](BaseUserPasswordValidator-1/InsertUser.md)(…) | Inserts a user. An ID that isn't an identity column is a new one if it is a Guid. Override it to give another type of ID. |
| virtual [RenewHash](BaseUserPasswordValidator-1/RenewHash.md)(…) | Saves a new hash for the right password of a user, whose hash is one of an earlier version, or has fewer rounds than the settings. It is not a change of the password, so nobody is told about it. |
| virtual [UpdateDirectoryUser](BaseUserPasswordValidator-1/UpdateDirectoryUser.md)(…) | Updates a user, and the copy of the password, from the directory. |
| virtual [ValidateExistingUser](BaseUserPasswordValidator-1/ValidateExistingUser.md)(…) | Validates the password of a user that the application knows. |
| virtual [ValidateFirstTimeUser](BaseUserPasswordValidator-1/ValidateFirstTimeUser.md)(…) | Validates the password of a user that the application doesn't know, who can only be in the directory. |
| virtual [ValidateInDirectory](BaseUserPasswordValidator-1/ValidateInDirectory.md)(…) | Checks a password in the directory. It is only called when there is one, see [`HasDirectory`](./BaseUserPasswordValidator-1/HasDirectory.md). An exception means that the directory can't be reached. |

## Remarks

The IUserRetrieveService must return users that implement [`IPasswordUserDefinition`](./IPasswordUserDefinition.md). The username is the name field of the row. To use a directory, override [`HasDirectory`](./BaseUserPasswordValidator-1/HasDirectory.md) and [`ValidateInDirectory`](./BaseUserPasswordValidator-1/ValidateInDirectory.md), and implement [`IDirectoryUserRow`](./IDirectoryUserRow.md) in the row.

## See Also

* interface [IUserPasswordValidator](../../Serenity.Net.Core/Serenity.Abstractions/IUserPasswordValidator.md)
* interface [IRow](../../Serenity.Net.Services/Serenity.Data/IRow.md)
* interface [IIdRow](../../Serenity.Net.Services/Serenity.Data/IIdRow.md)
* interface [INameRow](../../Serenity.Net.Services/Serenity.Data/INameRow.md)
* interface [IPasswordRow](../../Serenity.Net.Services/Serenity.Data/IPasswordRow.md)
* **Source:** *[BaseUserPasswordValidator.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Membership/PasswordValidation/BaseUserPasswordValidator.cs)*