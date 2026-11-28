# RazorEmailMessageRenderer constructor

Renders an email that code builds with the `EmailMessage` view, in the layout of the emails (`~/Areas/Serenity.Extensions/Shared/_EmailLayout.cshtml`), which an application can replace with views of the same paths in its own project.

```csharp
public RazorEmailMessageRenderer(IServiceProvider serviceProvider, 
    IHttpContextAccessor? httpContextAccessor = null)
```

| parameter | description |
| --- | --- |
| serviceProvider | The services, for rendering outside a request. |
| httpContextAccessor | Gives the services of the request, when there is one. |

## See Also

* class [RazorEmailMessageRenderer](../RazorEmailMessageRenderer.md)