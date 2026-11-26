# AccountRateLimitPathOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Per path overrides for [`Paths`](./AccountRateLimitOptions/Paths.md). Null values fall back to [`PermitLimit`](./AccountRateLimitOptions/PermitLimit.md) and [`WindowSeconds`](./AccountRateLimitOptions/WindowSeconds.md).

```csharp
public class AccountRateLimitPathOptions
```

## Public Members

| name | description |
| --- | --- |
| [AccountRateLimitPathOptions](AccountRateLimitPathOptions/AccountRateLimitPathOptions.md)() | The default constructor. |
| [PermitLimit](AccountRateLimitPathOptions/PermitLimit.md) { get; set; } | Maximum number of requests allowed per client IP address within the window for this path. Set to 0 to disable rate limiting for this path. |
| [WindowSeconds](AccountRateLimitPathOptions/WindowSeconds.md) { get; set; } | Length of the fixed window in seconds for this path. |

## See Also

* **Source:** *[AccountRateLimitPathOptions.cs](https://github.com/serenity-is/Serenity/blob/5617fc9b23de45d251e2a49ef9c55f8751f28d66/common-features/src/extensions/Modules/RateLimiting/AccountRateLimitPathOptions.cs)*