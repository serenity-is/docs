# ITwoFactorStatus interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Tells whether a user has two-factor authentication, for the features that don't depend on its implementation, e.g. a sign-in policy that lets a user with it sign in with the password.

```csharp
public interface ITwoFactorStatus
```

## Members

| name | description |
| --- | --- |
| [IsActiveFor](ITwoFactorStatus/IsActiveFor.md)(…) | Returns true if two-factor authentication is active for the given user. |

## See Also

* **Source:** *[ITwoFactorStatus.cs](https://github.com/serenity-is/Serenity/blob/bc55e087b36b831879f7bcdcc119e10a798d0edb/common-features/src/extensions/Modules/Membership/PasswordSignIn/ITwoFactorStatus.cs)*