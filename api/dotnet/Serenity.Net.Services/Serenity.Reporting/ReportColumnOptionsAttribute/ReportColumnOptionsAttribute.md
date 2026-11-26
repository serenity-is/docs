# ReportColumnOptionsAttribute constructor

Sets the options of the report column of a property, e.g. the kind of its values and its total, which [`ReportColumnConverter`](../ReportColumnConverter.md) copies to the [`ReportColumn`](../ReportColumn.md) it creates.

```csharp
public ReportColumnOptionsAttribute(ReportValueKind kind = ReportValueKind.Default)
```

| parameter | description |
| --- | --- |
| kind | The kind of the values of the column. |

## See Also

* enum [ReportValueKind](../ReportValueKind.md)
* class [ReportColumnOptionsAttribute](../ReportColumnOptionsAttribute.md)