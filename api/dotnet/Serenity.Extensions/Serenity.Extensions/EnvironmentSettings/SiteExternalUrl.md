# EnvironmentSettings.SiteExternalUrl property

The externally accessible, public url of the web site, used for link generation in emails etc. The default implementation for ISiteAbsoluteUrl.GetExternalUrl() uses the URL of the current request only when this is not set. Set it in production, as the sender of a request can choose its host.

```csharp
public string? SiteExternalUrl { get; set; }
```

## See Also

* class [EnvironmentSettings](../EnvironmentSettings.md)