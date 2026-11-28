# IAccountSessionStore.End method

Ends a session that lasts, and tells whether it did.

```csharp
public bool End(string sessionId, AccountSessionEndReason reason, DateTime endedDate)
```

| parameter | description |
| --- | --- |
| sessionId | The ID of the session. |
| reason | Why. |
| endedDate | The time. |

## See Also

* enum [AccountSessionEndReason](../AccountSessionEndReason.md)
* interface [IAccountSessionStore](../IAccountSessionStore.md)