# AccountSessionServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the sessions of the users.

```csharp
public static class AccountSessionServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountSessions](AccountSessionServiceCollectionExtensions/AddAccountSessions.md)(…) | Ties the sign-in cookies of the default cookie scheme to sessions ([`AccountSessionCookieValidator`](../Serenity.Extensions/AccountSessionCookieValidator.md)), which the users and the administrators can sign out ([`IAccountSessionManager`](../Serenity.Extensions/IAccountSessionManager.md)), and which end when the account changes for security ([`AccountSessionEventHandler`](../Serenity.Extensions/AccountSessionEventHandler.md)). The sessions are stored by an [`IAccountSessionStore`](../Serenity.Extensions/IAccountSessionStore.md) that the application registers, e.g. the one of Pro.Extensions; without one, nothing changes. See [`AccountSessionOptions`](../Serenity.Extensions/AccountSessionOptions.md). |

## See Also

* **Source:** *[AccountSessionServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/AccountSessionServiceCollectionExtensions.cs)*