# PermissionExpressionParser.ToOperand method

Gets a permission in the form that it can be used in as a part of an expression: another expression is put in parentheses, and a permission key that contains spaces in double quotes.

```csharp
public static string ToOperand(string permission)
```

| parameter | description |
| --- | --- |
| permission | Permission or permission expression |

## See Also

* class [PermissionExpressionParser](../PermissionExpressionParser.md)