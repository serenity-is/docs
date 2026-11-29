# OverlayConfigAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Makes the value of a property of a [`DbSettingsAttribute`](./DbSettingsAttribute.md) class, when it is set in the database, also the value of another configuration key, e.g. "Localization:BaseLanguage", so that the existing options class of that section gets it. This is the only way a value from the database can reach a key outside the "DbSettings" section, and only the one key that is named here.

```csharp
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public class OverlayConfigAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [OverlayConfigAttribute](OverlayConfigAttribute/OverlayConfigAttribute.md)(…) | Creates an instance of the attribute for a configuration key. (2 constructors) |
| [Key](OverlayConfigAttribute/Key.md) { get; } | The full configuration key that is overlaid. |
| [OptionsType](OverlayConfigAttribute/OptionsType.md) { get; } | The options class of the overlaid property, when the attribute was created with one. |

## See Also

* **Source:** *[OverlayConfigAttribute.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/ComponentModel/Extensibility/OverlayConfigAttribute.cs)*