# EmailSendOptions.Personalize property

Whether the subject and the text parts of the message are templates that are filled for each recipient, e.g. `Dear {{ DisplayName }}`, see [`GetTemplateValues`](../EmailRecipient/GetTemplateValues.md). Only a message sent Individually can be personalized. Text that is not part of the template itself, e.g. the name of a record that was rendered into the body, must not be read as template text, see [`Escape`](../ScribanEmailTemplateRenderer/Escape.md).

```csharp
public bool Personalize { get; set; }
```

## See Also

* class [EmailSendOptions](../EmailSendOptions.md)