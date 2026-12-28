# EmailSendOptions.Failed property

Called with the message and the error of each recipient that a message sent Individually could not be sent to, while others got theirs. When nobody gets it, the error is thrown instead. The email queue, which sends it later, doesn't call it.

```csharp
public Action<MimeMessage, Exception>? Failed { get; set; }
```

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)