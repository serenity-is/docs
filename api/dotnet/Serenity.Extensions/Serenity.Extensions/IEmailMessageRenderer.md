# IEmailMessageRenderer interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Renders the HTML of an email that code builds, e.g. an invitation or a two-factor code, in the layout of the emails. `AddEmailSender` registers [`RazorEmailMessageRenderer`](./RazorEmailMessageRenderer.md).

```csharp
public interface IEmailMessageRenderer
```

## Members

| name | description |
| --- | --- |
| [Render](IEmailMessageRenderer/Render.md)(…) | Renders the HTML of an email. |

## See Also

* **Source:** *[IEmailMessageRenderer.cs](https://github.com/serenity-is/Serenity/blob/95da51d246831b809a139ae4a17f0dbb007db073/common-features/src/extensions/Modules/EmailSender/IEmailMessageRenderer.cs)*