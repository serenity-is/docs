# SiteAbsoluteUrl.TryGetInternalUrl method

Tries to get the internal URL, falling back to the external URL when no internal URL is configured.

```csharp
protected virtual string? TryGetInternalUrl()
```

## Remarks

When neither is set, the host of the current request is only used if the application allows only some hosts, or it is one of the server itself, as the server opens this URL, with the cookies of the user, e.g. for a PDF. Otherwise it is the address the server listens on.

## See Also

* class [SiteAbsoluteUrl](../SiteAbsoluteUrl.md)