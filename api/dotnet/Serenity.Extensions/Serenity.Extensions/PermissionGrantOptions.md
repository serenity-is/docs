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

A key gets the most restrictive tier with a pattern that matches it, so a broad "Grantable" never loosens a stricter one, and a key that matches no pattern is HolderOnly. Without the section, everything is grantable, as before. The lists add to the tiers the permission keys declare in code with [`PermissionGrantTierAttribute`](./PermissionGrantTierAttribute.md), which [`UseDefaultTiers`](./PermissionGrantOptions/UseDefaultTiers.md) turns off.

A pattern that starts with "!" excludes the keys it matches from its tier: from the other patterns of the list, and from the tier the keys declare in code, e.g. `"HolderOnly": "Administration:*, !Administration:Translation"`, or `"SuperAdminOnly": "!Administration:Settings"` for a key that declares that tier. An excluded key gets the tier of the other lists. An exclusion only takes away what the same tier gives, so a list of exclusions alone matches nothing, and a "Grantable" list that excludes something has to include the rest, e.g. `"*, !MyModule:Secret"`.

The members of a role have its key as a permission, e.g. "Role:Board", so a "HolderOnly" or "SuperAdminOnly" pattern for it, e.g. "Role:Board" or "Role:*", decides who can add members to the role or remove them, besides the permissions of the role. Only the patterns that start with "Role:", also after a "!", match such a key: with "*", a role can still be given by who can grant its permissions. A role without a key has its name instead, which can have spaces, e.g. "Role:Site Managers", so such a pattern goes on up to the next comma, semicolon, line or pattern.

The lists are texts rather than arrays, as a settings file or an environment variable replaces a text as a whole, where the items of an array would be merged by their index.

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
| [UseDefaultTiers](PermissionGrantOptions/UseDefaultTiers.md) { get; set; } | Whether the tiers that the permission keys declare with [`PermissionGrantTierAttribute`](./PermissionGrantTierAttribute.md) apply, true by default; a key then gets the most restrictive of its declared tier and the one of these lists. Set it to false to decide every tier by these lists alone, e.g. to let administrators grant a permission that a feature declares as super admin only. |
| [GetTier](PermissionGrantOptions/GetTier.md)(…) | Gets who can grant a permission: the most restrictive tier with a pattern that matches it, else HolderOnly. (2 methods) |
| const [DefaultGrantable](PermissionGrantOptions/DefaultGrantable.md) | The grantable patterns when [`Grantable`](./PermissionGrantOptions/Grantable.md) is not set: everything. |
| const [ExcludePrefix](PermissionGrantOptions/ExcludePrefix.md) | The prefix of a pattern that excludes the keys it matches from its tier. |
| const [RoleKeyPrefix](PermissionGrantOptions/RoleKeyPrefix.md) | The prefix of the permission key that the members of a role have, e.g. "Role:Board". |
| const [SectionKey](PermissionGrantOptions/SectionKey.md) | The default section key in appsettings.json |
| static [IsRoleKey](PermissionGrantOptions/IsRoleKey.md)(…) | Whether a permission key is the one that the members of a role have, e.g. "Role:Board". |

## See Also

* **Source:** *[PermissionGrantOptions.cs](https://github.com/serenity-is/Serenity/blob/3987f0dc838122f776da5102c3da363f79935802/common-features/src/extensions/Modules/Authorization/PermissionGrantOptions.cs)*