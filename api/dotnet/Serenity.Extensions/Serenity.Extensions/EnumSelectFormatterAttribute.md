# EnumSelectFormatterAttribute class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

An attribute that sets the formatter type to `Serenity.Extensions.EnumSelectFormatter` and its options.

```csharp
[AttributeUsage(AttributeTargets.All)]
public class EnumSelectFormatterAttribute : CustomFormatterAttribute
```

## Public Members

| name | description |
| --- | --- |
| [EnumSelectFormatterAttribute](EnumSelectFormatterAttribute/EnumSelectFormatterAttribute.md)() | Creates a new instance of the `EnumSelectFormatterAttribute` class. |
| [EnumSelectFormatterAttribute](EnumSelectFormatterAttribute/EnumSelectFormatterAttribute.md)(…) | Creates a new instance of the `EnumSelectFormatterAttribute` class for an enum or a StringEnum type, setting [`EnumKey`](./EnumSelectFormatterAttribute/EnumKey.md) to its key, so it does not have to be written by hand, e.g. when the key is inferred from a module attribute. |
| [AllowClear](EnumSelectFormatterAttribute/AllowClear.md) { get; set; } | Gets or sets the `allowClear` option. |
| [EmptyItemText](EnumSelectFormatterAttribute/EmptyItemText.md) { get; set; } | Gets or sets the `emptyItemText` option. |
| [EnumKey](EnumSelectFormatterAttribute/EnumKey.md) { get; set; } | Gets or sets the `enumKey` option. |
| const [Key](EnumSelectFormatterAttribute/Key.md) | The formatter type key. |

## See Also

* class [CustomFormatterAttribute](../../Serenity.Net.Core/Serenity.ComponentModel/CustomFormatterAttribute.md)
* **Source:** *[Extensions.EnumSelectFormatterAttribute.cs](https://github.com/serenity-is/Serenity/blob/2628abed3096f4ef947f5a72a8004e20a06da358/common-features/src/extensions/Imports/ClientTypes/Extensions.EnumSelectFormatterAttribute.cs)*