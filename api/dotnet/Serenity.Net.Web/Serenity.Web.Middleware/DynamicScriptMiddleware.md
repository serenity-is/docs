# DynamicScriptMiddleware class
**namespace:** *[Serenity.Web.Middleware](../README.md#serenity.web.middleware-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Dynamic script middleware that handles `/DynJS.axd/` and `/DynamicData/` paths.

```csharp
public class DynamicScriptMiddleware
```

| parameter | description |
| --- | --- |
| next | The next request delegate. |

## Public Members

| name | description |
| --- | --- |
| [DynamicScriptMiddleware](DynamicScriptMiddleware/DynamicScriptMiddleware.md)(…) | Dynamic script middleware that handles `/DynJS.axd/` and `/DynamicData/` paths. |
| [Invoke](DynamicScriptMiddleware/Invoke.md)(…) | Invokes the middleware in the given context. |
| static [ReturnScript](DynamicScriptMiddleware/ReturnScript.md)(…) | Returns a dynamic script by its key. A missing script gets a 404 response. A script the user may not access gets a 403 response if the user is logged in, and the same 404 response as a missing script otherwise, so that an anonymous visitor can't tell which script keys (e.g. forms and lookups) exist. |
| static [WriteWithIfModifiedSinceControl](DynamicScriptMiddleware/WriteWithIfModifiedSinceControl.md)(…) | Writes file content to the response with If-Modified-Since control. |

## Remarks

Initializes a new instance of the [`DynamicScriptMiddleware`](./DynamicScriptMiddleware.md) class.

## See Also

* **Source:** *[DynamicScriptMiddleware.cs](https://github.com/serenity-is/Serenity/blob/4ea74892cec9f10e8958960922d2145792261713/src/web/DynamicScript/DynamicScript/DynamicScriptMiddleware.cs)*