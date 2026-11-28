# AccountPasswordActionsPageBase&lt;TUserRow&gt;.PublishPasswordChanged method

Tells the account event handlers, e.g. the one that emails the user, that the password of a user was changed, when the transaction is committed, if there is an [`IAccountEventPublisher`](../IAccountEventPublisher.md).

```csharp
protected virtual void PublishPasswordChanged(IUnitOfWork uow, string? userId)
```

| parameter | description |
| --- | --- |
| uow | The unit of work of the change. |
| userId | The ID of the user. |

## See Also

* interface [IUnitOfWork](../../../Serenity.Net.Services/Serenity.Data/IUnitOfWork.md)
* class [AccountPasswordActionsPageBase&lt;TUserRow&gt;](../AccountPasswordActionsPageBase-1.md)