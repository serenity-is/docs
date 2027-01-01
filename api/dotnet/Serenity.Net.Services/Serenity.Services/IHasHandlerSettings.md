# IHasHandlerSettings interface
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Optional capability for an [`IRequestContext`](./IRequestContext.md) implementation to provide [`RequestHandlerSettings`](./RequestHandlerSettings.md). When the context does not implement this interface, [`Default`](./RequestHandlerSettings/Default.md) is used.

```csharp
public interface IHasHandlerSettings
```

## Members

| name | description |
| --- | --- |
| [HandlerSettings](IHasHandlerSettings/HandlerSettings.md) { get; } | Gets the request handler settings. |

## See Also

* **Source:** *[IHasHandlerSettings.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/RequestHandlers/Handler/IHasHandlerSettings.cs)*