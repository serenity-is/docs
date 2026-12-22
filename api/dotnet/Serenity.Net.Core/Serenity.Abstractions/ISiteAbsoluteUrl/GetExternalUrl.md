# ISiteAbsoluteUrl.GetExternalUrl method

Returns the absolute external/public url of the current site, used to generate links for activation emails etc. The default implementation builds it from one of these in this order: 1) EnvironmentSettings:SiteExternalUrl setting, 2) The current http request base url if available

```csharp
public string GetExternalUrl()
```

## See Also

* interface [ISiteAbsoluteUrl](../ISiteAbsoluteUrl.md)