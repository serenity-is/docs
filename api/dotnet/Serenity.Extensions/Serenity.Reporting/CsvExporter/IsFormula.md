# CsvExporter.IsFormula method

Whether a spreadsheet could run the text as a formula: it starts with one of `= + - @`, also in their full-width form, a tab or a carriage return, after any spaces, as some programs skip them.

```csharp
public static bool IsFormula(string? text)
```

| parameter | description |
| --- | --- |
| text | The text. |

## See Also

* class [CsvExporter](../CsvExporter.md)