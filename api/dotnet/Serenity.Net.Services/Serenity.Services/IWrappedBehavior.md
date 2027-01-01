# IWrappedBehavior interface
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Interface for behaviors that wrap another behavior to adapt it between synchronous and asynchronous variants. Exposes the inner behavior so framework code can check whether it implements additional interfaces (e.g. [`ISaveExceptionBehavior`](./ISaveExceptionBehavior.md)).

```csharp
public interface IWrappedBehavior
```

## Members

| name | description |
| --- | --- |
| [WrappedBehavior](IWrappedBehavior/WrappedBehavior.md) { get; } | Gets the wrapped (inner) behavior. |

## See Also

* **Source:** *[IWrappedBehavior.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/RequestHandlers/Behavior/IWrappedBehavior.cs)*