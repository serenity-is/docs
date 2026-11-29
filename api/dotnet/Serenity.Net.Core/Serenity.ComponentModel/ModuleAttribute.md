# ModuleAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets the module name for the row. The module name is usually the folder name under the ~/Modules folder that the entity resides in.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
public class ModuleAttribute : Attribute
```

| parameter | description |
| --- | --- |
| module | The module. |

## Public Members

| name | description |
| --- | --- |
| [ModuleAttribute](ModuleAttribute/ModuleAttribute.md)(…) | Sets the module name for the row. The module name is usually the folder name under the ~/Modules folder that the entity resides in. |
| [Value](ModuleAttribute/Value.md) { get; } | Gets the module. |
| static readonly [NamespaceSuffixes](ModuleAttribute/NamespaceSuffixes.md) | The last parts of the namespaces that say what kind of types a namespace has, by the conventions of Serenity, e.g. ".Entities" or ".Forms", and so are never part of the name of a module. |
| static [AutoModuleFor](ModuleAttribute/AutoModuleFor.md)(…) | Gets the module of a namespace: the namespace without its first part, which is usually the root namespace of the project, and without the last part when it is one of the [`NamespaceSuffixes`](./ModuleAttribute/NamespaceSuffixes.md), e.g. `Northwind` for `MyApp.Northwind.Entities`. What is left of a namespace with one part is the module itself, e.g. `MyApp` for `MyApp.Forms`. (2 methods) |

## Remarks

Initializes a new instance of the [`ModuleAttribute`](./ModuleAttribute.md) class.

## See Also

* **Source:** *[ModuleAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/ComponentModel/Common/ModuleAttribute.cs)*