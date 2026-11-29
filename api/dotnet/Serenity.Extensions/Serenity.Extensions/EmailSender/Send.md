# EmailSender.Send method (1 of 2)

Sends the specified email message, either directly, via the configured pickup folder, or by enqueuing it when queueing is enabled.

```csharp
public void Send(MimeMessage message, bool skipQueue)
```

| parameter | description |
| --- | --- |
| message | The email message to send. |
| skipQueue | Whether to bypass the email queue and send directly. |

## See Also

* class [EmailSender](../EmailSender.md)

---

# EmailSender.Send method (2 of 2)

Sends the specified email message with what is known about it, by enqueuing it when queueing is enabled, which keeps the options, or else by sending the messages of [`Expand`](../EmailPersonalizer/Expand.md) directly.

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
* class [EmailSender](../EmailSender.md)