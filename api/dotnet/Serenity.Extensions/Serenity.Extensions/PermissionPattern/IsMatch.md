# PermissionPattern.IsMatch method

Checks whether a permission key matches a pattern.

```csharp
public static bool IsMatch(string? pattern, string? permissionKey)
```

| parameter | description |
| --- | --- |
| pattern | The pattern, e.g. "Administration:*". |
| permissionKey | The permission key, e.g. "Administration:Security". |

## Return Value

True when the key matches the pattern.

## See Also

* class [PermissionPattern](../PermissionPattern.md)