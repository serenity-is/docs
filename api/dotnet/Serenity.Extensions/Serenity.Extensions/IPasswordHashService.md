# IPasswordHashService interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Hashes the passwords of the users, and checks a password against the hash of a user. When it is registered, see `AddPasswordHashing`, the password pages of this package write the hashes with it, so the IUserPasswordValidator of the application must check them with it too.

```csharp
public interface IPasswordHashService
```

## Members

| name | description |
| --- | --- |
| [Hash](IPasswordHashService/Hash.md)(…) | Hashes a password, with a new random salt each time. |
| [Verify](IPasswordHashService/Verify.md)(…) | Checks a password against the values of the user. It takes about the same time for a user without a password, or when there is no user, whose values are given as null, so the time doesn't tell which users there are. |

## See Also

* **Source:** *[IPasswordHashService.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/Membership/PasswordHashing/IPasswordHashService.cs)*