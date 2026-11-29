# EmailPersonalizer constructor

Creates an instance for a message, which is copied, so it may be changed later.

```csharp
public EmailPersonalizer(MimeMessage message, bool personalize, 
    IEmailTemplateRenderer? renderer = null)
```

| parameter | description |
| --- | --- |
| message | The message. |
| personalize | Whether the subject and the text parts of the message are templates. |
| renderer | The renderer of the templates, or null for the default one. |

## Exceptions

| exception | condition |
| --- | --- |
| [EmailTemplateException](../EmailTemplateException.md) | A template of the message has errors. |

## See Also

* interface [IEmailTemplateRenderer](../IEmailTemplateRenderer.md)
* class [EmailPersonalizer](../EmailPersonalizer.md)