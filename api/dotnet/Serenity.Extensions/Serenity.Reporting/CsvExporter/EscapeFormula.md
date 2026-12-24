# CsvExporter.EscapeFormula method

Puts a ' before a text that a spreadsheet would run as a formula, see [`IsFormula`](./IsFormula.md), and also after each semicolon, tab and line break in it that such a text follows: a program that expects another separator than the one of the file, e.g. Excel in many European languages, starts a new cell there. As lists and phone numbers can have a - or + there, these two are only escaped when the line goes on like a formula that could do something, with one of `( | !`.

```csharp
public static string EscapeFormula(string text, string? separator = null)
```

| parameter | description |
| --- | --- |
| text | The text. |
| separator | The separator of the file, a comma by default. With another one, the text after a comma is escaped as well. |

## Return Value

The text, not quoted.

## See Also

* class [CsvExporter](../CsvExporter.md)