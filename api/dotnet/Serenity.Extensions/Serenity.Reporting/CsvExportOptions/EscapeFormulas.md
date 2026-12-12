# CsvExportOptions.EscapeFormulas property

Whether texts that a spreadsheet would run as a formula, which start with =, +, -, @, a tab or a carriage return, get a ' before them, as a CSV of data that users typed could otherwise run their formulas when it is opened. Defaults to true.

```csharp
public bool EscapeFormulas { get; set; }
```

## See Also

* class [CsvExportOptions](../CsvExportOptions.md)