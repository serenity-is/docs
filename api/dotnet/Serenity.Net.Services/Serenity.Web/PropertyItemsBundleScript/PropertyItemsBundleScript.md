# PropertyItemsBundleScript constructor

Creates a new instance of the class.

```csharp
public PropertyItemsBundleScript(IEnumerable<PropertyItemsScript> scripts, 
    IPermissionService? permissions)
```

| parameter | description |
| --- | --- |
| scripts | Form and/or columns scripts |
| permissions | Permission service. If null, scripts that require a permission are never included. |

## See Also

* class [PropertyItemsScript](../PropertyItemsScript.md)
* interface [IPermissionService](../../../Serenity.Net.Core/Serenity.Abstractions/IPermissionService.md)
* class [PropertyItemsBundleScript](../PropertyItemsBundleScript.md)