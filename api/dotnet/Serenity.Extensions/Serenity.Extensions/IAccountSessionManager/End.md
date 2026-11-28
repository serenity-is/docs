# IAccountSessionManager.End method

Ends a session of a user, and tells whether it did.

```csharp
public bool End(string userId, string sessionId, AccountSessionEndReason reason)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user, which the session must be of. |
| sessionId | The ID of the session. |
| reason | Why. |

## See Also

* enum [AccountSessionEndReason](../AccountSessionEndReason.md)
* interface [IAccountSessionManager](../IAccountSessionManager.md)