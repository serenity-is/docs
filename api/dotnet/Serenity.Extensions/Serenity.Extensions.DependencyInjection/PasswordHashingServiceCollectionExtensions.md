# PasswordHashingServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains the extension that registers the password hashing of this package.

```csharp
public static class PasswordHashingServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddPasswordHashing](PasswordHashingServiceCollectionExtensions/AddPasswordHashing.md)(…) | Registers the [`IPasswordHashService`](../Serenity.Extensions/IPasswordHashService.md), if there is none, so the passwords are saved with slow hashes that are hard to guess from. The IUserPasswordValidator of the application must check the passwords with the same service, else the users can't sign in after they change their passwords. |

## See Also

* **Source:** *[PasswordHashingServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/Membership/PasswordHashing/PasswordHashingServiceCollectionExtensions.cs)*