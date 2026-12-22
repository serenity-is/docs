# AccountSessionCookieValidator constructor

Ties the sign-in cookies to the sessions of the users ([`IAccountSessionStore`](../IAccountSessionStore.md)): a sign-in starts a session, whose ID the cookie has as a claim; the session is checked at most every [`ValidationMinutes`](../AccountSessionOptions/ValidationMinutes.md), and a cookie of a session that ended, or of a user (or an impersonator) who is no longer active, is signed out; a sign-out ends the session. A cookie of before the sessions gets one when it is checked. Without a store, or when the sessions are turned off, it is only checked that the user of the cookie, and the impersonator, are still active and have the same username. [`AccountSessionCookieSetup`](../AccountSessionCookieSetup.md) calls it from the events of the cookie scheme.

```csharp
public AccountSessionCookieValidator(IOptionsMonitor<AccountSessionOptions> options, 
    IUserRetrieveService userRetriever, IAccountSessionManager sessions, 
    IAccountSessionStore? store = null, ILogger<AccountSessionCookieValidator>? logger = null, 
    TimeProvider? timeProvider = null)
```

| parameter | description |
| --- | --- |
| options | The session options. |
| userRetriever | Gives the users. |
| sessions | Ends the other sessions of a user, for SignOutOthers. |
| store | The store, without which the sessions are not tracked. |
| logger | Logs the errors of the store, which don't fail the requests. |
| timeProvider | Gives the time. |

## See Also

* class [AccountSessionOptions](../AccountSessionOptions.md)
* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* interface [IAccountSessionManager](../IAccountSessionManager.md)
* interface [IAccountSessionStore](../IAccountSessionStore.md)
* class [AccountSessionCookieValidator](../AccountSessionCookieValidator.md)