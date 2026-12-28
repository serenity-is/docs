# AccountServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Dependency injection extensions for the basic services of the accounts

```csharp
public static class AccountServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountServices](AccountServiceCollectionExtensions/AddAccountServices.md)(…) | Adds the basic services of the accounts that every application needs: the confirmation of sensitive actions (`AddElevationHandler`), the hashes of the passwords (`AddPasswordHashing`) and their rules (`AddPasswordStrengthValidator`), who can grant which permissions (`AddPermissionGrants`), the events of the accounts with their emails (`AddAccountEvents`), the page that a user who must change the password is kept to (`AddAccountSetup`), and the limit of the account requests from an address (`AddAccountRateLimiter`). |

## See Also

* **Source:** *[AccountServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/61fb9157a52d9008152d2ccd29b1dce41c513259/common-features/src/extensions/Modules/Membership/AccountServiceCollectionExtensions.cs)*