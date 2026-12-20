# HandleAccessDeniedAttribute class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Answers a request of a page or a file with the status 403 and the message of the error, instead of the status 500 of an unexpected error, when its action finds out that the user lacks a permission, e.g. as it depends on the record or the report that is asked for. The other errors are left as they are.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class HandleAccessDeniedAttribute : ExceptionFilterAttribute
```

## Public Members

| name | description |
| --- | --- |
| [HandleAccessDeniedAttribute](HandleAccessDeniedAttribute/HandleAccessDeniedAttribute.md)() | The default constructor. |
| override [OnException](HandleAccessDeniedAttribute/OnException.md)(…) |  |
| static [IsAccessDenied](HandleAccessDeniedAttribute/IsAccessDenied.md)(…) | Whether an error is the one of a user who lacks a permission. |

## Remarks

Use [`PageAuthorizeAttribute`](./PageAuthorizeAttribute.md) for a permission that is known before the action. A service endpoint does not need this attribute, as it returns its errors in its response.

## See Also

* **Source:** *[HandleAccessDeniedAttribute.cs](https://github.com/serenity-is/Serenity/blob/910bade7bce61811cae25e7a5d5244e71e88249b/src/web/Mvc/Filters/HandleAccessDeniedAttribute.cs)*