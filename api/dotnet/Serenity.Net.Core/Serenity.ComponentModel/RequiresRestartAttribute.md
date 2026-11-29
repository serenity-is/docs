# RequiresRestartAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Tells that a change of a setting, or of any setting of a class, only applies after the application restarts, e.g. as its value is read once at startup. A settings page says so next to the setting.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = false)]
public class RequiresRestartAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [RequiresRestartAttribute](RequiresRestartAttribute/RequiresRestartAttribute.md)() | The default constructor. |

## See Also

* **Source:** *[RequiresRestartAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/ComponentModel/Extensibility/RequiresRestartAttribute.cs)*