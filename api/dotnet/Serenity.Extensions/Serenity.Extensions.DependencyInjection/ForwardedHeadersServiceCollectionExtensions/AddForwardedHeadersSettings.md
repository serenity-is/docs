# ForwardedHeadersServiceCollectionExtensions.AddForwardedHeadersSettings method

Configures ForwardedHeadersOptions from [`ForwardedHeadersSettings`](../../Serenity.Extensions/ForwardedHeadersSettings.md) (the `ForwardedHeaders` section of appsettings.json), e.g. the known proxies and networks to accept the forwarded headers from. Call `app.UseForwardedHeaders()` in the request pipeline to activate it.

```csharp
public static IServiceCollection AddForwardedHeadersSettings(this IServiceCollection services)
```

| parameter | description |
| --- | --- |
| services | The service collection. |

## See Also

* class [ForwardedHeadersServiceCollectionExtensions](../ForwardedHeadersServiceCollectionExtensions.md)