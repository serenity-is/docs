# LocalTextPermissionOptions class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Options for filtering the local texts sent to the client by the permissions of the current user.

```csharp
public class LocalTextPermissionOptions
```

## Public Members

| name | description |
| --- | --- |
| [LocalTextPermissionOptions](LocalTextPermissionOptions/LocalTextPermissionOptions.md)() | The default constructor. |
| [AlwaysInclude](LocalTextPermissionOptions/AlwaysInclude.md) { get; set; } | Local text key prefixes that are always sent, regardless of permissions, e.g. ["Db.Northwind."] to opt out a group of texts from filtering. |
| [Enabled](LocalTextPermissionOptions/Enabled.md) { get; set; } | When true, local text packages sent to the client only contain the texts the current user may see. The texts of a row ("Db.{LocalTextPrefix}.") require its ReadPermission (denied when it has none), the texts of a form or columns type require the permission of its script, the texts of an enum require its RequiredPermission (or ReadPermission) attribute, or when it has none, are only sent when a form or columns script the user can access uses that enum, the texts of a NestedLocalTexts class with a Permission require that permission, and permission key texts require [`PermissionTextsPermission`](./LocalTextPermissionOptions/PermissionTextsPermission.md). Texts used by the forms and columns the user can access are always sent, as are texts that don't belong to any of these, like "Controls.", "Dialogs.", "Pages.", "Validation." or "Site." texts. Defaults to false. |
| [PermissionTextsPermission](LocalTextPermissionOptions/PermissionTextsPermission.md) { get; set; } | Permission required for the texts of permission keys ("Permission."), which are only needed by permission editors. Defaults to LoggedIn. |
| [Restrict](LocalTextPermissionOptions/Restrict.md) { get; set; } | Local text key prefixes and the permission they require, e.g. { "Site.MyModule.": "MyModule:General" }, for texts that can't have a NestedLocalTexts class with a Permission, like ones that only exist in JSON files. Texts used by the forms and columns the user can access are still sent. |
| [UnfilteredPermission](LocalTextPermissionOptions/UnfilteredPermission.md) { get; set; } | Users with this permission get all texts, as if filtering was disabled. For example "?" only filters the texts sent to anonymous users, which is simpler, and still hides the application structure from visitors that are not logged in. Combine permissions with "&#x7C;" and "&amp;" when needed. Null by default, e.g. all users are filtered. |
| const [SectionKey](LocalTextPermissionOptions/SectionKey.md) | Default section key for these options |

## See Also

* **Source:** *[LocalTextPermissionOptions.cs](https://github.com/serenity-is/Serenity/blob/8b1deef9d2e9bd4dbbb9edcc592c19b9e565953f/src/web/DynamicScript/LocalTextPermissions/LocalTextPermissionOptions.cs)*