# EmailSenderExtensions.Send method (1 of 2)

Sends a simple HTML email with the specified subject, body, and recipient.

```csharp
public static void Send(this IEmailSender emailSender, string subject, string body, string mailTo)
```

| parameter | description |
| --- | --- |
| emailSender | The email sender. |
| subject | The email subject. |
| body | The HTML body of the email. |
| mailTo | The recipient email address. |

## See Also

* interface [IEmailSender](../IEmailSender.md)
* class [EmailSenderExtensions](../EmailSenderExtensions.md)

---

# EmailSenderExtensions.Send method (2 of 2)

Sends a simple HTML email with the specified subject, body, and recipient, with what is known about it, e.g. the kind of the message and the user it is sent to, see [`EmailSendOptions`](../EmailSendOptions.md).

```csharp
public static void Send(this IEmailSender emailSender, string subject, string body, string? mailTo, 
    EmailSendOptions options)
```

| parameter | description |
| --- | --- |
| emailSender | The email sender. |
| subject | The email subject. |
| body | The HTML body of the email. |
| mailTo | The recipient email address, unless the options have the recipients. |
| options | What is known about the message. |

## See Also

* interface [IEmailSender](../IEmailSender.md)
* class [EmailSendOptions](../EmailSendOptions.md)
* class [EmailSenderExtensions](../EmailSenderExtensions.md)