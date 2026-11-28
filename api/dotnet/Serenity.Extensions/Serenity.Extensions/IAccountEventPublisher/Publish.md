# IAccountEventPublisher.Publish method

Fills what the event leaves out, i.e. the user from its ID, who did it, when, and from where, and tells the handlers, when the unit of work is committed if one is given, so a change that is rolled back is not told.

```csharp
public void Publish(AccountEvent accountEvent, IUnitOfWork? unitOfWork = null)
```

| parameter | description |
| --- | --- |
| accountEvent | The event, with at least its kind and user ID. |
| unitOfWork | The unit of work of the change, if any. |

## See Also

* class [AccountEvent](../AccountEvent.md)
* interface [IUnitOfWork](../../../Serenity.Net.Services/Serenity.Data/IUnitOfWork.md)
* interface [IAccountEventPublisher](../IAccountEventPublisher.md)