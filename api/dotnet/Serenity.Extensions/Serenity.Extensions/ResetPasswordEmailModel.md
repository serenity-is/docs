# ResetPasswordEmailModel class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The model for the reset password email.

```csharp
public class ResetPasswordEmailModel
```

## Public Members

| name | description |
| --- | --- |
| [ResetPasswordEmailModel](ResetPasswordEmailModel/ResetPasswordEmailModel.md)() | The default constructor. |
| [DisplayName](ResetPasswordEmailModel/DisplayName.md) { get; set; } | The display name of the user. |
| [LinkHours](ResetPasswordEmailModel/LinkHours.md) { get; set; } | The hours that the link works, see `ResetPasswordTokenLifetime` of the page. |
| [Links](ResetPasswordEmailModel/Links.md) { get; set; } | The links of the users with the email address, more than one when they share it. |
| [ResetLink](ResetPasswordEmailModel/ResetLink.md) { get; set; } | The reset password link to include in the email, which is the first one of [`Links`](./ResetPasswordEmailModel/Links.md). |

## See Also

* **Source:** *[ResetPasswordEmailModel.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/Membership/PasswordActions/ResetPasswordEmailModel.cs)*