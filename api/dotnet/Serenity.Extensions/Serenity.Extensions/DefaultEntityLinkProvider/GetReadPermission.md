# DefaultEntityLinkProvider.GetReadPermission method

Gets the read permission of the row of a row identifier, or null when there is no such row, or it has none, as the list of a row without a read permission is denied.

```csharp
protected virtual string? GetReadPermission(string? entityType)
```

| parameter | description |
| --- | --- |
| entityType | The row identifier. |

## See Also

* class [DefaultEntityLinkProvider](../DefaultEntityLinkProvider.md)