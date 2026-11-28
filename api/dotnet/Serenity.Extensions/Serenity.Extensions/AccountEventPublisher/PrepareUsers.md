# AccountEventPublisher.PrepareUsers method

Fills the user of the event from its ID, and the display name of who did it, which are read from the user retrieve service, after the transaction of the change is committed.

```csharp
protected virtual void PrepareUsers(AccountEvent accountEvent)
```

| parameter | description |
| --- | --- |
| accountEvent | The event. |

## See Also

* class [AccountEvent](../AccountEvent.md)
* class [AccountEventPublisher](../AccountEventPublisher.md)