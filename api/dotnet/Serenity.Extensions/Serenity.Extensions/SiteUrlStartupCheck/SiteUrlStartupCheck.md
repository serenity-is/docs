# SiteUrlStartupCheck constructor

Logs a warning, or stops the start with [`RequireSiteUrl`](../EnvironmentSettings/RequireSiteUrl.md), when a production site starts without its public URL, for which [`SiteAbsoluteUrl`](../SiteAbsoluteUrl.md) then has to use the host of the current request: neither [`SiteExternalUrl`](../EnvironmentSettings/SiteExternalUrl.md) is set, nor does AllowedHosts have the host names of the site.

```csharp
public SiteUrlStartupCheck(ISiteAbsoluteUrl siteAbsoluteUrl, 
    IOptionsMonitor<EnvironmentSettings> environmentSettings, IHostEnvironment environment, 
    ILogger<SiteUrlStartupCheck> logger, 
    IOptionsMonitor<HostFilteringOptions>? hostFilteringOptions = null)
```

| parameter | description |
| --- | --- |
| siteAbsoluteUrl | The service that gives the URLs. One of the application isn't checked. |
| environmentSettings | The environment settings, which can have the URL. |
| environment | The environment. Only production is checked. |
| logger | The logger. |
| hostFilteringOptions | The host filtering options, with the allowed hosts. |

## See Also

* interface [ISiteAbsoluteUrl](../../../Serenity.Net.Core/Serenity.Abstractions/ISiteAbsoluteUrl.md)
* class [EnvironmentSettings](../EnvironmentSettings.md)
* class [SiteUrlStartupCheck](../SiteUrlStartupCheck.md)