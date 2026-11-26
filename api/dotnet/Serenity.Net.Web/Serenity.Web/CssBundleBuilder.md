# CssBundleBuilder class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Default implementation of [`ICssBundleBuilder`](./ICssBundleBuilder.md).

```csharp
public class CssBundleBuilder : ICssBundleBuilder
```

| parameter | description |
| --- | --- |
| options | The CSS bundling options. |
| scriptManager | The dynamic script manager. |
| cssMinifier | The CSS minifier. |
| hostEnvironment | The web host environment. |
| logger | The logger. |

## Public Members

| name | description |
| --- | --- |
| [CssBundleBuilder](CssBundleBuilder/CssBundleBuilder.md)(…) | Default implementation of [`ICssBundleBuilder`](./ICssBundleBuilder.md). |
| [BuildBundle](CssBundleBuilder/BuildBundle.md)(…) |  |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | One of the required arguments is `null`. |

## Remarks

Initializes a new instance of the [`CssBundleBuilder`](./CssBundleBuilder.md) class.

## See Also

* interface [ICssBundleBuilder](./ICssBundleBuilder.md)
* **Source:** *[CssBundleBuilder.cs](https://github.com/serenity-is/Serenity/blob/9629a5e20ce16af3ed8fa28fe13e1aa9affefefd/src/web/Mvc/Bundling/CssBundling/CssBundleBuilder.cs)*