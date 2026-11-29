# EmailPersonalizer.SetRecipients method

Replaces the To, Cc and Bcc headers of a message with the recipients.

```csharp
public static void SetRecipients(MimeMessage message, IEnumerable<EmailRecipient> recipients)
```

| parameter | description |
| --- | --- |
| message | The message. |
| recipients | The recipients. |

## See Also

* record [EmailRecipient](../EmailRecipient.md)
* class [EmailPersonalizer](../EmailPersonalizer.md)