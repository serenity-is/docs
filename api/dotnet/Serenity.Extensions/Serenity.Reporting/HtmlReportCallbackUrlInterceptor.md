# HtmlReportCallbackUrlInterceptor class
**namespace:** *[Serenity.Reporting](../README.md#serenity.reporting-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Implementation for IReportCallbackInterceptor that uses callback report cookie to impersonate / transient grant permissions

```csharp
public class HtmlReportCallbackUrlInterceptor : IReportCallbackInterceptor
```

## Public Members

| name | description |
| --- | --- |
| [HtmlReportCallbackUrlInterceptor](HtmlReportCallbackUrlInterceptor/HtmlReportCallbackUrlInterceptor.md)(…) | Implementation for IReportCallbackInterceptor that uses callback report cookie to impersonate / transient grant permissions |
| [InterceptCallback](HtmlReportCallbackUrlInterceptor/InterceptCallback.md)(…) | Intercepts a report callback, applying impersonation and transient grants from the report auth cookie. |
| [InterceptCallbackAsync](HtmlReportCallbackUrlInterceptor/InterceptCallbackAsync.md)(…) | Intercepts a report callback, whose action is asynchronous, applying impersonation and transient grants from the report auth cookie while it runs. |

## See Also

* interface [IReportCallbackInterceptor](../../Serenity.Net.Services/Serenity.Reporting/IReportCallbackInterceptor.md)
* **Source:** *[HtmlReportCallbackUrlInterceptor.cs](https://github.com/serenity-is/Serenity/blob/9e240c8d9fe831dcec01c8307a092b8c6b962165/common-features/src/extensions/Modules/Reporting/HtmlToPdf/HtmlReportCallbackUrlInterceptor.cs)*