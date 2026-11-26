# IReport.GetDataAsync method

Returns the data for the report asynchronously. The default implementation calls [`GetData`](./GetData.md), a report that gets its data asynchronously, e.g. from a database or a service, should override it.

```csharp
public Task<object?> GetDataAsync(CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| cancellationToken | The cancellation token. |

## Return Value

The report data.

## See Also

* interface [IReport](../IReport.md)