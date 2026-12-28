# AccountRateLimiterServiceCollectionExtensions.AddAccountRateLimiter method

Adds a global rate limiter that limits POST requests to account actions like login, forgot password and sign up per client IP address (the /64 network of an IPv6 one) and path, see [`AccountRateLimitOptions`](../../Serenity.Extensions/AccountRateLimitOptions.md). Other requests are not limited. Call `app.UseRateLimiter()` in the request pipeline to activate it. If the application is behind a proxy, make sure forwarded headers are configured, otherwise all clients share the IP address of the proxy.

```csharp
public static IServiceCollection AddAccountRateLimiter(this IServiceCollection services)
```

| parameter | description |
| --- | --- |
| services | The service collection. |

## Remarks

If the application sets GlobalLimiter before this, both limits apply, and its OnRejected is kept. The ones that it sets after this replace the ones here.

## See Also

* class [AccountRateLimiterServiceCollectionExtensions](../AccountRateLimiterServiceCollectionExtensions.md)