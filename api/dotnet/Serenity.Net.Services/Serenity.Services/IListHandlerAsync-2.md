# IListHandlerAsync&lt;TRow,TListRequest&gt; interface
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Interface for async list request handlers with a custom list request type.

```csharp
public interface IListHandlerAsync<TRow, TListRequest> : 
    IListHandlerAsync<TRow, TListRequest, ListResponse<TRow>>
    where TRow : class, IRow, new()
    where TListRequest : ListRequest
```

| parameter | description |
| --- | --- |
| TRow | Row type |
| TListRequest | List request type |

## See Also

* interface [IListHandlerAsync&lt;TRow,TListRequest,TListResponse&gt;](./IListHandlerAsync-3.md)
* class [ListResponse&lt;T&gt;](./ListResponse-1.md)
* interface [IRow](../Serenity.Data/IRow.md)
* class [ListRequest](./ListRequest.md)
* **Source:** *[IListHandlerAsyncT2.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/RequestHandlers/List/IListHandlerAsyncT2.cs)*