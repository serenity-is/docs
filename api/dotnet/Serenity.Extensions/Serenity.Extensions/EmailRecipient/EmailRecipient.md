# EmailRecipient constructor

A recipient of a message, with what is known about it besides its address: the user it is, which the email queue keeps to list the emails of a user, and the values the placeholders of a personalized message are filled with, e.g. `Dear {{ DisplayName }}` or `{{ Branch }}`.

```csharp
public EmailRecipient(string Address)
```

| parameter | description |
| --- | --- |
| Address | The email address. |

## See Also

* record [EmailRecipient](../EmailRecipient.md)