# BaseListBehavior class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Base class for behaviors implementing [`IListBehaviorSync`](./IListBehaviorSync.md)

```csharp
public abstract class BaseListBehavior : IListBehaviorSync
```

## Public Members

| name | description |
| --- | --- |
| virtual [OnAfterExecuteQuery](BaseListBehavior/OnAfterExecuteQuery.md)(…) |  |
| virtual [OnApplyFilters](BaseListBehavior/OnApplyFilters.md)(…) |  |
| virtual [OnBeforeExecuteQuery](BaseListBehavior/OnBeforeExecuteQuery.md)(…) |  |
| virtual [OnPrepareQuery](BaseListBehavior/OnPrepareQuery.md)(…) |  |
| virtual [OnReturn](BaseListBehavior/OnReturn.md)(…) |  |
| virtual [OnValidateRequest](BaseListBehavior/OnValidateRequest.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| [BaseListBehavior](BaseListBehavior/BaseListBehavior.md)() | The default constructor. |

## See Also

* interface [IListBehaviorSync](./IListBehaviorSync.md)
* **Source:** *[BaseListBehavior.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/RequestHandlers/List/BaseListBehavior.cs)*