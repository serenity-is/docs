# AccountSessionManager constructor

The default [`IAccountSessionManager`](../IAccountSessionManager.md).

```csharp
public AccountSessionManager(IOptionsMonitor<AccountSessionOptions> options, 
    IOptionsMonitor<CookieAuthenticationOptions> cookieOptions, 
    IEnumerable<IAccountTokenRevoker> revokers, IAccountSessionStore? store = null, 
    IAccountEventPublisher? accountEvents = null, TimeProvider? timeProvider = null)
```

| parameter | description |
| --- | --- |
| options | The session options. |
| cookieOptions | The options of the sign-in cookie, for its expiration. |
| revokers | Revoke the other tokens of a user. |
| store | The store, without which the sessions are not tracked. |
| accountEvents | Tells the account event handlers. |
| timeProvider | Gives the time. |

## See Also

* class [AccountSessionOptions](../AccountSessionOptions.md)
* interface [IAccountTokenRevoker](../IAccountTokenRevoker.md)
* interface [IAccountSessionStore](../IAccountSessionStore.md)
* interface [IAccountEventPublisher](../IAccountEventPublisher.md)
* class [AccountSessionManager](../AccountSessionManager.md)