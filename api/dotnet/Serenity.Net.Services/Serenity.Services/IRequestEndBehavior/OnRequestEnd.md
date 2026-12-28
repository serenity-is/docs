# IRequestEndBehavior.OnRequestEnd method

Called when a handler ends

```csharp
public void OnRequestEnd(object handler, bool succeeded)
```

| parameter | description |
| --- | --- |
| handler | The [`ISaveRequestHandler`](../ISaveRequestHandler.md), [`IDeleteRequestHandler`](../IDeleteRequestHandler.md) or [`IUndeleteRequestHandler`](../IUndeleteRequestHandler.md) |
| succeeded | Whether the request is processed without an exception |

## See Also

* interface [IRequestEndBehavior](../IRequestEndBehavior.md)