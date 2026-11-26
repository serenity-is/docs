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
| static [GetPropertyItemsTextPrefix](PropertyItemsLocalTextRegistration/GetPropertyItemsTextPrefix.md)(…) | Gets the form/column local text key prefix for the given type. |
| static [IsLocalTextKeyCandidate](PropertyItemsLocalTextRegistration/IsLocalTextKeyCandidate.md)(…) | Returns `true` if the text value can be a local text key that could be passed to the client side. |

## See Also

* **Source:** *[PropertyItemsLocalTextRegistration.cs](https://github.com/serenity-is/Serenity/blob/c8a492e7ad46c05dbf617811972eb13279e91644/src/core/Localization/PropertyItemsLocalTextRegistration.cs)*