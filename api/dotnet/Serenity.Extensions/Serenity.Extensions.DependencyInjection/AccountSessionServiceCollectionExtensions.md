# AccountSessionServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the sessions of the users.

```csharp
public static class AccountSessionServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountSessions](AccountSessionServiceCollectionExtensions/AddAccountSessions.md)(…) | Ties the sign-in cookies of the default cookie scheme to sessions ([`AccountSessionCookieValidator`](../Serenity.Extensions/AccountSessionCookieValidator.md)), which the users and the administrators can sign out ([`IAccountSessionManager`](../Serenity.Extensions/IAccountSessionManager.md)), and which end when the account changes for security ([`AccountSessionEventHandler`](../Serenity.Extensions/AccountSessionEventHandler.md)). The sessions are stored by an [`IAccountSessionStore`](../Serenity.Extensions/IAccountSessionStore.md) that the application registers, e.g. the one of Pro.Extensions; without one, it is only checked that the user of the cookie is still active, see [`AddSignInCookieValidation`](./AccountSessionServiceCollectionExtensions/AddSignInCookieValidation.md). See [`AccountSessionOptions`](../Serenity.Extensions/AccountSessionOptions.md). |
| static [AddSignInCookieValidation](AccountSessionServiceCollectionExtensions/AddSignInCookieValidation.md)(…) | Signs out the sign-in cookies of the default cookie scheme whose user is deactivated, deleted, or has another username now, as a cookie works by itself otherwise until it expires. [`AddAccountSessions`](./AccountSessionServiceCollectionExtensions/AddAccountSessions.md) includes it. |

## See Also

* **Source:** *[AccountSessionServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/AccountSessions/AccountSessionServiceCollectionExtensions.cs)*