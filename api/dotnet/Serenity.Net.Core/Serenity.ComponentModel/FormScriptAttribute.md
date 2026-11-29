# FormScriptAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that this type should generate a form script, which contains information about properties in this type and is an array of PropertyItem objects. Form scripts can be accessed from the client side using Serenity.getForm("Key").

```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class FormScriptAttribute : Attribute, IPropertyItemsTextPrefixProvider
```

## Public Members

| name | description |
| --- | --- |
| [FormScriptAttribute](FormScriptAttribute/FormScriptAttribute.md)() | Initializes a new instance of the [`FormScriptAttribute`](./FormScriptAttribute.md) class. The key of the form script will be the full name of the type this is placed on. |
| [FormScriptAttribute](FormScriptAttribute/FormScriptAttribute.md)(…) | Initializes a new instance of the [`FormScriptAttribute`](./FormScriptAttribute.md) class. |
| [InferKey](FormScriptAttribute/InferKey.md) { get; set; } | Indicates whether the key should be inferred automatically from the type name, module name and namespace. For compat, this defaults to false, resulting in using the full type name as the key. |
| [Key](FormScriptAttribute/Key.md) { get; } | Gets the key. If no key is set, and InferKey is true, the key will be inferred automatically from the type name, module name and namespace. If InferKey is false, the key is full type name of the type this attribute is placed on. |
| [LocalTextPrefix](FormScriptAttribute/LocalTextPrefix.md) { get; set; } | If set, modifies the local text prefix that should be used instead of the automatically calculated one from Key and Namespace |
| [Permission](FormScriptAttribute/Permission.md) { get; set; } | Permission required to access the form script. If not set, the script is public, unless the PropertyItemsScripts:PublicByDefault option is false, in which case the ReadPermission of the row type in its BasedOnRow attribute is used (DENY if the row has none), or PropertyItemsScripts:FallbackPermission (DENY by default) if there is no BasedOnRow attribute. Use "*" for forms that should be available to anonymous users, like a login form. |
| [GetPropertyItemsTextPrefix](FormScriptAttribute/GetPropertyItemsTextPrefix.md)(…) | Gets the prefix of the local text keys of the form: [`LocalTextPrefix`](./FormScriptAttribute/LocalTextPrefix.md) when it is set, or `Forms.`, the key of the form and a dot. |
| static [AutoFormKeyFor](FormScriptAttribute/AutoFormKeyFor.md)(…) | Gets the automatically inferred form key for the specified type. |

## See Also

* interface [IPropertyItemsTextPrefixProvider](../Serenity.Abstractions/IPropertyItemsTextPrefixProvider.md)
* **Source:** *[FormScriptAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/ComponentModel/Extensibility/FormScriptAttribute.cs)*