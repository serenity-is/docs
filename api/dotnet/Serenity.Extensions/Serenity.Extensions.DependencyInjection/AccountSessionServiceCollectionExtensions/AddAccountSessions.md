# AccountSessionServiceCollectionExtensions.AddAccountSessions method

Ties the sign-in cookies of the default cookie scheme to sessions ([`AccountSessionCookieValidator`](../../Serenity.Extensions/AccountSessionCookieValidator.md)), which the users and the administrators can sign out ([`IAccountSessionManager`](../../Serenity.Extensions/IAccountSessionManager.md)), and which end when the account changes for security ([`AccountSessionEventHandler`](../../Serenity.Extensions/AccountSessionEventHandler.md)). The sessions are stored by an [`IAccountSessionStore`](../../Serenity.Extensions/IAccountSessionStore.md) that the application registers, e.g. the one of Pro.Extensions; without one, it is only checked that the user of the cookie is still active, see [`AddSignInCookieValidation`](./AddSignInCookieValidation.md). See [`AccountSessionOptions`](../../Serenity.Extensions/AccountSessionOptions.md).

```csharp
public static IServiceCollection AddAccountSessions(this IServiceCollection collection)
```

| parameter | description |
| --- | --- |
| collection | The services. |

## See Also

* class [AccountSessionServiceCollectionExtensions](../AccountSessionServiceCollectionExtensions.md)