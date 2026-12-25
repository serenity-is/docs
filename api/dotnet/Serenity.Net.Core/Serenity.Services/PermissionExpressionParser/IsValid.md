# PermissionExpressionParser.IsValid method

Returns true if a permission can be checked by [`HasPermission`](./HasPermission.md), i.e. it is a single permission key, or a logical expression that is written correctly. An empty one is valid, as being required is another concern.

```csharp
public static bool IsValid(string? permission)
```

| parameter | description |
| --- | --- |
| permission | Permission or permission expression |

## See Also

* class [PermissionExpressionParser](../PermissionExpressionParser.md)