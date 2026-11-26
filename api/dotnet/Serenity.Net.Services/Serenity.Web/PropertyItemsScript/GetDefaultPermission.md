# PropertyItemsScript.GetDefaultPermission method

Gets the default permission for a form or columns type, which is the ReadPermission attribute on the row type specified with the BasedOnRow attribute. As with rows, if the row has no ReadPermission, access is denied.

```csharp
public static string? GetDefaultPermission(Type type)
```

| parameter | description |
| --- | --- |
| type | Form or columns type |

## Return Value

The read permission of the row, Deny if the row has none, or null if the type has no BasedOnRow attribute

## See Also

* class [PropertyItemsScript](../PropertyItemsScript.md)