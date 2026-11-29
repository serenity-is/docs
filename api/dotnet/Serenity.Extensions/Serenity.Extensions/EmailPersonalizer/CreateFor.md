# EmailPersonalizer.CreateFor method

A copy of the message to one recipient, in its To header, with a Message-ID of its own, filled with the values of the recipient when the message is personalized.

```csharp
public MimeMessage CreateFor(EmailRecipient recipient, string? culture = null)
```

| parameter | description |
| --- | --- |
| recipient | The recipient. |
| culture | The culture the numbers and dates are formatted in when the recipient has none, or null for the current culture. |

## Exceptions

| exception | condition |
| --- | --- |
| [EmailTemplateException](../EmailTemplateException.md) | A template uses a value the recipient doesn't have. |

## See Also

* record [EmailRecipient](../EmailRecipient.md)
* class [EmailPersonalizer](../EmailPersonalizer.md)