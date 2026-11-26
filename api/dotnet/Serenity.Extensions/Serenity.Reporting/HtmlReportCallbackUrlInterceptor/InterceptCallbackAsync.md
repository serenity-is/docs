# HtmlReportCallbackUrlInterceptor.InterceptCallbackAsync method

Intercepts a report callback, whose action is asynchronous, applying impersonation and transient grants from the report auth cookie while it runs.

```csharp
public Task<ReportRenderResult> InterceptCallbackAsync(ReportRenderOptions renderOptions, 
    Func<ReportRenderOptions, Task<ReportRenderResult>> action)
```

| parameter | description |
| --- | --- |
| renderOptions | The render options. |
| action | The callback action. |

## Return Value

The report render result.

## See Also

* class [ReportRenderResult](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderResult.md)
* class [ReportRenderOptions](../../../Serenity.Net.Services/Serenity.Reporting/ReportRenderOptions.md)
* class [HtmlReportCallbackUrlInterceptor](../HtmlReportCallbackUrlInterceptor.md)