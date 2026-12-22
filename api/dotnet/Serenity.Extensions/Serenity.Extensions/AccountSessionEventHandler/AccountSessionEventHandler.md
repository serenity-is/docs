# AccountSessionEventHandler constructor

Ends the sessions of a user when the account changes for security: the other sessions when the user changes the password, and all of them when an administrator sets it or a reset link does, or an administrator resets the two-factor authentication, or the username changes, as the cookies have the old one. A deactivated user is signed out by [`AccountSessionCookieValidator`](../AccountSessionCookieValidator.md).

```csharp
public AccountSessionEventHandler(IServiceProvider services, 
    IHttpContextAccessor? httpContextAccessor = null)
```

| parameter | description |
| --- | --- |
| services | Gives the [`IAccountSessionManager`](../IAccountSessionManager.md) that ends the sessions, when an event is handled, as the manager tells the account event publisher in turn, which needs this handler. |
| httpContextAccessor | Gives the current session. |

## See Also

* class [AccountSessionEventHandler](../AccountSessionEventHandler.md)