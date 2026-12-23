# BasePermissionKeyLister.SplitPermissions method

Splits a permission into its permission keys, if it is a logical expression, as PermissionExpressionParser reads it when it is checked, e.g. "A:X", "B:Y" and "C:Z" for "(A:X &#x7C; B:Y) &amp; !C:Z".

```csharp
protected virtual IEnumerable<string> SplitPermissions(string permission)
```

| parameter | description |
| --- | --- |
| permission | Permission, or permission expression |

## Return Value

The permission keys

## See Also

* class [BasePermissionKeyLister](../BasePermissionKeyLister.md)