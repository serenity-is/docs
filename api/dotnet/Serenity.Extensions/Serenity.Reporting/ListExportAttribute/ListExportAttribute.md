# ListExportAttribute constructor

Changes how [`ListExportFilter`](../ListExportFilter.md) exports the List calls of an endpoint or of one of its actions, e.g. `[ListExport(false)]` to not allow it, or `[ListExport(Permission = "Northwind:Export")]` to require a permission for it. One on an action is used instead of one on its endpoint.

```csharp
public ListExportAttribute(bool enabled = true)
```

| parameter | description |
| --- | --- |
| enabled | Whether the List calls can be exported. |

## See Also

* class [ListExportAttribute](../ListExportAttribute.md)