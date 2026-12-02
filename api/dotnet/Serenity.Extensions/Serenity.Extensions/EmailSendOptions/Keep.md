# EmailSendOptions.Keep property

Whether the email queue keeps the message: the cleanup of the old emails and the purge of its page don't remove it. The settings of the queue can keep the messages of a purpose, whatever this is. A message that is sent directly is not affected.

```csharp
public bool Keep { get; set; }
```

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)