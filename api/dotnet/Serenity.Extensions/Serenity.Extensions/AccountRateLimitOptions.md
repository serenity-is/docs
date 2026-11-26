# AccountRateLimitOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Options for the rate limiter registered by [`AddAccountRateLimiter`](../Serenity.Extensions.DependencyInjection/AccountRateLimiterServiceCollectionExtensions/AddAccountRateLimiter.md), which limits POST requests to account actions like login and forgot password per client IP address.

```csharp
public class AccountRateLimitOptions
```

## Public Members

| name | description |
| --- | --- |
| [AccountRateLimitOptions](AccountRateLimitOptions/AccountRateLimitOptions.md)() | The default constructor. |
| [Enabled](AccountRateLimitOptions/Enabled.md) { get; set; } | Whether the rate limiting is enabled. Default is true. |
| [Paths](AccountRateLimitOptions/Paths.md) { get; set; } | Request paths (excluding the path base) that are rate limited for POST requests, with optional per path overrides. Each path has its own limit, e.g. login attempts do not use up the forgot password limit. Paths are matched case-insensitively, ignoring a trailing slash. Configuration is merged into the defaults, so a path can be added or overridden without repeating the others, e.g. `"Paths": { "/Account/SignUp": { "PermitLimit": 5 } }`, and a default path can be disabled with `"PermitLimit": 0`. |
| [PermitLimit](AccountRateLimitOptions/PermitLimit.md) { get; set; } | Maximum number of requests allowed per client IP address and path within [`WindowSeconds`](./AccountRateLimitOptions/WindowSeconds.md). Default is 20. Keep in mind that users behind the same proxy or NAT share an IP address. |
| [WindowSeconds](AccountRateLimitOptions/WindowSeconds.md) { get; set; } | Length of the fixed window in seconds. Default is 60. |
| const [SectionKey](AccountRateLimitOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[AccountRateLimitOptions.cs](https://github.com/serenity-is/Serenity/blob/5617fc9b23de45d251e2a49ef9c55f8751f28d66/common-features/src/extensions/Modules/RateLimiting/AccountRateLimitOptions.cs)*