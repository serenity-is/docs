# IPasswordUserDefinition interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A user definition that has what the password of the user is checked with, see [`BaseUserPasswordValidator`](./BaseUserPasswordValidator-1.md).

```csharp
public interface IPasswordUserDefinition : IUserDefinition
```

## Members

| name | description |
| --- | --- |
| [LastDirectoryUpdate](IPasswordUserDefinition/LastDirectoryUpdate.md) { get; } | When the user, and the copy of the password, was last updated from the directory. |
| [PasswordHash](IPasswordUserDefinition/PasswordHash.md) { get; } | The hash of the password. |
| [PasswordSalt](IPasswordUserDefinition/PasswordSalt.md) { get; } | The salt of the hash. |
| [Source](IPasswordUserDefinition/Source.md) { get; } | The source of the user, see [`UserSources`](./UserSources.md). |

## See Also

* interface [IUserDefinition](../../Serenity.Net.Core/Serenity/IUserDefinition.md)
* **Source:** *[IPasswordUserDefinition.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Membership/PasswordValidation/IPasswordUserDefinition.cs)*