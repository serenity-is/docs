# IAccountSessionStore.EndAll method

Ends the sessions of a user that last, but one, and tells how many it ended.

```csharp
public int EndAll(string userId, AccountSessionEndReason reason, DateTime endedDate, 
    string? exceptSessionId = null)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user. |
| reason | Why. |
| endedDate | The time. |
| exceptSessionId | The session that goes on, e.g. the current one, if any. |

## See Also

* enum [AccountSessionEndReason](../AccountSessionEndReason.md)
* interface [IAccountSessionStore](../IAccountSessionStore.md)