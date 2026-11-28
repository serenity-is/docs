# IAccountSessionStore.Touch method

Notes that a session is used, with the address of the client.

```csharp
public void Touch(string sessionId, DateTime lastSeen, string? ipAddress)
```

| parameter | description |
| --- | --- |
| sessionId | The ID of the session. |
| lastSeen | The time. |
| ipAddress | The address of the client, if known. |

## See Also

* interface [IAccountSessionStore](../IAccountSessionStore.md)