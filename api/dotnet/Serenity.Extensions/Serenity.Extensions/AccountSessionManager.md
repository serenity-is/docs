# AccountSessionManager class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The default [`IAccountSessionManager`](./IAccountSessionManager.md).

```csharp
public class AccountSessionManager : IAccountSessionManager
```

| parameter | description |
| --- | --- |
| options | The session options. |
| cookieOptions | The options of the sign-in cookie, for its expiration. |
| revokers | Revoke the other tokens of a user. |
| store | The store, without which the sessions are not tracked. |
| accountEvents | Tells the account event handlers. |
| timeProvider | Gives the time. |

## Public Members

| name | description |
| --- | --- |
| [AccountSessionManager](AccountSessionManager/AccountSessionManager.md)(…) | The default [`IAccountSessionManager`](./IAccountSessionManager.md). |
| virtual [IsEnabled](AccountSessionManager/IsEnabled.md) { get; } |  |
| virtual [End](AccountSessionManager/End.md)(…) |  |
| virtual [EndAll](AccountSessionManager/EndAll.md)(…) |  |
| virtual [ListActive](AccountSessionManager/ListActive.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| virtual [IdleTimeout](AccountSessionManager/IdleTimeout.md) { get; } | The time after which a session that was not used is not active, from the options or the sign-in cookie. |
| virtual [Publish](AccountSessionManager/Publish.md)(…) | Tells the account event handlers that sessions of a user ended, e.g. for the activity of the user. |

## See Also

* interface [IAccountSessionManager](./IAccountSessionManager.md)
* **Source:** *[AccountSessionManager.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/AccountSessionManager.cs)*