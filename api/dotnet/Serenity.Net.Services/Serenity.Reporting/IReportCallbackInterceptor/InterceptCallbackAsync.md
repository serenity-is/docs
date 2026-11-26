# IReportCallbackInterceptor.InterceptCallbackAsync method

Intercepts ReportController Render action callbacks, whose action is asynchronous. The default implementation waits for the action in [`InterceptCallback`](./InterceptCallback.md), an interceptor should override it to await it instead.

```csharp
public Task<ReportRenderResult> InterceptCallbackAsync(ReportRenderOptions renderOptions, 
    Func<ReportRenderOptions, Task<ReportRenderResult>> action)
```

## See Also

* class [ReportRenderResult](../ReportRenderResult.md)
* class [ReportRenderOptions](../ReportRenderOptions.md)
* interface [IReportCallbackInterceptor](../IReportCallbackInterceptor.md)