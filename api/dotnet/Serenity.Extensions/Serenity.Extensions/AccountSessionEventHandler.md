# AccountSessionEventHandler class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Ends the sessions of a user when the account changes for security: the other sessions when the user changes the password, and all of them when an administrator sets it or a reset link does, or an administrator resets the two-factor authentication, or the username changes, as the cookies have the old one. A deactivated user is signed out by [`AccountSessionCookieValidator`](./AccountSessionCookieValidator.md).

```csharp
public class AccountSessionEventHandler : IAccountEventHandler
```

| parameter | description |
| --- | --- |
| services | Gives the [`IAccountSessionManager`](./IAccountSessionManager.md) that ends the sessions, when an event is handled, as the manager tells the account event publisher in turn, which needs this handler. |
| httpContextAccessor | Gives the current session. |

## Public Members

| name | description |
| --- | --- |
| [AccountSessionEventHandler](AccountSessionEventHandler/AccountSessionEventHandler.md)(…) | Ends the sessions of a user when the account changes for security: the other sessions when the user changes the password, and all of them when an administrator sets it or a reset link does, or an administrator resets the two-factor authentication, or the username changes, as the cookies have the old one. A deactivated user is signed out by [`AccountSessionCookieValidator`](./AccountSessionCookieValidator.md). |
| virtual [HandleAsync](AccountSessionEventHandler/HandleAsync.md)(…) |  |

## See Also

* interface [IAccountEventHandler](./IAccountEventHandler.md)
* **Source:** *[AccountSessionEventHandler.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/AccountSessions/AccountSessionEventHandler.cs)*