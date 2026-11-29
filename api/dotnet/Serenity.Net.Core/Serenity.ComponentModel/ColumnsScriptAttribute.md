# ColumnsScriptAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that this type should generate a columns script, which contains information about properties in this type and is an array of PropertyItem objects. Column scripts can be accessed from the client side using Serenity.getColumns("Key").

```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class ColumnsScriptAttribute : Attribute, IPropertyItemsTextPrefixProvider
```

## Public Members

| name | description |
| --- | --- |
| [ColumnsScriptAttribute](ColumnsScriptAttribute/ColumnsScriptAttribute.md)() | Initializes a new instance of the [`ColumnsScriptAttribute`](./ColumnsScriptAttribute.md) class. The key of the columns script will be the full name of the type this is placed on. |
| [ColumnsScriptAttribute](ColumnsScriptAttribute/ColumnsScriptAttribute.md)(…) | Initializes a new instance of the [`ColumnsScriptAttribute`](./ColumnsScriptAttribute.md) class. |
| [InferKey](ColumnsScriptAttribute/InferKey.md) { get; set; } | Indicates whether the key should be inferred automatically from the type name, module name and namespace. |
| [Key](ColumnsScriptAttribute/Key.md) { get; } | Gets the key. If no key is set, and InferKey is true, the key will be inferred automatically from the type name, module name and namespace. If InferKey is false, the key is full type name of the type this attribute is placed on. |
| [LocalTextPrefix](ColumnsScriptAttribute/LocalTextPrefix.md) { get; set; } | If set, modifies the local text prefix that should be used instead of the automatically calculated one from Key and Namespace |
| [Permission](ColumnsScriptAttribute/Permission.md) { get; set; } | Permission required to access the columns script. If not set, the script is public, unless the PropertyItemsScripts:PublicByDefault option is false, in which case the ReadPermission of the row type in its BasedOnRow attribute is used (DENY if the row has none), or PropertyItemsScripts:FallbackPermission (DENY by default) if there is no BasedOnRow attribute. |
| [Revision](ColumnsScriptAttribute/Revision.md) { get; set; } | Optional revision number for the columns layout. Changing this value resets persisted personal grid column layouts from different revisions on restore. 0 means no revision. |
| [GetPropertyItemsTextPrefix](ColumnsScriptAttribute/GetPropertyItemsTextPrefix.md)(…) | Gets the prefix of the local text keys of the columns: [`LocalTextPrefix`](./ColumnsScriptAttribute/LocalTextPrefix.md) when it is set, or `Columns.`, the key of the columns and a dot. |
| static [AutoColumnsKeyFor](ColumnsScriptAttribute/AutoColumnsKeyFor.md)(…) | Gets the automatically inferred columns key for the specified type. |

## See Also

* interface [IPropertyItemsTextPrefixProvider](../Serenity.Abstractions/IPropertyItemsTextPrefixProvider.md)
* **Source:** *[ColumnsScriptAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/ComponentModel/Extensibility/ColumnsScriptAttribute.cs)*