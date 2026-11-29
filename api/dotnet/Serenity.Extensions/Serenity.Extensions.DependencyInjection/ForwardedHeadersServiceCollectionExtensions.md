# ForwardedHeadersServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to configure the forwarded headers middleware from settings

```csharp
public static class ForwardedHeadersServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddForwardedHeadersSettings](ForwardedHeadersServiceCollectionExtensions/AddForwardedHeadersSettings.md)(…) | Configures ForwardedHeadersOptions from [`ForwardedHeadersSettings`](../Serenity.Extensions/ForwardedHeadersSettings.md) (the `ForwardedHeaders` section of appsettings.json), e.g. the known proxies and networks to accept the forwarded headers from. Call `app.UseForwardedHeaders()` in the request pipeline to activate it. |

## See Also

* **Source:** *[ForwardedHeadersServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/4ea74892cec9f10e8958960922d2145792261713/common-features/src/extensions/Modules/ForwardedHeaders/ForwardedHeadersServiceCollectionExtensions.cs)*