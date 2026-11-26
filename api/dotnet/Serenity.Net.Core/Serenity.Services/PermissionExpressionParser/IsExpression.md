# PermissionExpressionParser.IsExpression method

Returns true if the permission is a logical expression, e.g. contains `!`, `&`, `|` or parentheses, rather than a single permission key.

```csharp
public static bool IsExpression(string? permission)
```

| parameter | description |
| --- | --- |
| permission | Permission or permission expression |

## See Also

* class [PermissionExpressionParser](../PermissionExpressionParser.md)