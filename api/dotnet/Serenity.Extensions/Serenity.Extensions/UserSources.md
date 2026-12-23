# UserSources class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The values of the source of a user, which tells where the password is checked.

```csharp
public static class UserSources
```

## Public Members

| name | description |
| --- | --- |
| const [Directory](UserSources/Directory.md) | A user of a directory, e.g. LDAP. The application only has a copy of the password. |
| const [SignUp](UserSources/SignUp.md) | A user who signed up. |
| const [Site](UserSources/Site.md) | A user that is added in the application. |

## See Also

* **Source:** *[UserSources.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Membership/PasswordValidation/UserSources.cs)*