# DefaultElevationHandler class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Default implementation of [`IElevationHandler`](../Serenity.Abstractions/IElevationHandler.md)

```csharp
public class DefaultElevationHandler : BaseRequestHandler, IElevationHandler
```

| parameter | description |
| --- | --- |
| context | The request context. |
| httpContextAccessor | Gives the request, with the cookie of the token. |
| dataProtectionProvider | Protects the token. |
| systemClock | Gives the time. |
| userRetriever | Gives the current user, to tell when the user has no password to confirm, see [`NoPasswordArgument`](./DefaultElevationHandler/NoPasswordArgument.md). |

## Public Members

| name | description |
| --- | --- |
| [DefaultElevationHandler](DefaultElevationHandler/DefaultElevationHandler.md)(…) | Default implementation of [`IElevationHandler`](../Serenity.Abstractions/IElevationHandler.md) |
| [AppendElevationTokenToCookies](DefaultElevationHandler/AppendElevationTokenToCookies.md)() |  |
| [DeleteToken](DefaultElevationHandler/DeleteToken.md)() |  |
| [ValidateElevationToken](DefaultElevationHandler/ValidateElevationToken.md)() |  |
| const [ElevationTokenDuration](DefaultElevationHandler/ElevationTokenDuration.md) | The duration in minutes that an elevation token remains valid. |
| const [NoPasswordArgument](DefaultElevationHandler/NoPasswordArgument.md) | The arguments of the [`RequiresElevationCode`](./DefaultElevationHandler/RequiresElevationCode.md) error for a user who has no password to confirm, e.g. one who signs in with an external provider, whom a page asks to set a password instead. |
| const [RequiresElevationCode](DefaultElevationHandler/RequiresElevationCode.md) | The error code of the validation error for a missing, expired or invalid elevation token, which a page handles by asking for the password, and calling the service again. |

## See Also

* class [BaseRequestHandler](../../Serenity.Net.Services/Serenity.Services/BaseRequestHandler.md)
* interface [IElevationHandler](../Serenity.Abstractions/IElevationHandler.md)
* **Source:** *[DefaultElevationHandler.cs](https://github.com/serenity-is/Serenity/blob/84daa5b01968b657fa77edf0ab1aa21ae5ddd65d/common-features/src/extensions/Modules/Elevation/DefaultElevationHandler.cs)*