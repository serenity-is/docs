# PasswordHashService class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The default [`IPasswordHashService`](./IPasswordHashService.md), which makes the hashes with PasswordHasher of ASP.NET Core (PBKDF2 with HMAC-SHA512), see [`PasswordHashIterations`](./MembershipSettings/PasswordHashIterations.md). It also checks the hashes of the earlier versions (SHA512), and asks to hash the password again for them.

```csharp
public class PasswordHashService : IPasswordHashService
```

## Public Members

| name | description |
| --- | --- |
| [PasswordHashService](PasswordHashService/PasswordHashService.md)(…) | Creates a new instance. |
| [Hash](PasswordHashService/Hash.md)(…) |  |
| [Verify](PasswordHashService/Verify.md)(…) |  |
| const [SaltInHash](PasswordHashService/SaltInHash.md) | The value of the salt column for a hash that has its salt in it, as the column can't be empty. |

## Protected Members

| name | description |
| --- | --- |
| virtual [CalculateLegacyHash](PasswordHashService/CalculateLegacyHash.md)(…) | Calculates the hash that the earlier versions saved for a password. |

## See Also

* interface [IPasswordHashService](./IPasswordHashService.md)
* **Source:** *[PasswordHashService.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/Membership/PasswordHashing/PasswordHashService.cs)*