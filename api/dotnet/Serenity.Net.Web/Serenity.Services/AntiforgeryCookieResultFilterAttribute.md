# AntiforgeryCookieResultFilterAttribute class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Appends the anti forgery token as a `CSRF-TOKEN` cookie to the response, so that AJAX calls can read it client side and send it as a header.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class AntiforgeryCookieResultFilterAttribute : ResultFilterAttribute
```

| parameter | description |
| --- | --- |
| antiforgery | The antiforgery service. |

## Public Members

| name | description |
| --- | --- |
| [AntiforgeryCookieResultFilterAttribute](AntiforgeryCookieResultFilterAttribute/AntiforgeryCookieResultFilterAttribute.md)(…) | Appends the anti forgery token as a `CSRF-TOKEN` cookie to the response, so that AJAX calls can read it client side and send it as a header. |
| override [OnResultExecuting](AntiforgeryCookieResultFilterAttribute/OnResultExecuting.md)(…) |  |

## Remarks

Initializes a new instance of the [`AntiforgeryCookieResultFilterAttribute`](./AntiforgeryCookieResultFilterAttribute.md) class.

## See Also

* **Source:** *[AntiforgeryCookieResultFilter.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/src/web/Mvc/Antiforgery/AntiforgeryCookieResultFilter.cs)*