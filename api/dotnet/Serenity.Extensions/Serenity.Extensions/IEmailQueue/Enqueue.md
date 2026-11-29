# IEmailQueue.Enqueue method (1 of 2)

Enqueues the specified email message.

```csharp
public void Enqueue(MimeMessage message)
```

| parameter | description |
| --- | --- |
| message | The email message to enqueue. |

## See Also

* interface [IEmailQueue](../IEmailQueue.md)

---

# IEmailQueue.Enqueue method (2 of 2)

Enqueues the specified email message with what is known about it, see [`EmailSendOptions`](../EmailSendOptions.md). The default implementation enqueues the messages of [`Expand`](../EmailPersonalizer/Expand.md) one by one.

```csharp
public void Enqueue(MimeMessage message, EmailSendOptions options)
```

| parameter | description |
| --- | --- |
| message | The email message to enqueue. |
| options | What is known about the message. |

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)
* interface [IEmailQueue](../IEmailQueue.md)