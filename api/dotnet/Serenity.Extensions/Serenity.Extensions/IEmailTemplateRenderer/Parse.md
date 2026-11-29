# IEmailTemplateRenderer.Parse method

Parses a template.

```csharp
public IEmailTemplate Parse(string source, EmailTemplateFormat format)
```

| parameter | description |
| --- | --- |
| source | The text of the template. |
| format | The format of the text, which decides whether the values are HTML encoded. |

## Exceptions

| exception | condition |
| --- | --- |
| [EmailTemplateException](../EmailTemplateException.md) | The template has errors. |

## See Also

* interface [IEmailTemplate](../IEmailTemplate.md)
* enum [EmailTemplateFormat](../EmailTemplateFormat.md)
* interface [IEmailTemplateRenderer](../IEmailTemplateRenderer.md)