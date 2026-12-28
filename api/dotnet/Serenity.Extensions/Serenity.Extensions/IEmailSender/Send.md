# IEmailSender.Send method (1 of 2)

Sends the specified email message.

```csharp
public void Send(MimeMessage message, bool skipQueue = false)
```

| parameter | description |
| --- | --- |
| message | The email message to send. |
| skipQueue | Whether to bypass the email queue and send directly. |

## See Also

* interface [IEmailSender](../IEmailSender.md)

---

# IEmailSender.Send method (2 of 2)

Sends the specified email message with what is known about it, e.g. to each recipient individually, see [`EmailSendOptions`](../EmailSendOptions.md). The default implementation sends the messages of [`Expand`](../EmailPersonalizer/Expand.md) one by one, and only throws an error when none could be sent.

```csharp
public void Send(MimeMessage message, EmailSendOptions options, bool skipQueue = false)
```

| parameter | description |
| --- | --- |
| message | The email message to send. |
| options | What is known about the message. |
| skipQueue | Whether to bypass the email queue and send directly. |

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)
* interface [IEmailSender](../IEmailSender.md)