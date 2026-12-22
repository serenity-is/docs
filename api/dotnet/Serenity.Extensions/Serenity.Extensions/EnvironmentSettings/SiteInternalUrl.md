# EnvironmentSettings.SiteInternalUrl property

The internally accessible, local network url of the web site, used for URL generation for report tools to call back into the web site locally. If set, the default implementation for ISiteAbsoluteUrl.GetInternalUrl() will prefer this over the external URL setting, and the current request's base uri.

```csharp
public string? SiteInternalUrl { get; set; }
```

## See Also

* class [EnvironmentSettings](../EnvironmentSettings.md)