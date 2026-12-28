# AccountServiceCollectionExtensions.AddAccountServices method

Adds the basic services of the accounts that every application needs: the confirmation of sensitive actions (`AddElevationHandler`), the hashes of the passwords (`AddPasswordHashing`) and their rules (`AddPasswordStrengthValidator`), who can grant which permissions (`AddPermissionGrants`), the events of the accounts with their emails (`AddAccountEvents`), the page that a user who must change the password is kept to (`AddAccountSetup`), and the limit of the account requests from an address (`AddAccountRateLimiter`).

```csharp
public static IServiceCollection AddAccountServices(this IServiceCollection services)
```

| parameter | description |
| --- | --- |
| services | The service collection. |

## Remarks

To replace one of the services, register yours before calling this. The methods can also be called one by one instead. The IUserPasswordValidator of the application must check the passwords with the [`IPasswordHashService`](../../Serenity.Extensions/IPasswordHashService.md), else the users can't sign in after they change their passwords. The rate limiter needs `app.UseRateLimiter()`. If the application has a global rate limiter too, set it before this, so that both apply.

## See Also

* class [AccountServiceCollectionExtensions](../AccountServiceCollectionExtensions.md)