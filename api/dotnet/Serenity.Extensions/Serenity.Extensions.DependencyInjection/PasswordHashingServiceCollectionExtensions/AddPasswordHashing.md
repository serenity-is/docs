# PasswordHashingServiceCollectionExtensions.AddPasswordHashing method

Registers the [`IPasswordHashService`](../../Serenity.Extensions/IPasswordHashService.md), if there is none, so the passwords are saved with slow hashes that are hard to guess from. The IUserPasswordValidator of the application must check the passwords with the same service, else the users can't sign in after they change their passwords.

```csharp
public static IServiceCollection AddPasswordHashing(this IServiceCollection services)
```

| parameter | description |
| --- | --- |
| services | The service collection. |

## Remarks

"Membership:PasswordHashIterations" in the settings changes how slow the hashes are.

## See Also

* class [PasswordHashingServiceCollectionExtensions](../PasswordHashingServiceCollectionExtensions.md)