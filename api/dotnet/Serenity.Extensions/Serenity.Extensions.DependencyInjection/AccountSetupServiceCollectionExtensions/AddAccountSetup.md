# AccountSetupServiceCollectionExtensions.AddAccountSetup method

Adds [`AccountSetupFilter`](../../Serenity.Extensions/AccountSetupFilter.md) to the global filters, which keeps a user who must still set up the account to the page that does it, and [`PasswordChangeRequirement`](../../Serenity.Extensions/PasswordChangeRequirement.md), which requires the users whose definitions say so to change their password. Other requirements, e.g. the one of two-factor authentication, are added as [`IAccountSetupRequirement`](../../Serenity.Extensions/IAccountSetupRequirement.md)s. It can be called more than once.

```csharp
public static IServiceCollection AddAccountSetup(this IServiceCollection collection)
```

| parameter | description |
| --- | --- |
| collection | The service collection. |

## See Also

* class [AccountSetupServiceCollectionExtensions](../AccountSetupServiceCollectionExtensions.md)