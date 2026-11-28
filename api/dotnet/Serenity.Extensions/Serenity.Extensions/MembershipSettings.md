# MembershipSettings class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Settings for membership.

```csharp
public class MembershipSettings
```

## Public Members

| name | description |
| --- | --- |
| [MembershipSettings](MembershipSettings/MembershipSettings.md)() | The default constructor. |
| [MinPasswordLength](MembershipSettings/MinPasswordLength.md) { get; set; } | The minimum required password length. |
| [RequireDigit](MembershipSettings/RequireDigit.md) { get; set; } | Whether passwords must contain a digit. |
| [RequireLowercase](MembershipSettings/RequireLowercase.md) { get; set; } | Whether passwords must contain a lowercase letter. |
| [RequireNonAlphanumeric](MembershipSettings/RequireNonAlphanumeric.md) { get; set; } | Whether passwords must contain a non-alphanumeric character. |
| [RequireUppercase](MembershipSettings/RequireUppercase.md) { get; set; } | Whether passwords must contain an uppercase letter. |
| [SaltSize](MembershipSettings/SaltSize.md) { get; set; } | The size of the salt used when hashing passwords. |
| [SignUp](MembershipSettings/SignUp.md) { get; set; } | Who can sign up, with a password or an external login: anyone (Open, the default), only the invited ones (InvitationOnly), or nobody (Closed). The sign-up page of the application follows it. |
| const [SectionKey](MembershipSettings/SectionKey.md) | Default section key for membership settings. |

## See Also

* **Source:** *[MembershipSettings.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Membership/MembershipSettings.cs)*