# EmailSendOptions.Purpose property

What the message is for, e.g. "PasswordReset" or "Invoice", which the email queue shows and filters by. Unlike [`Template`](./Template.md), it stays the same when the template of the message changes; see [`EmailPurposes`](../EmailPurposes.md) for the ones of the framework.

```csharp
public string? Purpose { get; set; }
```

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)