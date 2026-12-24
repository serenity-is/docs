# AccountRateLimiterServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the account rate limiter

```csharp
public static class AccountRateLimiterServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountRateLimiter](AccountRateLimiterServiceCollectionExtensions/AddAccountRateLimiter.md)(…) | Adds a global rate limiter that limits POST requests to account actions like login, forgot password and sign up per client IP address (the /64 network of an IPv6 one) and path, see [`AccountRateLimitOptions`](../Serenity.Extensions/AccountRateLimitOptions.md). Other requests are not limited. Call `app.UseRateLimiter()` in the request pipeline to activate it. If the application is behind a proxy, make sure forwarded headers are configured, otherwise all clients share the IP address of the proxy. |

## See Also

* **Source:** *[AccountRateLimiterServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/RateLimiting/AccountRateLimiterServiceCollectionExtensions.cs)*