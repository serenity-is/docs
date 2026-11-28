# PasswordSignInPolicyExtensions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Asks the [`IPasswordSignInPolicy`](./IPasswordSignInPolicy.md)s whether a user can sign in with the password.

```csharp
public static class PasswordSignInPolicyExtensions
```

## Public Members

| name | description |
| --- | --- |
| const [PasswordSignInDeniedCode](PasswordSignInPolicyExtensions/PasswordSignInDeniedCode.md) | The error code of a sign-in with the password that a policy refuses. |
| static [GetPasswordSignInDenial](PasswordSignInPolicyExtensions/GetPasswordSignInDenial.md)(…) | Gets why a user can't sign in with the password, from the first policy that refuses it, or null when the user can, e.g. after the password is checked. |
| static [ValidatePasswordSignIn](PasswordSignInPolicyExtensions/ValidatePasswordSignIn.md)(…) | Throws a validation error with the [`PasswordSignInDeniedCode`](./PasswordSignInPolicyExtensions/PasswordSignInDeniedCode.md) code when a user can't sign in with the password, see [`GetPasswordSignInDenial`](./PasswordSignInPolicyExtensions/GetPasswordSignInDenial.md). |

## See Also

* **Source:** *[PasswordSignInPolicyExtensions.cs](https://github.com/serenity-is/Serenity/blob/768f3e85c9e24e8cb00f2510123bd87d08298854/common-features/src/extensions/Modules/Membership/PasswordSignIn/PasswordSignInPolicyExtensions.cs)*