# SiteUrlStartupCheck class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Logs a warning, or stops the start with [`RequireSiteUrl`](./EnvironmentSettings/RequireSiteUrl.md), when a production site starts without its public URL, for which [`SiteAbsoluteUrl`](./SiteAbsoluteUrl.md) then has to use the host of the current request: neither [`SiteExternalUrl`](./EnvironmentSettings/SiteExternalUrl.md) is set, nor does AllowedHosts have the host names of the site.

```csharp
public class SiteUrlStartupCheck : IHostedService
```

| parameter | description |
| --- | --- |
| siteAbsoluteUrl | The service that gives the URLs. One of the application isn't checked. |
| environmentSettings | The environment settings, which can have the URL. |
| environment | The environment. Only production is checked. |
| logger | The logger. |
| hostFilteringOptions | The host filtering options, with the allowed hosts. |

## Public Members

| name | description |
| --- | --- |
| [SiteUrlStartupCheck](SiteUrlStartupCheck/SiteUrlStartupCheck.md)(…) | Logs a warning, or stops the start with [`RequireSiteUrl`](./EnvironmentSettings/RequireSiteUrl.md), when a production site starts without its public URL, for which [`SiteAbsoluteUrl`](./SiteAbsoluteUrl.md) then has to use the host of the current request: neither [`SiteExternalUrl`](./EnvironmentSettings/SiteExternalUrl.md) is set, nor does AllowedHosts have the host names of the site. |
| [StartAsync](SiteUrlStartupCheck/StartAsync.md)(…) |  |
| [StopAsync](SiteUrlStartupCheck/StopAsync.md)(…) |  |

## See Also

* **Source:** *[SiteUrlStartupCheck.cs](https://github.com/serenity-is/Serenity/blob/d05eb83cd9af39c0511fdccf6f13ed4455e53cb1/common-features/src/extensions/Modules/Options/SiteUrlStartupCheck.cs)*