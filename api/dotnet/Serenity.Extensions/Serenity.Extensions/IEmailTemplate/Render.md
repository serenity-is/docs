# IEmailTemplate.Render method

Renders the template with the values.

```csharp
public string Render(IReadOnlyDictionary<string, object?> values, CultureInfo? culture = null)
```

| parameter | description |
| --- | --- |
| values | The values of the placeholders, by name. |
| culture | The culture the numbers and dates are formatted in, or null for the invariant culture. |

## Exceptions

| exception | condition |
| --- | --- |
| [EmailTemplateException](../EmailTemplateException.md) | The template uses a value that is not given, or fails. |

## See Also

* interface [IEmailTemplate](../IEmailTemplate.md)