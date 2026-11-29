# ForwardedHeadersSettings class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Settings for the ASP.NET Core forwarded headers middleware (`app.UseForwardedHeaders()`), applied to ForwardedHeadersOptions by [`AddForwardedHeadersSettings`](../Serenity.Extensions.DependencyInjection/ForwardedHeadersServiceCollectionExtensions/AddForwardedHeadersSettings.md).

```csharp
public class ForwardedHeadersSettings
```

## Public Members

| name | description |
| --- | --- |
| [ForwardedHeadersSettings](ForwardedHeadersSettings/ForwardedHeadersSettings.md)() | The default constructor. |
| [ForwardedForHeaderName](ForwardedHeadersSettings/ForwardedForHeaderName.md) { get; set; } | The header that holds the client IP address, if not the default `X-Forwarded-For`, e.g. `CF-Connecting-IP` for Cloudflare. It is only accepted from the known proxies and networks. |
| [ForwardedHeaders](ForwardedHeadersSettings/ForwardedHeaders.md) { get; set; } | The headers to process. Default is `XForwardedFor, XForwardedProto`. |
| [ForwardLimit](ForwardedHeadersSettings/ForwardLimit.md) { get; set; } | The maximum number of proxy entries to process in the forwarded headers, if not the default of 1, e.g. 2 for a CDN in front of a load balancer. |
| [KnownNetworks](ForwardedHeadersSettings/KnownNetworks.md) { get; set; } | The networks of the proxies to accept the forwarded headers from in CIDR notation, e.g. the published address ranges of a CDN like `["173.245.48.0/20", "2400:cb00::/32"]`, in addition to the loopback network. |
| [KnownProxies](ForwardedHeadersSettings/KnownProxies.md) { get; set; } | The IP addresses of the proxies to accept the forwarded headers from, e.g. `["10.0.0.4"]`, in addition to the loopback addresses. |
| const [SectionKey](ForwardedHeadersSettings/SectionKey.md) | The default section key in appsettings.json |

## Remarks

The middleware only accepts the forwarded headers from known proxies, which are the loopback addresses by default, e.g. a reverse proxy on the same machine. When the application is behind a CDN (e.g. Cloudflare), a load balancer or a proxy on another machine, list their addresses in [`KnownProxies`](./ForwardedHeadersSettings/KnownProxies.md) or [`KnownNetworks`](./ForwardedHeadersSettings/KnownNetworks.md), otherwise every visitor seems to come from the address of the proxy, which affects e.g. the account rate limiter and the logs.

Only list addresses that you trust, as anyone else can send these headers too.

## See Also

* **Source:** *[ForwardedHeadersSettings.cs](https://github.com/serenity-is/Serenity/blob/4ea74892cec9f10e8958960922d2145792261713/common-features/src/extensions/Modules/ForwardedHeaders/ForwardedHeadersSettings.cs)*