# ExcelFormatConverter.Convert method

Converts a format. The standard formats, e.g. `n2` or `D`, are the ones of the current culture. The custom ones are mostly the same in Excel, so only what is different in them is converted.

```csharp
public static string? Convert(string? format, Type? dataType)
```

| parameter | description |
| --- | --- |
| format | The format. |
| dataType | The type of the values. A standard format without it is left as it is. |

## Return Value

The format of Excel, or null for the one that Excel chooses.

## See Also

* class [ExcelFormatConverter](../ExcelFormatConverter.md)