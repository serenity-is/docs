# ScribanEmailTemplateRenderer.Escape method

Returns the text in a block that the template reads as it is, e.g. a name of a record that is rendered into the body of a personalized message, which must not be read as template text even if it has "{{" in it. The text is not HTML encoded here.

```csharp
public static string Escape(string? text)
```

| parameter | description |
| --- | --- |
| text | The text. |

## See Also

* class [ScribanEmailTemplateRenderer](../ScribanEmailTemplateRenderer.md)