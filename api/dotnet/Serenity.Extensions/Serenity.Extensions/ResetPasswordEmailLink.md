# ResetPasswordEmailLink class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The link of a user in the reset password email.

```csharp
public class ResetPasswordEmailLink
```

## Public Members

| name | description |
| --- | --- |
| [ResetPasswordEmailLink](ResetPasswordEmailLink/ResetPasswordEmailLink.md)() | The default constructor. |
| [ResetLink](ResetPasswordEmailLink/ResetLink.md) { get; set; } | The reset password link of the user. |
| [Username](ResetPasswordEmailLink/Username.md) { get; set; } | The username, which tells the links apart when several users share the email address. |

## See Also

* **Source:** *[ResetPasswordEmailLink.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/Membership/PasswordActions/ResetPasswordEmailLink.cs)*