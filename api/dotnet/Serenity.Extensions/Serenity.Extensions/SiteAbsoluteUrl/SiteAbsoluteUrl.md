# SiteAbsoluteUrl constructor

Default implementation for ISiteAbsoluteUrl

```csharp
public SiteAbsoluteUrl(IOptionsMonitor<EnvironmentSettings> environmentSettings, 
    IHttpContextAccessor? httpContextAccessor = null, 
    IOptionsMonitor<HostFilteringOptions>? hostFilteringOptions = null, 
    ILogger<SiteAbsoluteUrl>? logger = null, IServer? server = null)
```

| parameter | description |
| --- | --- |
| environmentSettings | The environment settings, which can have the URLs |
| httpContextAccessor | The HTTP context accessor, for the URL of the current request |
| hostFilteringOptions | The host filtering options, to know whether the host of a request can be trusted |
| logger | The logger, which gets a warning when the host of a request that can't be trusted is used |
| server | The server, for the internal URL when the host of a request can't be trusted |

## See Also

* class [EnvironmentSettings](../EnvironmentSettings.md)
* class [SiteAbsoluteUrl](../SiteAbsoluteUrl.md)