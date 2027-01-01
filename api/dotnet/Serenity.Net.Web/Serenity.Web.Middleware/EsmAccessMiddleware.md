# EsmAccessMiddleware class
**namespace:** *[Serenity.Web.Middleware](../README.md#serenity.web.middleware-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Middleware that serves the files under `esm` folders only to users who may load them, see [`EsmAccessControlOptions`](../Serenity.Web/EsmAccessControlOptions.md). It must be placed before the static files middleware. Denied files get a 404 response, so that it does not tell whether the file exists.

```csharp
public class EsmAccessMiddleware
```

| parameter | description |
| --- | --- |
| next | The next middleware |
| policy | The access policy |

## Public Members

| name | description |
| --- | --- |
| [EsmAccessMiddleware](EsmAccessMiddleware/EsmAccessMiddleware.md)(…) | Middleware that serves the files under `esm` folders only to users who may load them, see [`EsmAccessControlOptions`](../Serenity.Web/EsmAccessControlOptions.md). It must be placed before the static files middleware. Denied files get a 404 response, so that it does not tell whether the file exists. |
| [InvokeAsync](EsmAccessMiddleware/InvokeAsync.md)(…) | Invokes the middleware. |

## See Also

* **Source:** *[EsmAccessMiddleware.cs](https://github.com/serenity-is/Serenity/blob/master/src/web/Mvc/EsmAccess/EsmAccessMiddleware.cs)*