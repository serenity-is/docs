# EmailSendOptions.Uid property

The ID of the message, when what sends it may have to send it again without knowing whether it was sent before, e.g. after the server stopped. The email queue doesn't add a message with an ID that it has, and a message that is sent directly has it in its Message-Id, by which many mail servers leave out a second one.

```csharp
public Guid? Uid { get; set; }
```

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)