# ICsvExporter.Export method

Exports data with the given columns to CSV.

```csharp
public byte[] Export(IEnumerable data, IEnumerable<ReportColumn> columns, 
    CsvExportOptions? options = null)
```

| parameter | description |
| --- | --- |
| data | The data, rows, dictionaries or other objects. |
| columns | The columns, whose decorators are applied to their values. |
| options | The options, or null for the defaults. |

## Return Value

The CSV file, in UTF-8.

## See Also

* class [ReportColumn](../../../Serenity.Net.Services/Serenity.Reporting/ReportColumn.md)
* class [CsvExportOptions](../CsvExportOptions.md)
* interface [ICsvExporter](../ICsvExporter.md)