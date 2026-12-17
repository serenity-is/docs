# RazorEmailMessageRenderer class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Renders an email that code builds with the `EmailMessage` view, in the layout of the emails (`~/Areas/Serenity.Extensions/Shared/_EmailLayout.cshtml`), which an application can replace with views of the same paths in its own project.

```csharp
public class RazorEmailMessageRenderer : IEmailMessageRenderer
```

| parameter | description |
| --- | --- |
| serviceProvider | The services, for rendering outside a request. |
| httpContextAccessor | Gives the services of the request, when there is one. |

## Public Members

| name | description |
| --- | --- |
| [RazorEmailMessageRenderer](RazorEmailMessageRenderer/RazorEmailMessageRenderer.md)(…) | Renders an email that code builds with the `EmailMessage` view, in the layout of the emails (`~/Areas/Serenity.Extensions/Shared/_EmailLayout.cshtml`), which an application can replace with views of the same paths in its own project. |
| virtual [Render](RazorEmailMessageRenderer/Render.md)(…) |  |

## See Also

* interface [IEmailMessageRenderer](./IEmailMessageRenderer.md)
* **Source:** *[RazorEmailMessageRenderer.cs](https://github.com/serenity-is/Serenity/blob/8025826e575bf8130aad802ad86062a525cebfd7/common-features/src/extensions/Modules/EmailSender/RazorEmailMessageRenderer.cs)*