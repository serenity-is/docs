# BasicEmailMessageRenderer class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Renders an email that code builds as simple HTML, without the layout of the emails, for when there is no [`IEmailMessageRenderer`](./IEmailMessageRenderer.md), e.g. outside a web application, or in a test.

```csharp
public class BasicEmailMessageRenderer : IEmailMessageRenderer
```

## Public Members

| name | description |
| --- | --- |
| [BasicEmailMessageRenderer](BasicEmailMessageRenderer/BasicEmailMessageRenderer.md)() | The default constructor. |
| static readonly [Instance](BasicEmailMessageRenderer/Instance.md) | The shared instance. |
| virtual [Render](BasicEmailMessageRenderer/Render.md)(…) |  |

## See Also

* interface [IEmailMessageRenderer](./IEmailMessageRenderer.md)
* **Source:** *[BasicEmailMessageRenderer.cs](https://github.com/serenity-is/Serenity/blob/95da51d246831b809a139ae4a17f0dbb007db073/common-features/src/extensions/Modules/EmailSender/BasicEmailMessageRenderer.cs)*