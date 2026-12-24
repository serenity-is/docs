# CsvExporter.FormatValue method

Formats a value for CSV in a way that does not depend on a culture.

```csharp
public static string FormatValue(object? value, bool escapeFormulas = true)
```

| parameter | description |
| --- | --- |
| value | The value. |
| escapeFormulas | Whether to put a ' before a text that a spreadsheet would run as a formula, see [`EscapeFormula`](./EscapeFormula.md). |

## Return Value

The text of the value, not quoted.

## See Also

* class [CsvExporter](../CsvExporter.md)