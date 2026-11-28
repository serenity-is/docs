# IAccountSessionManager.EndAll method

Ends the sessions of a user, but one, and tells how many it ended.

```csharp
public int EndAll(string userId, AccountSessionEndReason reason, string? exceptSessionId = null)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user. |
| reason | Why. |
| exceptSessionId | The session that goes on, e.g. the current one, if any. |

## See Also

* enum [AccountSessionEndReason](../AccountSessionEndReason.md)
* interface [IAccountSessionManager](../IAccountSessionManager.md)