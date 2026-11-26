# BasePermissionService.HasPermission method

Returns true if the current user has the permission. The permission may also be a logical expression with `!`, `&`, `|` and parentheses, e.g. "A&#x7C;B", in which case each permission key in it is checked separately with [`HasPermissionKey`](./HasPermissionKey.md). Override [`HasPermissionKey`](./HasPermissionKey.md) to change how a single permission key is checked, so that the checks apply to each key in an expression.

```csharp
public bool HasPermission(string permission)
```

| parameter | description |
| --- | --- |
| permission | Permission key or expression |

## See Also

* class [BasePermissionService](../BasePermissionService.md)