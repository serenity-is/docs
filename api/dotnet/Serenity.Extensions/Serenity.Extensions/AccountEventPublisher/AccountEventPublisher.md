# AccountEventPublisher constructor

The default [`IAccountEventPublisher`](../IAccountEventPublisher.md), which fills the user of an event from its ID, who did it from the current user, and the time, IP address and user agent of the request, and tells the handlers one after another, in the request, so they can use its services, e.g. to render an email. An exception of a handler is logged.

```csharp
public AccountEventPublisher(IEnumerable<IAccountEventHandler> handlers, 
    IUserRetrieveService userRetriever, IUserAccessor userAccessor, 
    IHttpContextAccessor? httpContextAccessor = null, 
    ILogger<AccountEventPublisher>? logger = null, TimeProvider? timeProvider = null)
```

| parameter | description |
| --- | --- |
| handlers | The handlers of the events. |
| userRetriever | Gives the users from their IDs. |
| userAccessor | Gives the current user, who did it. |
| httpContextAccessor | Gives the request, for its IP address and user agent. |
| logger | Logs the exceptions of the handlers. |
| timeProvider | Gives the time. |

## See Also

* interface [IAccountEventHandler](../IAccountEventHandler.md)
* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* interface [IUserAccessor](../../../Serenity.Net.Core/Serenity.Abstractions/IUserAccessor.md)
* class [AccountEventPublisher](../AccountEventPublisher.md)