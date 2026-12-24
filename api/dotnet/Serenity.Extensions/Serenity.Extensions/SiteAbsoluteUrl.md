# SiteAbsoluteUrl class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Default implementation for ISiteAbsoluteUrl

```csharp
public class SiteAbsoluteUrl : ISiteAbsoluteUrl
```

| parameter | description |
| --- | --- |
| environmentSettings | The environment settings, which can have the URLs |
| httpContextAccessor | The HTTP context accessor, for the URL of the current request |
| hostFilteringOptions | The host filtering options, to know whether the host of a request can be trusted |
| logger | The logger, which gets a warning when the host of a request that can't be trusted is used |
| server | The server, for the internal URL when the host of a request can't be trusted |

## Public Members

| name | description |
| --- | --- |
| [SiteAbsoluteUrl](SiteAbsoluteUrl/SiteAbsoluteUrl.md)(…) | Default implementation for ISiteAbsoluteUrl |
| virtual [GetExternalUrl](SiteAbsoluteUrl/GetExternalUrl.md)() | Gets the external URL of the web site, throwing if it cannot be determined. |
| virtual [GetInternalUrl](SiteAbsoluteUrl/GetInternalUrl.md)() | Gets the internal URL of the web site, throwing if it cannot be determined. |

## Protected Members

| name | description |
| --- | --- |
| readonly [environmentSettings](SiteAbsoluteUrl/environmentSettings.md) | The environment settings used to resolve the internal and external URLs. |
| readonly [httpContextAccessor](SiteAbsoluteUrl/httpContextAccessor.md) | The HTTP context accessor used to resolve the current request's base URI. |
| virtual [TryGetExternalUrl](SiteAbsoluteUrl/TryGetExternalUrl.md)() | Tries to get the external URL from the configured site external URL, or the current request if it is not set. |
| virtual [TryGetInternalUrl](SiteAbsoluteUrl/TryGetInternalUrl.md)() | Tries to get the internal URL, falling back to the external URL when no internal URL is configured. |

## See Also

* interface [ISiteAbsoluteUrl](../../Serenity.Net.Core/Serenity.Abstractions/ISiteAbsoluteUrl.md)
* **Source:** *[SiteAbsoluteUrl.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Options/SiteAbsoluteUrl.cs)*