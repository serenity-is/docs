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
| [ResetLink](ResetPasswordEmailModel/ResetLink.md) { get; set; } | The reset password link to include in the email. |

## See Also

* **Source:** *[ResetPasswordEmailModel.cs](https://github.com/serenity-is/Serenity/blob/95da51d246831b809a139ae4a17f0dbb007db073/common-features/src/extensions/Modules/Membership/PasswordActions/ResetPasswordEmailModel.cs)*