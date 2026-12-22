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
| [PasswordHashIterations](MembershipSettings/PasswordHashIterations.md) { get; set; } | The number of rounds that the [`IPasswordHashService`](./IPasswordHashService.md) hashes a password with, 210,000 by default. More rounds make the passwords harder to guess from a stolen database, and signing in slower. When it is raised, the hash of a user is renewed at the next sign-in. |
| [RequireDigit](MembershipSettings/RequireDigit.md) { get; set; } | Whether passwords must contain a digit. |
| [RequireLowercase](MembershipSettings/RequireLowercase.md) { get; set; } | Whether passwords must contain a lowercase letter. |
| [RequireNonAlphanumeric](MembershipSettings/RequireNonAlphanumeric.md) { get; set; } | Whether passwords must contain a non-alphanumeric character. |
| [RequireUppercase](MembershipSettings/RequireUppercase.md) { get; set; } | Whether passwords must contain an uppercase letter. |
| [SaltSize](MembershipSettings/SaltSize.md) { get; set; } | The size of the salt used when hashing passwords, when there is no [`IPasswordHashService`](./IPasswordHashService.md). |
| [SignUp](MembershipSettings/SignUp.md) { get; set; } | Who can sign up, with a password or an external login: anyone (Open, the default), only the invited ones (InvitationOnly), or nobody (Closed). The sign-up page of the application follows it. |
| const [SectionKey](MembershipSettings/SectionKey.md) | Default section key for membership settings. |

## See Also

* **Source:** *[MembershipSettings.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/Membership/MembershipSettings.cs)*