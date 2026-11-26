# IHtmlToPdfConverter.ConvertAsync method

Converts HTML to PDF asynchronously. The default implementation calls [`Convert`](./Convert.md), a converter that does its work asynchronously, e.g. by driving a browser, should override it.

```csharp
public Task<byte[]> ConvertAsync(IHtmlToPdfOptions options, 
    CancellationToken cancellationToken = default)
```

| parameter | description |
| --- | --- |
| options | Conversion options |
| cancellationToken | The cancellation token |

## See Also

* interface [IHtmlToPdfOptions](../IHtmlToPdfOptions.md)
* interface [IHtmlToPdfConverter](../IHtmlToPdfConverter.md)