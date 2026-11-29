# EmailPersonalizer.GetRecipients method

The recipients of a message: the ones of the options when given, or the ones in its To, Cc and Bcc headers.

```csharp
public static List<EmailRecipient> GetRecipients(MimeMessage message, 
    EmailSendOptions? options = null)
```

| parameter | description |
| --- | --- |
| message | The message. |
| options | The options, or null. |

## See Also

* record [EmailRecipient](../EmailRecipient.md)
* class [EmailSendOptions](../EmailSendOptions.md)
* class [EmailPersonalizer](../EmailPersonalizer.md)