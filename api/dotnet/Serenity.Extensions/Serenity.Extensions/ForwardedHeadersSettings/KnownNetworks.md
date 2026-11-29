# ForwardedHeadersSettings.KnownNetworks property

The networks of the proxies to accept the forwarded headers from in CIDR notation, e.g. the published address ranges of a CDN like `["173.245.48.0/20", "2400:cb00::/32"]`, in addition to the loopback network.

```csharp
public string[]? KnownNetworks { get; set; }
```

## See Also

* class [ForwardedHeadersSettings](../ForwardedHeadersSettings.md)