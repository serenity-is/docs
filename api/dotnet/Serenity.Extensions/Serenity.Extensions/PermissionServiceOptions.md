# PermissionServiceOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options of the permission service of the application, see [`BasePermissionService`](./BasePermissionService.md), read from the "PermissionService" section of the settings.

```csharp
public class PermissionServiceOptions
```

## Public Members

| name | description |
| --- | --- |
| [PermissionServiceOptions](PermissionServiceOptions/PermissionServiceOptions.md)() | The default constructor. |
| [SuperAdmins](PermissionServiceOptions/SuperAdmins.md) { get; set; } | The usernames of the super admins, who have every permission and are the only ones who can impersonate other users, compared ignoring case, e.g. "admin, ops", separated by commas, semicolons or white space (see [`SettingsList`](./SettingsList.md)). When not set, [`DefaultSuperAdmins`](./PermissionServiceOptions/DefaultSuperAdmins.md); an empty text means no super admin. It is a text rather than an array, as a settings file or an environment variable replaces a text as a whole, where the items of an array would be merged by their index. |
| [IsSuperAdmin](PermissionServiceOptions/IsSuperAdmin.md)(…) | Checks whether a user is a super admin. |
| const [DefaultSuperAdmins](PermissionServiceOptions/DefaultSuperAdmins.md) | The super admins when [`SuperAdmins`](./PermissionServiceOptions/SuperAdmins.md) is not set: the "admin" user of the templates. |
| const [SectionKey](PermissionServiceOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[PermissionServiceOptions.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionServiceOptions.cs)*