# AccountEventPublisher.PrepareRequest method

Fills what the request tells: who did it, from the claims of the current user, when, and from where. It doesn't read the database, as it is called in the transaction of the change.

```csharp
protected virtual void PrepareRequest(AccountEvent accountEvent)
```

| parameter | description |
| --- | --- |
| accountEvent | The event. |

## See Also

* class [AccountEvent](../AccountEvent.md)
* class [AccountEventPublisher](../AccountEventPublisher.md)