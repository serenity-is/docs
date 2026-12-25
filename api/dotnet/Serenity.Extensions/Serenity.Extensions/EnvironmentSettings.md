# EnvironmentSettings class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Settings related to the environment the application runs in, such as the externally and internally accessible URLs of the web site.

```csharp
public class EnvironmentSettings
```

## Public Members

| name | description |
| --- | --- |
| [EnvironmentSettings](EnvironmentSettings/EnvironmentSettings.md)() | The default constructor. |
| [InjectMarkupToHead](EnvironmentSettings/InjectMarkupToHead.md) { get; set; } | Optional markup to inject into head, can be used for analytics tags etc. |
| [IsPublicDemo](EnvironmentSettings/IsPublicDemo.md) { get; set; } | This was a flag used by Serenity Demo, but as it is using C# preprocessor directives now, this flag is obsolete |
| [RequireSiteUrl](EnvironmentSettings/RequireSiteUrl.md) { get; set; } | Whether a production site doesn't start when its public URL is not known, i.e. neither [`SiteExternalUrl`](./EnvironmentSettings/SiteExternalUrl.md) is set, nor does AllowedHosts have the host names of the site. It only logs a warning by default. |
| [SiteExternalUrl](EnvironmentSettings/SiteExternalUrl.md) { get; set; } | The externally accessible, public url of the web site, used for link generation in emails etc. The default implementation for ISiteAbsoluteUrl.GetExternalUrl() uses the URL of the current request only when this is not set. Set it in production, as the sender of a request can choose its host. |
| [SiteInternalUrl](EnvironmentSettings/SiteInternalUrl.md) { get; set; } | The internally accessible, local network url of the web site, used for URL generation for report tools to call back into the web site locally. If set, the default implementation for ISiteAbsoluteUrl.GetInternalUrl() will prefer this over the external URL setting, and the current request's base uri. |
| const [SectionKey](EnvironmentSettings/SectionKey.md) | Default section key for environment settings. |

## See Also

* **Source:** *[EnvironmentSettings.cs](https://github.com/serenity-is/Serenity/blob/d05eb83cd9af39c0511fdccf6f13ed4455e53cb1/common-features/src/extensions/Modules/Options/EnvironmentSettings.cs)*