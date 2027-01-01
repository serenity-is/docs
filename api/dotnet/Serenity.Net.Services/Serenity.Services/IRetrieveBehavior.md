# IRetrieveBehavior interface
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Marker interface for retrieve behaviors that can be used as a mixin within a RetrieveRequestHandler lifecycle.

```csharp
public interface IRetrieveBehavior
```

## Remarks

All retrieve behaviors should implement either [`IRetrieveBehaviorSync`](./IRetrieveBehaviorSync.md) or [`IRetrieveBehaviorAsync`](./IRetrieveBehaviorAsync.md), not this interface directly.

## See Also

* **Source:** *[IRetrieveBehavior.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/RequestHandlers/Retrieve/IRetrieveBehavior.cs)*