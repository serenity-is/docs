# ExcelExportOptions.MaxParallelLargeExports property

How many large files can be written at once, as they need a lot of memory. The others wait. Defaults to 4. Zero or less is no limit.

```csharp
public int MaxParallelLargeExports { get; set; }
```

## See Also

* class [ExcelExportOptions](../ExcelExportOptions.md)