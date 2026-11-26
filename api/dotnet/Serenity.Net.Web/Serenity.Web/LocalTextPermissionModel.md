# LocalTextPermissionModel class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Which permissions local text keys require, as determined once by [`LocalTextPermissionFilter`](./LocalTextPermissionFilter.md). Permissions are referred to by their index in [`Permissions`](./LocalTextPermissionModel/Permissions.md), so that the access of a user can be represented as a boolean per permission.

```csharp
public class LocalTextPermissionModel
```

| parameter | description |
| --- | --- |
| permissions | Distinct permissions referred to by gates, grants and restrictions |
| gates | Key prefixes (ending with a dot) and the permissions any of which allows the keys starting with them |
| grants | Exact keys and the permissions any of which allows them, regardless of restrictions and gates, e.g. the texts used by forms and columns |
| restrictions | Exact keys and the permissions any of which allows them, which decides for the key instead of the gates, e.g. the texts of a nested local texts class with a permission |
| alwaysInclude | Key prefixes that are always allowed |

## Public Members

| name | description |
| --- | --- |
| [LocalTextPermissionModel](LocalTextPermissionModel/LocalTextPermissionModel.md)(…) | Which permissions local text keys require, as determined once by [`LocalTextPermissionFilter`](./LocalTextPermissionFilter.md). Permissions are referred to by their index in [`Permissions`](./LocalTextPermissionModel/Permissions.md), so that the access of a user can be represented as a boolean per permission. |
| [AlwaysInclude](LocalTextPermissionModel/AlwaysInclude.md) { get; } | Key prefixes that are always allowed |
| [Gates](LocalTextPermissionModel/Gates.md) { get; } | Key prefixes and the permissions any of which allows the keys starting with them |
| [Grants](LocalTextPermissionModel/Grants.md) { get; } | Exact keys and the permissions any of which allows them, regardless of restrictions and gates |
| [Permissions](LocalTextPermissionModel/Permissions.md) { get; } | Distinct permissions referred to by gates, grants and restrictions |
| [Restrictions](LocalTextPermissionModel/Restrictions.md) { get; } | Exact keys and the permissions any of which allows them, deciding instead of the gates |
| [IsAllowed](LocalTextPermissionModel/IsAllowed.md)(…) | Returns true if a user with the granted permissions may see the key. A key is allowed when it starts with an always included prefix, or when it has a grant the user has. Otherwise its restriction decides if it has one, or else the longest gate prefix it starts with, and it is allowed when neither exists. |

## See Also

* **Source:** *[LocalTextPermissionModel.cs](https://github.com/serenity-is/Serenity/blob/9cc251ffac6efcdd52562f63af91fb0f9fa79f43/src/web/DynamicScript/LocalTextPermissions/LocalTextPermissionModel.cs)*