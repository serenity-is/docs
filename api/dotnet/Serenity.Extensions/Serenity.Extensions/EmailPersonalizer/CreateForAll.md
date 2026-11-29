# EmailPersonalizer.CreateForAll method

A copy of the message to the recipients, in their headers, e.g. for a message sent Together. It is not personalized.

```csharp
public MimeMessage CreateForAll(IEnumerable<EmailRecipient> recipients)
```

| parameter | description |
| --- | --- |
| recipients | The recipients. |

## See Also

* record [EmailRecipient](../EmailRecipient.md)
* class [EmailPersonalizer](../EmailPersonalizer.md)