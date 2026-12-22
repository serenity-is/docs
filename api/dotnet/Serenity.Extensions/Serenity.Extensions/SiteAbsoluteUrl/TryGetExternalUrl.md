# SiteAbsoluteUrl.TryGetExternalUrl method

Tries to get the external URL from the configured site external URL, or the current request if it is not set.

```csharp
protected virtual string? TryGetExternalUrl()
```

## Remarks

The host of a request is what its sender says it is, unless the application allows only some hosts. So the setting comes first, as otherwise anyone could have the links in an email, e.g. to reset a password, go to their own site.

## See Also

* class [SiteAbsoluteUrl](../SiteAbsoluteUrl.md)