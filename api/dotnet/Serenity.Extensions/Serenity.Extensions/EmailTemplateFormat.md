# EmailTemplateFormat enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The format of the text an email template renders, which decides whether the values are HTML encoded.

```csharp
public enum EmailTemplateFormat
```

## Values

| name | value | description |
| --- | --- | --- |
| Text | `0` | Plain text, e.g. a subject or a plain text part, whose values are written as they are. |
| Html | `1` | HTML, whose values are HTML encoded unless they are written with `raw`. |

## See Also

* **Source:** *[EmailTemplateFormat.cs](https://github.com/serenity-is/Serenity/blob/fa9bd80925bdce1a68ed9dbfef8f7c1b538f1d2c/common-features/src/extensions/Modules/EmailSender/EmailTemplateFormat.cs)*