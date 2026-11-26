# EsmAccessMiddleware constructor

Middleware that serves the files under `esm` folders only to users who may load them, see [`EsmAccessControlOptions`](../../Serenity.Web/EsmAccessControlOptions.md). It must be placed before the static files middleware. Denied files get a 404 response, so that it does not tell whether the file exists.

```csharp
public EsmAccessMiddleware(RequestDelegate next, EsmAccessPolicy policy)
```

| parameter | description |
| --- | --- |
| next | The next middleware |
| policy | The access policy |

## See Also

* class [EsmAccessPolicy](../../Serenity.Web/EsmAccessPolicy.md)
* class [EsmAccessMiddleware](../EsmAccessMiddleware.md)