# PropertyItemsLocalTextRegistration class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Contains initialization methods for adding local text keys implicitly defined by DisplayNameAttribute, [`TabAttribute`](../Serenity.ComponentModel/TabAttribute.md), [`PlaceholderAttribute`](../Serenity.ComponentModel/PlaceholderAttribute.md), [`HintAttribute`](../Serenity.ComponentModel/HintAttribute.md), [`SelectItemAttribute`](../Serenity.ComponentModel/SelectItemAttribute.md), etc. attributes used in Form definitions.

```csharp
public static class PropertyItemsLocalTextRegistration
```

## Public Members

| name | description |
| --- | --- |
| static [AddPropertyItemsTexts](PropertyItemsLocalTextRegistration/AddPropertyItemsTexts.md)(…) | Adds local text translations defined implicitly by DisplayNameAttribute, [`TabAttribute`](../Serenity.ComponentModel/TabAttribute.md), [`PlaceholderAttribute`](../Serenity.ComponentModel/PlaceholderAttribute.md), [`HintAttribute`](../Serenity.ComponentModel/HintAttribute.md), etc. attributes used in Column/Form definitions. |
| static [GetPropertyItemsTextPrefix](PropertyItemsLocalTextRegistration/GetPropertyItemsTextPrefix.md)(…) | Gets the local text key prefix of the property items of the given type, which one of its attributes that implement [`IPropertyItemsTextPrefixProvider`](../Serenity.Abstractions/IPropertyItemsTextPrefixProvider.md) tells, e.g. a [`FormScriptAttribute`](../Serenity.ComponentModel/FormScriptAttribute.md) (`Forms.Northwind.Customer.`) or a [`ColumnsScriptAttribute`](../Serenity.ComponentModel/ColumnsScriptAttribute.md). When a type has several, the one of a form comes first, then the one of columns, as before, and then the others. |
| static [IsLocalTextKeyCandidate](PropertyItemsLocalTextRegistration/IsLocalTextKeyCandidate.md)(…) | Returns `true` if the text value can be a local text key that could be passed to the client side. |

## See Also

* **Source:** *[PropertyItemsLocalTextRegistration.cs](https://github.com/serenity-is/Serenity/blob/a4842a60049901fa3af24426a1275a3c6a3ee6c3/src/core/Localization/PropertyItemsLocalTextRegistration.cs)*