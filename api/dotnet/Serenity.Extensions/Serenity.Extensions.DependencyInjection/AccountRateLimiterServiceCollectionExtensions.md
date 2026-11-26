# AccountRateLimiterServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the account rate limiter

```csharp
public static class AccountRateLimiterServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddAccountRateLimiter](AccountRateLimiterServiceCollectionExtensions/AddAccountRateLimiter.md)(…) | Adds a global rate limiter that limits POST requests to account actions like login, forgot password and sign up per client IP address and path, see [`AccountRateLimitOptions`](../Serenity.Extensions/AccountRateLimitOptions.md). Other requests are not limited. Call `app.UseRateLimiter()` in the request pipeline to activate it. If the application is behind a proxy, make sure forwarded headers are configured, otherwise all clients share the IP address of the proxy. |

## See Also

* **Source:** *[AccountRateLimiterServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/5617fc9b23de45d251e2a49ef9c55f8751f28d66/common-features/src/extensions/Modules/RateLimiting/AccountRateLimiterServiceCollectionExtensions.cs)*