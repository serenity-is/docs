# ServiceAuthorizationExtensions.GetHistoryPermission method

Gets the permission to see the history of the records of a row type: its HistoryPermissionAttribute, else its ReadPermissionAttribute, or null when it has neither, which should be denied.

```csharp
public static string? GetHistoryPermission(Type rowType)
```

| parameter | description |
| --- | --- |
| rowType | The row type. |

## See Also

* class [ServiceAuthorizationExtensions](../ServiceAuthorizationExtensions.md)