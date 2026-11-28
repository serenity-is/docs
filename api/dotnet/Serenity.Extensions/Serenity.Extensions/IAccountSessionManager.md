# IAccountSessionManager interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Lists and ends the sessions of the users, see [`IAccountSessionStore`](./IAccountSessionStore.md). Ending sessions tells the account event handlers (SessionsRevoked), and, but for a new sign-in that replaces the others, revokes the other tokens of the user too ([`IAccountTokenRevoker`](./IAccountTokenRevoker.md)).

```csharp
public interface IAccountSessionManager
```

## Members

| name | description |
| --- | --- |
| [IsEnabled](IAccountSessionManager/IsEnabled.md) { get; } | Whether the sessions are tracked, i.e. they are enabled and there is a store. |
| [End](IAccountSessionManager/End.md)(…) | Ends a session of a user, and tells whether it did. |
| [EndAll](IAccountSessionManager/EndAll.md)(…) | Ends the sessions of a user, but one, and tells how many it ended. |
| [ListActive](IAccountSessionManager/ListActive.md)(…) | Lists the active sessions of a user, the newest first. |

## See Also

* **Source:** *[IAccountSessionManager.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/IAccountSessionManager.cs)*