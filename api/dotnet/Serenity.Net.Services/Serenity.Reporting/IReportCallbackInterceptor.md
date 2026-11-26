# IReportCallbackInterceptor interface
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Abstraction for a report callback interceptor that is called by ~/Serenity.Extensions/Report/Render. This is implemented by HtmlReportCallbackUrlInterceptor to implement impersonation and transient granting during report callbacks.

```csharp
public interface IReportCallbackInterceptor
```

## Members

| name | description |
| --- | --- |
| [InterceptCallback](IReportCallbackInterceptor/InterceptCallback.md)(…) | Intercepts ReportController Render action callbacks. |
| [InterceptCallbackAsync](IReportCallbackInterceptor/InterceptCallbackAsync.md)(…) | Intercepts ReportController Render action callbacks, whose action is asynchronous. The default implementation waits for the action in [`InterceptCallback`](./IReportCallbackInterceptor/InterceptCallback.md), an interceptor should override it to await it instead. |

## See Also

* **Source:** *[IReportCallbackInterceptor.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/src/services/Reporting/IReportCallbackInterceptor.cs)*