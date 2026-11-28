# DefaultElevationHandler constructor

Default implementation of [`IElevationHandler`](../../Serenity.Abstractions/IElevationHandler.md)

```csharp
public DefaultElevationHandler(IRequestContext context, IHttpContextAccessor httpContextAccessor, 
    IDataProtectionProvider dataProtectionProvider, TimeProvider? systemClock = null, 
    IUserRetrieveService? userRetriever = null)
```

| parameter | description |
| --- | --- |
| context | The request context. |
| httpContextAccessor | Gives the request, with the cookie of the token. |
| dataProtectionProvider | Protects the token. |
| systemClock | Gives the time. |
| userRetriever | Gives the current user, to tell when the user has no password to confirm, see [`NoPasswordArgument`](./NoPasswordArgument.md). |

## See Also

* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* interface [IUserRetrieveService](../../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* class [DefaultElevationHandler](../DefaultElevationHandler.md)