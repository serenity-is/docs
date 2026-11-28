# PasswordGrantPolicyExtensions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Asks the [`IPasswordSignInPolicy`](./IPasswordSignInPolicy.md)s and the [`IPasswordGrantPolicy`](./IPasswordGrantPolicy.md)s whether a user can get a token with the password, e.g. the password grant of a token endpoint.

```csharp
public static class PasswordGrantPolicyExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [GetPasswordGrantDenial](PasswordGrantPolicyExtensions/GetPasswordGrantDenial.md)(…) | Gets why a user can't get a token with the password, from the first policy that refuses it, or null when the user can, after the password is checked. The sign-in policies are asked first, as anything that refuses a sign-in with the password refuses a token too. |

## See Also

* **Source:** *[PasswordGrantPolicyExtensions.cs](https://github.com/serenity-is/Serenity/blob/bc55e087b36b831879f7bcdcc119e10a798d0edb/common-features/src/extensions/Modules/Membership/PasswordSignIn/PasswordGrantPolicyExtensions.cs)*