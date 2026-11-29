# ForwardedHeadersSettings.ForwardedForHeaderName property

The header that holds the client IP address, if not the default `X-Forwarded-For`, e.g. `CF-Connecting-IP` for Cloudflare. It is only accepted from the known proxies and networks.

```csharp
public string? ForwardedForHeaderName { get; set; }
```

## See Also

* class [ForwardedHeadersSettings](../ForwardedHeadersSettings.md)