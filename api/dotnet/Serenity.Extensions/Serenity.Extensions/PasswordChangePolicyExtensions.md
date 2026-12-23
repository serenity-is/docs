# PasswordChangePolicyExtensions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Asks the [`IPasswordChangePolicy`](./IPasswordChangePolicy.md)s whether a user can change or reset the password in the application.

```csharp
public static class PasswordChangePolicyExtensions
```

## Public Members

| name | description |
| --- | --- |
| const [PasswordChangeDeniedCode](PasswordChangePolicyExtensions/PasswordChangeDeniedCode.md) | The error code of a password change that a policy refuses. |
| static [GetPasswordChangeDenial](PasswordChangePolicyExtensions/GetPasswordChangeDenial.md)(…) | Gets why a user can't change the password here, from the first policy that refuses it, or null when the user can. (2 methods) |
| static [ValidatePasswordChange](PasswordChangePolicyExtensions/ValidatePasswordChange.md)(…) | Checks that the password of a user can be changed here, e.g. by an administrator. |

## See Also

* **Source:** *[PasswordChangePolicyExtensions.cs](https://github.com/serenity-is/Serenity/blob/3987f0dc838122f776da5102c3da363f79935802/common-features/src/extensions/Modules/Membership/PasswordActions/PasswordChangePolicyExtensions.cs)*