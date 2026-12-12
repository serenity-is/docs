# ListExportFilter.IsColumnsOfList method

Whether the columns type is of the list that the action returns: the row of the columns type, see BasedOnRowAttribute, and the row of the ListResponse of the action are the same type or have the same table. True when one of them is not known.

```csharp
protected virtual bool IsColumnsOfList(Type columnsType, ActionDescriptor descriptor)
```

| parameter | description |
| --- | --- |
| columnsType | The columns type. |
| descriptor | The descriptor of the action. |

## See Also

* class [ListExportFilter](../ListExportFilter.md)