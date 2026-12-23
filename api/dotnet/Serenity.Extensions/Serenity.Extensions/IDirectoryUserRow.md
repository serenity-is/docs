# IDirectoryUserRow interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A user row that can have the users of a directory, e.g. LDAP, see [`BaseUserPasswordValidator`](./BaseUserPasswordValidator-1.md).

```csharp
public interface IDirectoryUserRow
```

## Members

| name | description |
| --- | --- |
| [LastDirectoryUpdateField](IDirectoryUserRow/LastDirectoryUpdateField.md) { get; } | The field for the time when the user was last updated from the directory. |
| [SourceField](IDirectoryUserRow/SourceField.md) { get; } | The field for the source of the user, see [`UserSources`](./UserSources.md). |

## See Also

* **Source:** *[IDirectoryUserRow.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Membership/PasswordValidation/IDirectoryUserRow.cs)*