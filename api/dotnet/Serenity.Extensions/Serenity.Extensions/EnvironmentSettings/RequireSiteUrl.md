# EnvironmentSettings.RequireSiteUrl property

Whether a production site doesn't start when its public URL is not known, i.e. neither [`SiteExternalUrl`](./SiteExternalUrl.md) is set, nor does AllowedHosts have the host names of the site. It only logs a warning by default.

```csharp
public bool RequireSiteUrl { get; set; }
```

## See Also

* class [EnvironmentSettings](../EnvironmentSettings.md)