# Authentication &amp; Authorization

Serenity uses integrated authentication and authorization systems in the ASP.NET Core and provides some additional abstractions and helper classes to make it possible to:

- Work in environments other than web applications, 
- Free-form permission keys for fine-grained access to resources
- Declarative permissions for data manipulation and querying
- User impersonation
- Transiently granting permissions

See the following document for more information about ASP.NET Core security:

[ASP.NET Core Security Topics - Microsoft Docs](https://learn.microsoft.com/en-us/aspnet/core/security/?view=aspnetcore-10.0)

## IUserAccessor Interface

The current user in ASP.NET Core applications can be retrieved through `HttpContext.User` but accessing it directly would tie Serenity to web applications only. 

To abstract this, and make Serenity also useful for console, desktop, and other types of applications, we provide an [IUserAccessor](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md) interface. 

The default implementation for this interface uses HttpContext.User in web applications but can be implemented differently for other kinds of applications/tests.

## Security Service Abstractions

Serenity provides abstractions for permission checking (authorization), user detail retrieval, password validation, claim creation, and permission key listing. They live in the `Serenity.Abstractions` namespace:

* [IUserAccessor](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md) — access to the current user
* [IUserRetrieveService](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md) — user detail retrieval by id or username
* [IUserClaimCreator](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserClaimCreator.md) — creates a `ClaimsPrincipal` for a user
* [IUserPasswordValidator](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserPasswordValidator.md) — validates usernames / passwords
* [IPermissionService](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md) — permission checking
* [IPermissionKeyLister](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IPermissionKeyLister.md) — lists permission keys (used by the permission editor UI)
* [IRolePermissionService](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IRolePermissionService.md) — role permission queries
* [IUserProvider](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserProvider.md) — a combination of `IUserAccessor`, `IUserRetrieveService`, `IUserClaimCreator`, `IImpersonator`, `IRemoveCachedUser` and `IRemoveAll`

> Password strength rules and the related types (`IHasPassword`, `IPasswordStrengthValidator`, `PasswordValidationResult`) are covered in [Password Strength](password-strength.md).

The `Serenity.Extensions` package provides base implementations for most of these, which handle the common logic so your application only needs a small subclass:

* [BaseUserRetrieveService&lt;TRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseUserRetrieveService-1.md) — user retrieval from a `Users` table
* [BasePermissionService&lt;TUserPermissionRow, TUserRoleRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BasePermissionService-2.md) — permission checking against user/role permission tables, including `ITransientGrantor` support
* [BaseRolePermissionService&lt;TRolePermissionRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseRolePermissionService-1.md) — role permission storage
* [BasePermissionKeyLister](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BasePermissionKeyLister.md) — permission key listing from `[NestedPermissionKeys]` classes
* [BaseUserPasswordValidator&lt;TUserRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseUserPasswordValidator-1.md) — password checking, with throttling and an optional directory such as LDAP

### Base Implementations in `Serenity.Extensions`

These base classes live in the `Serenity.Extensions` package (namespace `Serenity.Extensions`) and are the recommended starting point for your app's implementations. They implement the common logic; you derive from them and override only what differs for your application. See the [Serenity.Extensions API reference](../api/dotnet/Serenity.Extensions/README.md) for the full member list.

#### [BasePermissionService&lt;TUserPermissionRow, TUserRoleRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BasePermissionService-2.md)

Handles the core `IPermissionService.HasPermission` logic: valid-key and special-key checks (`*`, `?`, `DENY`), transient grants, user role lookup, and checking permissions directly on the user and then through their roles. You only need to implement the storage-dependent parts. Common members you might override:

- `GetUserRoles(ClaimsPrincipal user)` — **abstract**; return the role keys for a user. Most implementations query a user-role table.
- `UserHasPermission(ClaimsPrincipal user, string permission)` — **abstract**; return `true`/`false` for a directly-granted/denied permission, or `null` if not assigned directly. The generic base class already reads this from `TUserPermissionRow`.
- `IsSuperAdmin(ClaimsPrincipal user)` — virtual; tells whether a user has all permissions. When the options are given
to the constructor, it checks `PermissionServiceOptions.SuperAdmins` (`PermissionService:SuperAdmins`, `"admin"` by
default, compared ignoring case, an empty list for none); without them it returns `false`, so a permission service that
overrides it keeps its own rule.
- `SuperAdminHasPermission(ClaimsPrincipal user, string permission)` — virtual, defaults to `true`; controls whether a super admin has a *specific* permission (you can restrict super admins from certain keys).
- `IsAsterisk` / `IsQuestionMark` / `IsDeny` / `IsValidKey` — virtual; customize how the special permission keys (`*`, `?`, `DENY`, empty) are treated.
- `IsImpersonationPermission` / `HasImpersonationPermission` — virtual; control which permission keys are treated as impersonation permissions and who may impersonate. `HasImpersonationPermission` gives it to the super admins by default.
- `HasPermission(string permission)` — the entry point, which accepts a permission expression and checks each key with `HasPermissionKey`. It is **not** virtual since 10.8.0, see [Permission Expressions](#permission-expressions).
- `HasPermissionKey(string permission)` — protected virtual; checks a single permission key. Override it instead of `HasPermission` so an override applies to every key of an expression.

The templates pass the options to the permission service as the last, optional constructor parameter:

```cs
public class PermissionService(ITwoLevelCache cache, ISqlConnections sqlConnections, ITypeSource typeSource,
    IUserAccessor userAccessor, IRolePermissionService rolePermissions,
    IHttpContextItemsAccessor? httpContextItemsAccessor = null,
    IOptions<PermissionServiceOptions>? options = null) :
    BasePermissionService<UserPermissionRow, UserRoleRow>(cache, sqlConnections, typeSource,
        userAccessor, rolePermissions, httpContextItemsAccessor, options)
{
}
```

```json
"PermissionService": {
  "SuperAdmins": "admin, ops"
}
```

Usernames are separated by commas, semicolons or spaces. The list is a text rather than an array, because a settings file or
an environment variable replaces a text as a whole, where the items of an array are merged by their index.

Only a super admin can create a user with one of these usernames, or rename a user to one, and nobody can sign up with one. So
create the user first, then add the username to the list.

Related caches you can tune on the generic base class: `GetUserPermissionsCacheKey`, `GetUserPermissionsCacheGroupKey`, `GetUserPermissionsCacheDuration`, and `LoadUserPermissions`.

#### [BaseRolePermissionService&lt;TRolePermissionRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseRolePermissionService-1.md)

Implements `IRolePermissionService.HasPermission(role, permission)` by loading a role's permission keys (cached) and checking membership. Common overrides:

- `LoadRolePermissions(string role)` — virtual; load the permission keys for a role (the default reads from `TRolePermissionRow`).
- `GetCacheKey` / `GetCacheGroupKey` / `GetCacheDuration` — virtual; control caching of role permissions.
- `IsValidRoleKeyOrName(string role)` — virtual; what counts as a valid role key.

#### [BasePermissionKeyLister](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BasePermissionKeyLister.md)

Implements `IPermissionKeyLister.ListPermissionKeys(includeRoles)`, enumerating permission keys from `[NestedPermissionKeys]` classes, assembly-level `PermissionAttributeBase`, and type/method/property permission attributes. Common overrides:

- `GetCacheKey` / `GetCacheDuration` / `GetCacheGroupKey` — virtual; control caching.
- `GetNestedPermissions` / `GetAssemblyPermissions` / `GetPermissionsFromType` — virtual; customize where permission keys are collected from.
- `IsPrivatePermission(string key)` — virtual; tells which keys are left out because the permission service decides them by itself and can't be granted, by default the ones that start with `ImpersonateAs`. `GetPrivatePermissions` is the older list that only holds `ImpersonateAs` itself.

#### [BaseUserRetrieveService&lt;TRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseUserRetrieveService-1.md)

Implements `IUserRetrieveService.ById` / `ByUsername` (cached) and converts a user row into an `IUserDefinition`. The main override is `ToUserDefinition(TRow user)` — see [User Definition](#userdefinition) above.

#### [BaseUserPasswordValidator&lt;TUserRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseUserPasswordValidator-1.md)

Implements `IUserPasswordValidator.Validate`. It limits the wrong passwords (see [Throttler](#throttler)), saves a new hash for the passwords of earlier
versions, and can ask a directory such as LDAP. The user row needs `IPasswordRow`, and the user definition needs `IPasswordUserDefinition`, which has the
source, the hash and the salt of the user. Common overrides:

- `CreateThrottler(string username)` — the limits for the wrong passwords.
- `HasDirectory` and `ValidateInDirectory(string username, string password)` — ask a directory. The user row also needs `IDirectoryUserRow` then. The class
  of the templates asks the `IDirectoryService` of your project, if you register one.
- `GetDefaultEmail(string username)` — the email address of a directory user who has none there. The templates have a sample domain here, so change it if you
  use a directory.
- `GetDirectoryPasswordDuration()` — how long the copy of a password is used before the directory is asked again, an hour by default.
- `UpdateDirectoryUser` / `ImportDirectoryUser` / `InsertUser` — save a user of the directory, e.g. to fill in more columns.

Serene / StartSharp applications put their (thin) implementations of these in the `Modules/Common/AppServices` folder, under the `{ProjectName}.AppServices` namespace, and register them in `Startup.cs`. In StartSharp, all of these but `IPermissionService` are in `Startup.Accounts.cs`:

```cs
services.AddSingleton<IPermissionService, AppServices.PermissionService>();
services.AddSingleton<IPermissionKeyLister, AppServices.PermissionKeyLister>();
services.AddSingleton<IRolePermissionService, AppServices.RolePermissionService>();
services.AddSingleton<IUserPasswordValidator, AppServices.UserPasswordValidator>();
services.AddUserProvider<AppServices.UserAccessor, AppServices.UserRetrieveService>();
```

`AddUserProvider` registers the `IUserAccessor` / `IUserRetrieveService` implementations you specify, tries to register a default `IUserClaimCreator` (`DefaultUserClaimCreator`), and registers the combination `IUserProvider` service.

> The same permission system decides what the client may load: form and columns scripts, local texts and the ES modules
> under the `esm` folders can require a permission, see [Dynamic Scripts](dynamic-scripts/readme.md#property-item-scripts-in-detail),
> [Filtering Local Texts by Permission](localization.md#filtering-local-texts-by-permission) and
> [ESM Access Control](static-assets.md#esm-access-control). Account actions are rate limited per client IP address, see
> [Account Rate Limiting](security.md#account-rate-limiting).

You may have a look at these sample implementations before trying to write your own.

### IUserRetrieveService and UserDefinition

`IUserRetrieveService` is used to fetch a user's definition by their ID or username. Its interface is small:

```cs
public interface IUserRetrieveService
{
    IUserDefinition? ById(string id);
    IUserDefinition? ByUsername(string username);
}
```

It is implemented in `Serenity.Extensions` by [BaseUserRetrieveService&lt;TRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseUserRetrieveService-1.md), which loads the user row from the `Users` table. The application's `UserRetrieveService` (in `Modules/Common/AppServices/UserRetrieveService.cs`, namespace `{ProjectName}.AppServices`) only needs to tell the base class how to convert a user row into a user definition:

```cs
public class UserRetrieveService(ITwoLevelCache cache, ISqlConnections sqlConnections)
    : BaseUserRetrieveService<MyRow>(cache, sqlConnections)
{
    protected override IUserDefinition ToUserDefinition(MyRow user)
    {
        return new UserDefinition
        {
            UserId = user.UserId.Value,
            Username = user.Username,
            Email = user.Email,
            UserImage = user.UserImage,
            DisplayName = user.DisplayName,
            IsActive = user.IsActive.Value,
            Source = user.Source,
            PasswordHash = user.PasswordHash,
            PasswordSalt = user.PasswordSalt,
            UpdateDate = user.UpdateDate,
            LastDirectoryUpdate = user.LastDirectoryUpdate
        };
    }
}
```

#### UserDefinition

The object returned by the retrieve service implements the [IUserDefinition](../api/dotnet/Serenity.Net.Core/Serenity/IUserDefinition.md) abstraction:

```cs
public interface IUserDefinition
{
    string Id { get; }
    string Username { get; }
    string DisplayName { get; }
    string Email { get; }
    short IsActive { get; }
}
```

The template's `UserDefinition` class (in `Modules/Common/AppServices/Models/UserDefinition.cs`) implements `IUserDefinition` and `IHasPassword`, and adds app-specific members like `UserId`, `UserImage`, `PasswordHash`, `PasswordSalt`, `Source`, `UpdateDate`, `LastDirectoryUpdate`, and `HasPassword`.

#### Caching Behavior

`BaseUserRetrieveService<TRow>` caches user definitions in the local (two-level) cache:

- Lookups are cached under `UserByID_<id>` and `UserByName_<lowercase username>` keys.
- By default there is no expiry; entries stay cached until their cache group is invalidated.
- The cache group key comes from the user row's `GenerationKey`, so cached users are cleared whenever the `Users` table generation changes.
- The base class also implements `IRemoveCachedUser` (removes a single cached user) and `IRemoveAll` (clears the whole user cache group), which Serenity calls after user records are modified.

### IUserProvider

`IUserProvider` is a combination interface that merges the user-related abstractions into one:
```cs
public interface IUserProvider : IUserAccessor, IUserRetrieveService, IUserClaimCreator,
    IImpersonator, IRemoveCachedUser, IRemoveAll
{
}
```

Its default implementation, `DefaultUserProvider`, delegates to the `IUserAccessor`, `IUserRetrieveService`, and `IUserClaimCreator` services registered in the container, and is registered by `AddUserProvider`.

The main advantage is convenience: instead of injecting all those interfaces one by one into every class that needs the current user, user lookup, claim creation, or impersonation, you inject a single `IUserProvider`:

```cs
public class SomeService(IUserProvider users)
{
    public void DoSomething()
    {
        var current = users.User;                              // IUserAccessor
        var admin = users.ByUsername("admin");                 // IUserRetrieveService
        var principal = users.CreatePrincipal("admin", "Test"); // IUserClaimCreator
        users.Impersonate(principal);                          // IImpersonator
        users.RemoveCachedUser(id, username);                  // IRemoveCachedUser
    }
}
```

> Note: `DefaultUserProvider` implements `IImpersonator`, but its impersonation methods throw if the underlying `IUserAccessor` does not implement `IImpersonator`. The template's `UserAccessor` does, so impersonation works out of the box.

### Listing users and roles (`IUserListService` / `IRoleListService`)

`IUserRetrieveService` only knows the user it is asked for, which makes a picker that lists users a query of its own.
Since 10.7.0 the abstractions package provides two list services for editors [IUserListService](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IUserListService.md)
and [IRoleListService](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IRoleListService.md), with implementations in
`Serenity.Extensions`:

| Interface | Base implementation | Options |
| --- | --- | --- |
| `IUserListService.ListUsers(UserListOptions)` | [BaseUserListService&lt;TRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseUserListService-1.md) | `ContainsText`, `SearchEmail`, `UserIds`, `Usernames`, `Take` |
| `IRoleListService.ListRoles(RoleListOptions)` | [BaseRoleListService&lt;TRow&gt;](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BaseRoleListService-1.md) | `ContainsText`, `Take` |

They **select only what a list item needs**, so nothing like a password hash is loaded, and they only give the data — the
endpoint exposing them needs its own permission. Ids and usernames are chunked (500 at a time) to stay below the
parameter limits, normalized usernames are used when the row has them, and users asked for by id or username are listed
whatever their state. `ContainsText` searches the username and the display name, and with `SearchEmail = true` the email
address, compared in its normalized form when the row has `INormalizedEmailRow`, like the username. Only set `SearchEmail` when
the user who gets the list may see the addresses. Register them with `AddUserListService` / `AddRoleListService`:

```cs
services.AddUserListService<AppServices.UserListService>();
services.AddRoleListService<AppServices.RoleListService>();
```

#### Stable role keys

Permissions are stored against a role's **key**, so a renamed role keeps its permissions when the row implements
[IRoleKeyRow](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IRoleKeyRow.md) (`RoleKeyField`). `IRoleDefinition.RoleKey`
returns it, and `role.GetKeyOrName()` returns the key, or the name when there is none — which is what the roles of a user and
the permissions of a role are stored with (the permission key is `Role:` followed by it).

Two roles can't have the same key or name, ignoring case and the spaces around it. Permissions are loaded by it, so two
roles with the same one would share them. The templates check this when a role is saved.

In StartSharp, only a user who could grant the permissions of a role can change its key, or its name when it has no key.

In the browser, `Authorization.hasPermission("Role:Board")` also works. A name with one of the characters `& | ! ( )` can't
be checked this way, as it would be read as an expression, so give such a role a key.

#### Normalized username and email

Username and email lookups used to depend on the database collation, so "Admin" and "admin" matched on SQL Server's
default collation but not on a case sensitive one. The rows implementing
[INormalizedUsernameRow](../api/dotnet/Serenity.Extensions/Serenity.Extensions/INormalizedUsernameRow.md) /
[INormalizedEmailRow](../api/dotnet/Serenity.Extensions/Serenity.Extensions/INormalizedEmailRow.md) carry a normalized copy of
these values, and `BaseUserRetrieveService.NormalizeUsername` / `NormalizeEmail` compose Unicode and fold case (including
Turkish `ı` / `İ`) to produce it:

```cs
[DisplayText("Normalized Username"), Size(100), NotNull]
public string? NormalizedUsername { get => fields.NormalizedUsername[this]; set => fields.NormalizedUsername[this] = value; }
```

The Serene and StartSharp templates add `NormalizedUsername` (unique index, not null) and `NormalizedEmail` (indexed)
columns with backfill migrations that use the SQL equivalent of the normalizer, keep them in sync in user save, sign-up and
LDAP sync, and use them for duplicate checks and login throttling. Keep them in sync in your own user save/sign-up code if
you write it yourself.

## Permission Keys

Serenity has a fine-grained user access control system that is based on free-form permission keys that are assigned to resources like navigation, pages, and service calls.

Permissions can be assigned directly to users or indirectly through assigned roles which can also have a set of permissions.

These permissions can be granted to users directly, or indirectly via their role assignments.

![Permission screen](img/permission-screen.png)

In the screen above we see the textual representations of the permission keys we talk about, but internally they correspond to the following free-form strings:

- `"Administration:AuditLog"`
- `"Administration:DataAuditLog"`
- `"Administration:DataExplorer"`
- `"Administration:EmailQueue"`
- `"Administration:Translation"`
- `"Administration:Security"`

## Declarative Permission Attributes

Serenity has several permission attributes which declaratively determine the required permission key to perform particular actions:

- [DeletePermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/DeletePermissionAttribute.md)
- [InsertPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/InsertPermissionAttribute.md)
- [ModifyPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/ModifyPermissionAttribute.md)
- [NavigationPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/NavigationPermissionAttribute.md)
- [ReadPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/ReadPermissionAttribute.md)
- [ServiceLookupPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/ServiceLookupPermissionAttribute.md)
- [UndeletePermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/UndeletePermissionAttribute.md)
- [UpdatePermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/UpdatePermissionAttribute.md)

These permission attributes are assigned to various resource types like entities:

```cs
    [ReadPermission("Administration:Security")]
    [ModifyPermission("Administration:Security")]
    [LookupScript(Permission = "Administration:Security")]
    public sealed class UserRow
    {
        // ...
    }
```

In the example above, the read, modify, and lookup permissions for the `User` entity are assigned as "`Administration:Security`".

If, for example, we wanted to assign different permissions for creating, updating, and deleting a user:

```cs
    [ReadPermission("Administration:User:Read")]
    [InsertPermission("Administration:User:Insert")]
    [UpdatePermission("Administration:User:Update")]
    [InsertPermission("Administration:User:Delete")]
    [LookupScript(Permission = "Administration:Security")]
    public sealed class UserRow
    {
        // ...
    }
```

Having the ability for fine-grained permissions does not always mean you should use them. We don't recommend defining/assigning different permissions for every type of entity and every type of action as it would make managing and maintaining them very difficult. 

The usual rule of thumb is, don't introduce a new permission key unless there is an actual need for such fine-grained control.

For example, in Serene, we assigned the `"Administration:Security"` permission for both the `User` and `Role` entities and several other operations. Before assigning them individual permission keys, you should ask yourself if there is an actual business requirement for an administrator to `manage only Roles`, while another administrator `manages only Users`. If yes, define separate permissions, if not wait until you need it.

This is the same for Insert/Update/Delete permissions. Do you need an administrator to only create users, another to only update them, and another admin to only delete them?

### History Permission

The history of the records of a row, e.g. its changes in the [audit log](../startsharp/features/data-audit-log.md),
needs the read permission of the row by default, so everyone who can open a record can see who changed what in it.
`[HistoryPermission]` sets another one, which is needed instead:

```cs
[ReadPermission("Northwind:General")]
[HistoryPermission("Northwind:Management")]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow
```

`ServiceAuthorizationExtensions.GetHistoryPermission(rowType)` gives it, and `context.AuthorizeHistory(rowType)` checks
it, for a feature that shows a history of its own.

### Field-Level Permissions

In addition to row-level permissions, you can set **field-level** permissions that control access to individual fields of a row. These are set on the row class and apply to fields that don't have their own permission:

- [FieldReadPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/FieldReadPermissionAttribute.md) — default read permission for fields.
- [FieldInsertPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/FieldInsertPermissionAttribute.md) — default insert permission for fields.
- [FieldUpdatePermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/FieldUpdatePermissionAttribute.md) — default update permission for fields.
- [FieldModifyPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/FieldModifyPermissionAttribute.md) — default modify (insert/update) permission for fields.

```cs
[ReadPermission("Administration:Security")]
[ModifyPermission("Administration:Security")]
[FieldReadPermission("Administration:Security")]
[FieldModifyPermission("Administration:Security")]
public sealed class UserRow : Row<UserRow.RowFields>, IIdRow
{
    // ...
}
```

`FieldReadPermissionAttribute` has an `ApplyToLookups` option (default `true`) that also applies the permission to fields marked with `[LookupInclude]`, the ID field, and the name field.

A joined field whose source has a read permission needs both permissions, the one of the source and the `[FieldReadPermission]`. Set a
`[ReadPermission]` on the joined field if it should have only one, or `IgnoreReadPermission = true` in its `[Origin]` to ignore the one of the
source.

A `[ModifyPermission]` on a property comes before the `FieldInsertPermission` and `FieldUpdatePermission` of its row, and an
`[InsertPermission]` or `[UpdatePermission]` on the property comes before all of them. A joined field with
[`[Origin]`](data-access/mapping.md#origin-attribute) takes the read permission of its source property, or the `[FieldReadPermission]` of
the source row.

### Registering Permission Keys

[RegisterPermissionKeyAttribute](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/RegisterPermissionKeyAttribute.md) registers a permission key without defining it in a `[NestedPermissionKeys]` class. It can be placed on an assembly or a class:

```cs
[assembly: RegisterPermissionKey("Administration:MyFeature")]
```

### Required Permission

[RequiredPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/RequiredPermissionAttribute.md) specifies the permission required to access an object such as a report:

```cs
[RequiredPermission("Administration:Reports")]
public class MyReport : IReport
{
    // ...
}
```

A report class takes the attribute from its base class if it has none. A report without the attribute is for all signed-in
users. Use `[RequiredPermission("*")]` for a report that is open to everybody.

### Implicit Permissions

[ImplicitPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/ImplicitPermissionAttribute.md) is placed on a permission key to define permissions that are **implicitly assigned** when a user/role has that permission:

```cs
public static class PermissionKeys
{
    [ImplicitPermission("Administration:Security")]
    public const string UserManagement = "Administration:UserManagement";
}
```

> Implicit permissions are currently implemented in the premium (StartSharp) application. See [Implicitly Granted Permissions](../startsharp/features/implicitly-granted-permissions.md).

### Validating Permission Grants

An administrator who can manage users and roles could grant any permission, also one the administrator did not have, and
change the account of anyone. `IPermissionGrantValidator` of Serenity.Extensions lets an application limit both, by the
`PermissionGrants` settings of [PermissionGrantOptions](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PermissionGrantOptions.md):

```json
"PermissionGrants": {
  "Grantable": "*",
  "HolderOnly": "Administration:*",
  "SuperAdminOnly": "MyModule:Secret"
}
```

| Tier | Who can grant or revoke it |
| --- | --- |
| `Grantable` | Anyone who manages permissions, also without having it. |
| `HolderOnly` | Only who has it. |
| `SuperAdminOnly` | Only a super admin. |

- The lists are permission key patterns ([PermissionPattern](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PermissionPattern.md)),
  where `*` matches any text, separated by commas, semicolons or spaces, like `SuperAdmins`.
- A key gets the most restrictive [tier](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PermissionGrantTier.md)
  whose pattern matches it, so a broad `Grantable` never loosens a stricter one. A key that matches none is `HolderOnly`.
- `Grantable` is `*` when it is not set, so without the section everything is grantable, as before. A permission is checked
  together with the ones it implies (see above).

A permission key can also declare its tier in code, next to its constant in a `[NestedPermissionKeys]` class, with
[`[PermissionGrantTier]`](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PermissionGrantTierAttribute.md), so a feature
brings the tier of its permissions with it and the settings don't have to list the permissions of every feature
([`PermissionGrantDefaults`](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PermissionGrantDefaults.md) collects the
declared tiers):

```cs
[NestedPermissionKeys]
public class PermissionKeys
{
    [DescriptionText("User, Role Management and Permissions")]
    [PermissionGrantTier(PermissionGrantTier.SuperAdminOnly)]
    public const string Security = "Administration:Security";
}
```

- The settings lists add to the declared tiers, and a key gets the most restrictive of the two, so the settings can make a
  key stricter, but not looser.
- A pattern that starts with `!` excludes the keys it matches from its tier: from the other patterns of the same list,
  and from the tier the keys declare. `"HolderOnly": "Administration:*, !Administration:Translation"` leaves the
  translations grantable, and `"SuperAdminOnly": "!Administration:Settings"` lets the holders of the settings permission
  grant it, while the other declared keys stay super admin only. An excluded key gets the tier of the other lists. An
  exclusion only takes away what its own tier gives, so a `Grantable` list that excludes something has to include the
  rest, e.g. `"*, !MyModule:Secret"`.
- The members of a role have its key as a permission, e.g. `Role:Board`, see [Stable role keys](#stable-role-keys). List it
  when your code checks the role itself: with `"SuperAdminOnly": "Role:Board"`, only a super admin can add members to that
  role or remove them, change its key, or delete it. Only patterns that start with `Role:` match a role, e.g. `Role:*` for
  all of them, also after a `!`. With other patterns like `*`, a role can be given by anyone who can grant all its
  permissions. A role without a key is listed by its name, which can have spaces, e.g. `Role:Site Managers`; put a comma
  after it when another pattern without a `:` follows. A role that `Grantable` excludes, e.g. `"*, !Role:Board"`, can only
  be given by its members.
- `UseDefaultTiers` (`true` by default) decides whether the declared tiers apply; with `"UseDefaultTiers": false` the lists
  alone decide, e.g. to let administrators grant a permission that a feature declares as super admin only. It is the same
  convention as the `UseDefault...` options of the dashboards, whose settings add to a default in code.

```cs
services.AddPermissionGrants(); // registers IPermissionGrantValidator
```

`AddAccountServices()` calls it too. New Serene projects have their own `PermissionGrantValidator` that never asks for the password
confirmation, as Serene has no page for it.

- `ValidateGrants(keys)` throws when one of the permissions that change can't be granted or revoked, and asks for the
  password confirmation of [IElevationHandler](#account-elevation) when one of them is sensitive (`IsSensitive`, i.e. not
  `Grantable` by itself or by an implied permission), also for a super admin.
- `ValidateListed(keys)` throws when one of the added keys is not one that the `IPermissionKeyLister` lists, e.g. a private
  key like `ImpersonateAs`, a marker like `*`, a typo, or a role key like `Role:Administrators`, which would give the
  permissions of a role without being a member. It applies to super admins too; a key that is no longer listed can still be
  removed, so a permission of a removed module can be cleaned up. A role key is refused even without a lister.
- `ValidateUser(user)` throws when the account of a user can't be changed: only someone who could grant all the permissions
  of the user can change the password, two-factor authentication, username, email or status of the account, or delete it, so
  a security admin can't take over the account of someone with more rights. Changing the own account is always allowed. The
  permissions of a user come from an `IUserGrantedPermissionsProvider` (and of a role from an
  `IRoleGrantedPermissionsProvider`), which the application implements, as the tables that hold them belong to it. They
  also return the keys of the roles, e.g. `Role:Board`.
- `GetDenial(key)` / `GetUserDenial(user)` return the reason instead of throwing, for pages that show the permissions that
  the current user can't grant as read-only.

The `Extensions/PermissionGrant/List` endpoint (`PermissionGrantListRequest` / `PermissionGrantListResponse`) returns the
deny list for a set of permission keys, so a page can tell which ones it can't grant without asking the validator for each.

### Special Permission Keys

[SpecialPermissionKeys](../api/dotnet/Serenity.Net.Core/Serenity/SpecialPermissionKeys.md) contains the special permission key constants:

| Constant | Value | Meaning |
| --- | --- | --- |
| `Public` | `"*"` | Grants access to everyone, including anonymous users |
| `LoggedIn` | `"?"` | Grants access to any logged-in user |
| `Deny` | `"DENY"` | Denies access to everyone; it is never granted, not even to super admins |

These are used in permission attributes and checks, e.g. `[ReadPermission("?")]` for any logged-in user.

### Permission Checks Fail Closed

Permission checks **fail closed**:

- [PermissionAttributeBase](../api/dotnet/Serenity.Net.Core/Serenity.Data/PermissionAttributeBase.md) and its subclasses (`ReadPermissionAttribute`, `ModifyPermissionAttribute`, `PageAuthorizeAttribute`, etc.) reject null, empty, or whitespace permission keys with an `ArgumentException`. A permission key is always required and is exposed as a non-nullable `Permission` string.
- Request handlers (list, retrieve, save, delete, undelete) deny access when the row declares no permission attribute for the operation, so a row without any permission is no longer implicitly public. Use `SpecialPermissionKeys.Public` (`"*"`) or `SpecialPermissionKeys.LoggedIn` (`"?"`) when access is intended. `RowFieldsBase`, `ReportRegistry`, and lookup/dynamic scripts apply the declared permission key as-is — there is no implicit `"?"` (logged in) fallback for an empty or missing key.
- Dynamic scripts, pages and endpoints also fail closed: a dynamic script without a `Permission` is denied; `PageAuthorizeAttribute` and `ServiceAuthorizeAttribute` default to `SpecialPermissionKeys.LoggedIn`; and an explicitly empty permission is treated as `SpecialPermissionKeys.Deny`. Built-in bundles and scripts are marked `SpecialPermissionKeys.Public`.
- A dynamic script that the user may not access (`/DynJS.axd/...` or `/DynamicData/...`) returns `403 Forbidden` to a logged-in user, and the same `404 Not Found` response as a missing script to an anonymous visitor, so a visitor can't tell which form, columns and lookup keys exist. Both are marked `Cache-Control: private, no-store`.
- `MockPermissions` (used in tests) denies empty and `DENY` keys as well.
- For delete, undelete, and update (save) requests, users whose access is denied receive an `EntityNotFound` validation error instead of `AccessDenied`, so a caller cannot distinguish a missing record from a forbidden one. Create requests keep `AccessDenied`, since a create cannot leak the existence of a record.

A row that should be readable by everyone needs an explicit declaration:

```cs
[ReadPermission(SpecialPermissionKeys.Public)]
[ModifyPermission(SpecialPermissionKeys.Public)]
public sealed class SomeRow : Row<SomeRow.RowFields>, IIdRow, INameRow
{
}
```

Use `SpecialPermissionKeys.LoggedIn` (`"?"`) when anonymous access should not be allowed, and `SpecialPermissionKeys.Deny` to make an entity inaccessible to everyone (e.g. a base row type that should never be exposed directly).

#### Building Module Path Permission Keys

The permission attributes have constructors that accept module and submodule segments and join them with `:` into a module path permission key:

```cs
// module + permission -> "Administration:Security"
[ReadPermission("Administration", "Security")]
public sealed class UserRow : Row<UserRow.RowFields>, IIdRow
{
    // ...
}

// module + submodule + permission -> "Administration:Security:Roles"
[ReadPermission("Administration", "Security", "Roles")]
public sealed class RoleRow : Row<RoleRow.RowFields>, IIdRow
{
    // ...
}
```

#### Undelete Permission

Undeletion can be authorized separately from deletion via [UndeletePermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/UndeletePermissionAttribute.md):

```cs
[DeletePermission("Administration:Security")]
[UndeletePermission("Administration:Security:Undelete")]
public sealed class UserRow : Row<UserRow.RowFields>, IIdRow, IIsActiveDeletedRow
{
    // ...
}
```

When a row does not declare an explicit undelete permission, the delete permission is used, falling back to the modify, then read permission (see the [Undelete Request Handler](../services/undelete_request_handler.md)). The row metadata sent to the client includes an `undeletePermission`, which the `EntityGrid` and `EntityDialog` use for their include-deleted toggle and Undelete button — see [EntityGrid CRUD](../grids/entitygrid-crud.md).

## Permission Key Definitions

Permission keys themselves are usually defined in a static class:

```cs
namespace Serene.Administration
{
    [NestedPermissionKeys]
    [DisplayText("Administration")]
    public class PermissionKeys
    {
        [DescriptionText("User, Role Management and Permissions")]
        public const string Security = "Administration:Security";

        [DescriptionText("Languages and Translations")]
        public const string Translation = "Administration:Translation";
    }
}
```

Even though this is not mandatory, it is common practice and is recommended to make it easier to access them via intelli-sense, determine their display names, and avoid typing errors.

## Authorization Attributes for Actions

To make it easy to validate permissions we provide some attributes in addition to the built-in ASP.NET `[Authorize]` attribute.

* [PageAuthorizeAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Web/PageAuthorizeAttribute.md)
* [ServiceAuthorizeAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Services/ServiceAuthorizeAttribute.md)

They have overloads that accept a *permission key* parameter, which automatically validates the permission.

Difference between the two lies in the way they handle unauthenticated access attempts. While the `[PageAuthorize]` attribute throws an exception, `[ServiceAuthorize]` provides an AJAX call-friendly service error.

There are also specialized versions of the `ServiceAuthorize` attribute that reads the permission key from the target type (usually an entity/row type) by checking a set of permission attributes, using the first one the target type has:

- [AuthorizeCreateAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Services/AuthorizeCreateAttribute.md): `Insert`, `Modify`, or `Read` permission attributes.
- [AuthorizeDeleteAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Services/AuthorizeDeleteAttribute.md): `Delete`, `Modify`, or `Read` permission attributes.
- [AuthorizeListAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Services/AuthorizeListAttribute.md): `Read` or `ServiceLookup` permission attributes. 
- [AuthorizeUpdateAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Services/AuthorizeUpdateAttribute.md): `Update`, `Modify`, or `Read` permission attributes.
- [AuthorizeUndeleteAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Services/AuthorizeUndeleteAttribute.md): `Undelete`, `Delete`, `Modify`, or `Read` permission attributes.

## Permission Expressions

A permission check (e.g. `IPermissionService.HasPermission`) normally takes a single permission key, but it can also take a
logical expression with the operators `!` (not), `&` (and), `|` (or) and parentheses:

- `"Administration:Security & Administration:Translation"` — the user must have **both**.
- `"Administration:Security | Administration:Translation"` — the user must have **either**.
- `"!Administration:Security"` — the user must **not** have the permission.
- `"(Administration:Security & Administration:Translation) | Administration:User:Read"` — grouped expressions.

[BasePermissionService](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BasePermissionService.md), which the templates'
`PermissionService` derives from, supports them out of the box: `HasPermission` passes the expression to
[PermissionExpressionParser.HasPermission](../api/dotnet/Serenity.Net.Core/Serenity.Services/PermissionExpressionParser.md),
which tokenizes it, converts the tokens to Reverse Polish Notation (shunting-yard) and evaluates them by checking each key
separately. The parsed form is cached, so repeated checks of the same expression are cheap, and a plain key is passed
to the check as is.

> **Breaking change:** `HasPermission` is no longer virtual in `BasePermissionService`. Override the new protected
> `HasPermissionKey(string permission)` instead, which is called with single keys, so an override that checks something
extra applies to each key of an expression. `HasPermissionKey` is also where the special keys (`*`, `?`, `DENY`), transient
grants, impersonation permissions and super admin checks are handled.

You can repeat `!`, so `"!!A"` means the same as `"A"`. Put an operator between two keys, as `"A B | C"` is an error. In an expression, put
a key with a space in it in double quotes, e.g. `"\"Sales Reports\" | Sales:View"` in C#.

A malformed expression, e.g. `"A|"` or `"(A"`, throws an `InvalidOperationException` whose message names the offending
expression, instead of an opaque parser failure. `PermissionExpressionParser.IsExpression(permission)` tells whether a
string is an expression, e.g. to log or validate it.

`PermissionExpressionParser.IsValid(expression)` tells whether an expression is written correctly. Check a permission that your users type
before you save it, as checking a malformed one fails for everyone it is checked for.

In StartSharp, put `[ValidatePermissionExpression]` on such a property. Both the form and the save handler then refuse a malformed value:

```cs
[ValidatePermissionExpression]
public string? ViewPermission { get => fields.ViewPermission[this]; set => fields.ViewPermission[this] = value; }
```

When you build an expression in code, pass each part through `ToOperand`. It adds the parentheses or double quotes that the part needs:

```cs
var permission = PermissionExpressionParser.ToOperand("Sales Reports") + "&" +
    PermissionExpressionParser.ToOperand("Sales:View|Sales:Edit");
// "Sales Reports"&(Sales:View|Sales:Edit)
```

If your permission service does not derive from `BasePermissionService`, decorate it with
[LogicOperatorPermissionService](../api/dotnet/Serenity.Net.Core/Serenity.Web/LogicOperatorPermissionService.md), which now
only delegates each key to the wrapped service:

```cs
services.AddSingleton<IPermissionService>(serviceProvider =>
    new LogicOperatorPermissionService(serviceProvider.GetRequiredService<MyPermissionService>()));
```

## Impersonation

- The [`IImpersonator`](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IImpersonator.md) interface and its default implementation [ImpersonatingUserAccessor](../api/dotnet/Serenity.Net.Core/Serenity.Web/ImpersonatingUserAccessor.md) class provide an option to execute an action as if another user is currently logged in.

This can be useful to call a service that requires special permissions in the context of an admin or another privileged user, while a user with a more limited set of permissions is logged in.

`ImpersonatingUserAccessor` wraps any class implementing the `IUserAccessor` interface and adds an impersonation ability to that. 

The template's `AppServices.UserAccessor` (in `Modules/Common/AppServices/UserAccessor.cs`, namespace `{ProjectName}.AppServices`) implements both `IUserAccessor` and `IImpersonator` out of the box, so no wrapping registration is required.

Then anywhere you need temporary impersonation, you should cast the `IUserAccessor` service to `IImpersonator`:

```cs
public class SomeHandler : IRequestHandler 
{
    private IUserAccessor userAccessor;

    public SomeHandler(IUserAccessor userAccessor)
    {
        this.userAccessor = userAccessor ?? 
            throw new ArgumentNullException(nameof(userAccessor));
    }

    public void SomeMethod()
    {
        var impersonator = (IImpersonator)userAccessor;

        // lets say current user is "test" here
        impersonator.Impersonate("admin");
        try 
        {
            // here current user is "admin"
            PerformSomeOperationAsAdmin();
        }
        finally
        {
            impersonator.UndoImpersonate();
        }
        // here current user becomes "test" again
    }
}
```

## Impersonation in the Same Browser

StartSharp lets an administrator sign in as another user to help them, without leaving the own account: the impersonator
confirms the own password, the pages are those of the impersonated user, and a banner at the bottom of the pages returns to
the own account and the page the impersonation began on.

- **Who can impersonate whom** is decided by the `IImpersonationPolicy`s (common-features): a denial of any wins, else at
  least one must allow it, so nobody impersonates unless a policy says so. The default policy (Pro) denies the super admins
  as targets, and lets the holders of `Impersonation:Permission` (`Administration:Impersonate` by default, a super admin only
  permission in StartSharp) impersonate the users whose permissions they could grant, so nobody gets rights they don't have.
  An application adds its own policies, e.g. a teacher who impersonates the own students, with
  `services.TryAddEnumerable(ServiceDescriptor.Singleton<IImpersonationPolicy, MyPolicy>())`. The policies are asked again at each
  request of an impersonation, which ends when they no longer allow it.
- `IImpersonationManager` asks the policies and tells whether impersonation is on (`Impersonation:Enabled`), and
  `GetDenial(impersonator, target)` returns why an impersonation is not allowed, localized. The Pro implementation also ends
  an impersonation after `Impersonation:TimeLimitMinutes` (60).
- **The security of the account** is not available while impersonating: the actions with
  [NotDuringImpersonation](../api/dotnet/Serenity.Extensions/Serenity.Extensions/NotDuringImpersonationAttribute.md) (the
  password, the two-factor authentication, the external logins, the sessions) and the actions that ask for the password are
  refused with the `RestrictedCode` (`"ImpersonationRestricted"`) code, which `ValidateNotImpersonating` throws.
- **The audit** is of the impersonator: the audit fields (`InsertUserId`, `UpdateUserId`), the capture log, the data audit
  log and the account events use `ClaimsPrincipal.GetAuditIdentifier()`, which returns the actor of the identity when there
  is one, while the permissions and the pages stay those of the impersonated user. The exception log keeps the impersonated
  user, with the impersonator in the details of the event. A soft delete (`DeleteUserId`, or `UpdateUserId` of a row
  without a delete log) records the impersonator too since 10.10.0; in 10.9.0 it wrote the impersonated user.
- **The impersonation has a session of its own** (`AccountSession.ImpersonatorUserId`), which ends with the session of the
  impersonator; `Impersonation:Enabled = false` returns the impersonators to their own accounts at their next request.
  A deactivated impersonator ends it too, the next time the session is checked, which is at most every
  `AccountSessions:ValidationMinutes` (1).
- The activity shows when it began and ended (`ImpersonationStarted` / `ImpersonationEnded`).

```json
"Impersonation": {
  "Enabled": true,
  "TimeLimitMinutes": 60
}
```

> **Breaking change:** the link of `~/Account/ImpersonateAs` and the impersonation token of the user row are removed in
> StartSharp 10.9.0; the impersonation is done with the `CanImpersonate`, `Impersonate` and `EndImpersonation` actions of
> `ImpersonationPageBase` (`services.AddImpersonation()`). See [Login As User](../startsharp/features/login-as-user.md).

The transient `IImpersonator` described above is a different feature: it runs a block of code as another user inside the
application, without a sign-in, and it does not create a session or a banner.

## Transiently Granting Permissions

Sometimes it would be better to temporarily (e.g. transiently) grant a user some permissions instead of impersonating an admin. [ITransientGrantor](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/ITransientGrantor.md) interface and its default implementation [TransientGrantingPermissionService](../api/dotnet/Serenity.Net.Core/Serenity.Web/TransientGrantingPermissionService.md) can do just that.

The template's `AppServices.PermissionService` (in `Modules/Common/AppServices/PermissionService.cs`) already has built-in transient-grant support: it derives from [BasePermissionService](../api/dotnet/Serenity.Extensions/Serenity.Extensions/BasePermissionService.md), which implements `IPermissionService` and `ITransientGrantor`. No wrapping registration is required.

Then you can use it in a similar way to impersonation:

```cs
public class SomeHandler : IRequestHandler 
{
    private IPermissionService permissions;

    public SomeHandler(IPermissionService permissions)
    {
        this.permissions = permissions ?? 
            throw new ArgumentNullException(nameof(permissions));
    }

    public void SomeMethod()
    {
        var transientGrantor = (ITransientGrantor)permissions;

        transientGrantor.Grant("Administration:Security");
        try 
        {
            // here the current user temporarily has
            // "Administration:Security" permission
            PerformSomeOperationAsAdmin();
        }
        finally
        {
            transientGrantor.UndoGrant();
        }
        // here no longer
    }
}
```

Please note that granting temporary permission is performed in memory and is not stored anywhere.

### Where a Grant or Impersonation Applies

In a web request, a transient grant or impersonation applies to that request.

Without a request, e.g. in a background task, it applies to your current async flow and the tasks you start from it. Tasks that
run at the same time don't see it.

Undo it in the same method that made it. A grant or an undo inside an `async` method that you await doesn't change anything for
its caller.

## Account Elevation

Some operations are sensitive enough that they should require the user to re-confirm their password, even when they are already signed in — a *step-up* or **elevation** requirement. Examples include linking or unlinking an account, enabling two-factor authentication, or managing users.

The feature is built on a few types in the Extensions packages:

- [RequiresElevationAttribute](../api/dotnet/Serenity.Extensions/Serenity.Web/RequiresElevationAttribute.md) (in `Serenity.Web`) — an action filter you place on a page action, a controller, or a service endpoint method. When the request has no valid elevation token, a GET request is redirected to the elevation page (`~/Account/Elevate?returnUrl=...`), and any other request throws a `RequiresElevation` `ValidationError`. A user without a password goes to the set password page instead (`~/Account/SetPassword?reason=elevate`), unless a linked external provider can confirm the action, which the elevation page offers (see below). While the user is impersonated, a GET page gets a `403` with the `ImpersonationRestricted` message, as the impersonator can't confirm the password of the impersonated user.
- [IElevationHandler](../api/dotnet/Serenity.Extensions/Serenity.Abstractions/IElevationHandler.md) (in `Serenity.Abstractions`) — the abstraction behind the feature: `AppendElevationTokenToCookies()`, `ValidateElevationToken()`, and `DeleteToken()`.
- [DefaultElevationHandler](../api/dotnet/Serenity.Extensions/Serenity.Extensions/DefaultElevationHandler.md) (in `Serenity.Extensions`) — the default implementation, which issues a token that works for 15 minutes, stored in an HttpOnly cookie. Register it with [AddElevationHandler()](../api/dotnet/Serenity.Extensions/Serenity.Extensions.DependencyInjection/ElevationServiceCollectionExtensions/AddElevationHandler.md). A missing, expired or invalid token all get the `RequiresElevation` code (`DefaultElevationHandler.RequiresElevationCode`), so a page can recognize and recover them.
- `AccountElevationPageBase` (in `Serenity.Pro.Extensions`) — a base controller that renders the page where the user enters their password to confirm access and, on success, appends the elevation token. Its `ElevationOptions` action tells what the user can confirm with (a password, and the external providers of `IExternalElevationProviders`), and `ElevateExternal` (of `OpenIdClientControllerBase`, registered by `services.AddExternalLoginElevation<TUserExternalLoginRow>()`) starts a confirmation with one.

> **Note:** The elevation UI — the `AccountElevationPageBase` controller and the page where the user re-enters their password — is provided by **Serenity.Pro.Extensions**, a premium package. This means the elevation feature is available in **StartSharp** but **not in Serene** (the free, open-source template). The `RequiresElevationAttribute` / `IElevationHandler` / `DefaultElevationHandler` base types are available generally, but in a Serene app you'd need to provide your own elevation page to use them end-to-end.

`DefaultElevationHandler` stores the identifier of the user in the elevation token as a string, so elevation works for the
applications that configure `Guid`, 64-bit or string user ids with `UserEntityOptions` (a token issued by an earlier version
with an integer id no longer validates, which does not matter as it expires in 15 minutes).

A user without a password, e.g. one who signs in with an external provider, can't confirm one. When the service is called
and the user has no password, the error carries the `NoPassword` argument
([DefaultElevationHandler.NoPasswordArgument](../api/dotnet/Serenity.Extensions/Serenity.Extensions/DefaultElevationHandler/NoPasswordArgument.md)),
which the page handles by asking the user to set a password, or to confirm with a linked provider.

On the client, the `RequiresElevation` code is handled by `addServiceErrorRecovery` of corelib, which asks the user to
confirm the action and calls the service again, once. See [Recovering From Errors](../framework/service-calls.md#recovering-from-errors).

### Confirming With an External Provider

A user who signs in with an external provider, e.g. Google, may have no password of the application. Such a user can
confirm a sensitive action by signing in again to a provider that is linked to the account, through
[IExternalElevationProviders](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IExternalElevationProviders.md):

- The provider opens in a popup, so the page keeps what is not saved and the action is done again when it is confirmed, or
  in the same window when the popup is blocked.
- The provider is asked for a new sign-in (`max_age=0`, `prompt=login`). When it tells the time of the sign-in (`auth_time`),
  the time must be within `OpenIdSettings.ElevationMaxAuthAgeSeconds` (300), and the account of the provider must be the one
  linked to the user.
- None of the built-in providers tells the time: Google, for example, has no `auth_time` in its identity tokens and reuses
  its session. A provider is offered only when its settings allow it (`OpenIdSettings:ExternalProviders:<name>:AllowElevation`), which
  trusts it without the time; the confirmation then proves that the browser is signed in to the linked account, which is
  weaker than the password. `ExternalElevation.DefaultProviders` lists the providers that report the time and need no
  setting.
- The external login feature of the application registers the providers; `ExternalElevationProvider` describes one
  (`Name`, `DisplayName`).

See [Confirming With Google Instead of the Password](../release-notes/10.9.0.md#confirming-with-google-instead-of-the-password-startsharp)
for the StartSharp setup.

To use elevation in a StartSharp application, see [Account Elevation](../startsharp/features/account-elevation.md).

## Throttler

[Throttler](../api/dotnet/Serenity.Net.Core/Serenity/Throttler.md) limits the rate of an operation — for example, allowing only a certain number of login attempts within a time window. It counts attempts in a sliding window backed by either `IMemoryCache` or `IDistributedCache`.

Construct it with a cache, a key identifying the throttled resource (e.g. a user ID), a duration, and a limit:

```cs
var throttler = new Throttler(cache.Memory,
    "SendCode:" + userId,
    TimeSpan.FromMinutes(30), 5);

if (!throttler.Check())
    throw new ValidationError("Too many attempts. Please try again later.");
```

- `Check()` records an attempt and returns `true` if it is within the limit, or `false` if the limit has been exceeded.
- `IsLimitReached()` tells whether the limit is reached without recording an attempt, e.g. before some work that you only count when it is done.
- `Reset()` clears the throttling state for the key (e.g. after a successful attempt).
- `Duration` and `Limit` are available as properties, and `CacheKey` exposes the combined cache key.

For the wrong passwords, the `UserPasswordValidator` of StartSharp and Serene uses `PasswordAttemptThrottler`, which has two of them:

- **50 attempts in 30 minutes for a username from the same address**, so someone who tries many passwords for a user is blocked, and the user can
  still sign in at another address. The addresses of an IPv6 /64 network are counted together.
- **500 attempts in 30 minutes for a username from all the addresses**, against someone who has many of them. An attempt that is over the first limit is not
  counted here, so it takes at least ten addresses to reach it. The user can't sign in either then, until the time is over.

A right password clears the count of its address and the total one. To use other limits, override `CreateThrottler` in your `UserPasswordValidator`:

```cs
protected override PasswordAttemptThrottler CreateThrottler(string username) =>
    new(Cache.Memory, username, httpContextAccessor?.HttpContext?.Connection.RemoteIpAddress, clientLimit: 20, userLimit: 200);
```

Behind a proxy or a CDN, configure the [forwarded headers](security.md#forwarded-headers). Otherwise every user has the address of the proxy, and the first limit
is for all of them.

To limit the account endpoints themselves per client IP
address, before any account logic runs, use the account rate limiter described in [Account Rate Limiting](security.md#account-rate-limiting).

The account features built on these abstractions — the sign-in policies, the account setup requirements, the account
events, the sessions and the invitations — are described in [Accounts, Sessions and Sign-in](accounts.md).