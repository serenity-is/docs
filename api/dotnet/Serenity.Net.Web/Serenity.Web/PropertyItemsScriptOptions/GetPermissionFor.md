# PropertyItemsScriptOptions.GetPermissionFor method

Determines the permission for a form or columns type.

```csharp
public string? GetPermissionFor(Type type, string? explicitPermission)
```

| parameter | description |
| --- | --- |
| type | Form or columns type |
| explicitPermission | Permission specified in its attribute |

## Return Value

The permission, or null if the script should be public

## See Also

* class [PropertyItemsScriptOptions](../PropertyItemsScriptOptions.md)