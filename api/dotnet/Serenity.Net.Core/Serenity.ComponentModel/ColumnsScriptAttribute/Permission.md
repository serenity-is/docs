# ColumnsScriptAttribute.Permission property

Permission required to access the columns script. If not set, the script is public, unless the PropertyItemsScripts:PublicByDefault option is false, in which case the ReadPermission of the row type in its BasedOnRow attribute is used (DENY if the row has none), or PropertyItemsScripts:FallbackPermission (DENY by default) if there is no BasedOnRow attribute.

```csharp
public string? Permission { get; set; }
```

## See Also

* class [ColumnsScriptAttribute](../ColumnsScriptAttribute.md)