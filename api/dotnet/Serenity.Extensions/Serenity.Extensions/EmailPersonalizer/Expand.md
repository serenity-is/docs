# EmailPersonalizer.Expand method

The messages that are sent for a message with the options: one to all the recipients, or one for each recipient.

```csharp
public static List<MimeMessage> Expand(MimeMessage message, EmailSendOptions options, 
    IEmailTemplateRenderer? renderer = null)
```

| parameter | description |
| --- | --- |
| message | The message. |
| options | The options. |
| renderer | The renderer of the templates, or null for the default one. |

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)
* interface [IEmailTemplateRenderer](../IEmailTemplateRenderer.md)
* class [EmailPersonalizer](../EmailPersonalizer.md)