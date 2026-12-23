# SqlSyntax.IsPlainText method

Determines whether the string only has characters that stay as they are, or become a question mark or a similar letter, in a connection whose character set doesn't have them. The others, e.g. typographic quotes, should be sent as a parameter, not as a part of the SQL text.

```csharp
public static bool IsPlainText(string? s)
```

| parameter | description |
| --- | --- |
| s | The string. |

## Return Value

True if the text only has such characters.

## See Also

* class [SqlSyntax](../SqlSyntax.md)