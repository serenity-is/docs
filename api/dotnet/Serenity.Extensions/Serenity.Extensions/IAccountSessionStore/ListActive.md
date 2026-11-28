# IAccountSessionStore.ListActive method

Lists the sessions of a user that last and were seen lately, the newest first.

```csharp
public List<AccountSession> ListActive(string userId, DateTime seenSince)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user. |
| seenSince | The time a session must have been seen since, as the cookie of one that wasn't is expired. |

## See Also

* class [AccountSession](../AccountSession.md)
* interface [IAccountSessionStore](../IAccountSessionStore.md)