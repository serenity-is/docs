# AccountSessionManager.Publish method

Tells the account event handlers that sessions of a user ended, e.g. for the activity of the user.

```csharp
protected virtual void Publish(string userId, AccountSessionEndReason reason, int count)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user. |
| reason | Why. |
| count | How many. |

## See Also

* enum [AccountSessionEndReason](../AccountSessionEndReason.md)
* class [AccountSessionManager](../AccountSessionManager.md)