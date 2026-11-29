# IPropertyItemsTextPrefixProvider interface
**namespace:** *[Serenity.Abstractions](../README.md#serenity.abstractions-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

An interface implemented by type attributes whose classes have property items, e.g. a form, the columns of a grid or the options of something, to tell the prefix of the local text keys that the texts of their properties imply. The display name of a property then has the key `prefix + PropertyName`, its hint `prefix + PropertyName + "_Hint"` and so on, with the texts of the attributes as their defaults, see [`PropertyItemsLocalTextRegistration`](../Serenity.Localization/PropertyItemsLocalTextRegistration.md).

```csharp
public interface IPropertyItemsTextPrefixProvider
```

## Members

| name | description |
| --- | --- |
| [GetPropertyItemsTextPrefix](IPropertyItemsTextPrefixProvider/GetPropertyItemsTextPrefix.md)(…) | Gets the prefix of the local text keys of the property items of a type, which ends with a dot, e.g. `Forms.Northwind.Customer.`, or null when the type has none. |

## See Also

* **Source:** *[IPropertyItemsTextPrefixProvider.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/Localization/IPropertyItemsTextPrefixProvider.cs)*