# ListExportOptions.Enabled property

Whether List calls can be exported. When false, a List call that asks for an export is refused. Defaults to true. An endpoint or an action can turn it off for itself with [`ListExportAttribute`](../ListExportAttribute.md).

```csharp
public bool Enabled { get; set; }
```

## See Also

* class [ListExportOptions](../ListExportOptions.md)