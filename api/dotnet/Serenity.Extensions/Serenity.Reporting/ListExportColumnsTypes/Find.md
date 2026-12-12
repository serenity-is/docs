# ListExportColumnsTypes.Find method

Finds the columns type of a key.

```csharp
public Type? Find(string key, out string? permission)
```

| parameter | description |
| --- | --- |
| key | The key of the columns script of the type, e.g. "Northwind.Order". |
| permission | The permission that its columns script requires, null when it is public. |

## Return Value

The columns type, or null when no columns script has the key.

## See Also

* class [ListExportColumnsTypes](../ListExportColumnsTypes.md)