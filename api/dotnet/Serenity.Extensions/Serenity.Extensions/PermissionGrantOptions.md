# PermissionGrantOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Who can grant or revoke which permissions, read from the "PermissionGrants" section of the settings, as a list of permission key patterns (see [`PermissionPattern`](./PermissionPattern.md)) for each [`PermissionGrantTier`](./PermissionGrantTier.md), separated by commas, semicolons or white space (see [`SettingsList`](./SettingsList.md)), e.g.

```csharp
"PermissionGrants": {
  "Grantable": "*",
  "HolderOnly": "Administration:*",
  "SuperAdminOnly": "Administration:Security, Administration:Credentials"
}
```

A key gets the most restrictive tier with a pattern that matches it, so a broad "Grantable" never loosens a stricter one, and a key that matches no pattern is HolderOnly. Without the section, everything is grantable, as before. The lists are texts rather than arrays, as a settings file or an environment variable replaces a text as a whole, where the items of an array would be merged by their index.

```csharp
public class PermissionGrantOptions
```

## Public Members

| name | description |
| --- | --- |
| [PermissionGrantOptions](PermissionGrantOptions/PermissionGrantOptions.md)() | The default constructor. |
| [Grantable](PermissionGrantOptions/Grantable.md) { get; set; } | The patterns of the permissions that any administrator who can manage permissions can grant, also one who does not have them. When not set, [`DefaultGrantable`](./PermissionGrantOptions/DefaultGrantable.md); an empty text means none. |
| [HolderOnly](PermissionGrantOptions/HolderOnly.md) { get; set; } | The patterns of the permissions that only an administrator who has them can grant. |
| [SuperAdminOnly](PermissionGrantOptions/SuperAdminOnly.md) { get; set; } | The patterns of the permissions that only a super admin can grant. |
| [GetTier](PermissionGrantOptions/GetTier.md)(…) | Gets who can grant a permission: the most restrictive tier with a pattern that matches it, else HolderOnly. |
| const [DefaultGrantable](PermissionGrantOptions/DefaultGrantable.md) | The grantable patterns when [`Grantable`](./PermissionGrantOptions/Grantable.md) is not set: everything. |
| const [SectionKey](PermissionGrantOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[PermissionGrantOptions.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionGrantOptions.cs)*