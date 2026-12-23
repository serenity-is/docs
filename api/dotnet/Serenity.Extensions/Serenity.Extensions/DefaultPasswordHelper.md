# DefaultPasswordHelper class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Finds out whether a user still has the password that the first migration of the templates gives to the admin user. Anyone can read it in the documentation. The application decides who must change it.

```csharp
public static class DefaultPasswordHelper
```

## Public Members

| name | description |
| --- | --- |
| const [DefaultPassword](DefaultPasswordHelper/DefaultPassword.md) | The default password. |
| static [IsUsedBy&lt;TUserRow&gt;](DefaultPasswordHelper/IsUsedBy.md)(…) | Gets whether a user has the default password, also if it is set again with another salt. |
| static [WarnIfInUse&lt;TUserRow&gt;](DefaultPasswordHelper/WarnIfInUse.md)(…) | Logs a warning if the first user, see SystemUserId, is active and must change the default password. |

## See Also

* **Source:** *[DefaultPasswordHelper.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Membership/PasswordValidation/DefaultPasswordHelper.cs)*