# ListExportFilter.GetFileName method

Gets a file name that is safe to use, from the name that the caller asked for, or from the columns key and the current time when it did not ask for one.

```csharp
public static string GetFileName(string? fileName, string? columnsKey)
```

| parameter | description |
| --- | --- |
| fileName | The name that the caller asked for, without an extension. |
| columnsKey | The columns key of the export. |

## See Also

* class [ListExportFilter](../ListExportFilter.md)