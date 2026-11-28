# AccountSetupServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register what users must do before using the application.

```csharp
public static class AccountSetupServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountSetup](AccountSetupServiceCollectionExtensions/AddAccountSetup.md)(…) | Adds [`AccountSetupFilter`](../Serenity.Extensions/AccountSetupFilter.md) to the global filters, which keeps a user who must still set up the account to the page that does it, and [`PasswordChangeRequirement`](../Serenity.Extensions/PasswordChangeRequirement.md), which requires the users whose definitions say so to change their password. Other requirements, e.g. the one of two-factor authentication, are added as [`IAccountSetupRequirement`](../Serenity.Extensions/IAccountSetupRequirement.md)s. It can be called more than once. |

## See Also

* **Source:** *[AccountSetupServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/bc55e087b36b831879f7bcdcc119e10a798d0edb/common-features/src/extensions/Modules/AccountSetup/AccountSetupServiceCollectionExtensions.cs)*