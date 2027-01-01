# EnumEditorAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that the target property should use a "Enum" editor.

```csharp
[AttributeUsage(AttributeTargets.All)]
public class EnumEditorAttribute : CustomEditorAttribute
```

## Public Members

| name | description |
| --- | --- |
| [EnumEditorAttribute](EnumEditorAttribute/EnumEditorAttribute.md)() | Initializes a new instance of the [`EnumEditorAttribute`](./EnumEditorAttribute.md) class. |
| [EnumEditorAttribute](EnumEditorAttribute/EnumEditorAttribute.md)(…) | Initializes a new instance of the [`EnumEditorAttribute`](./EnumEditorAttribute.md) class for a numeric enum or a [`StringEnum`](../Serenity/StringEnum.md) type, which is needed for a property that is not typed with it, e.g. a string property that holds the values of a [`StringEnum`](../Serenity/StringEnum.md). (2 constructors) |
| [AllowClear](EnumEditorAttribute/AllowClear.md) { get; set; } | Gets or sets a value indicating whether to allow clearing. |
| [CheckList](EnumEditorAttribute/CheckList.md) { get; set; } | Shows a multiple editor as a checklist, see [`CheckList`](./LookupEditorBaseAttribute/CheckList.md). |
| [Delimited](EnumEditorAttribute/Delimited.md) { get; set; } | Use comma separated string instead of an array to serialize values. |
| [EnumKey](EnumEditorAttribute/EnumKey.md) { get; set; } | Gets or sets the key of the enum or string enumeration, which is determined from the type of the property when it is typed with one. |
| [Flags](EnumEditorAttribute/Flags.md) { get; set; } | Indicates whether the enum should be treated as a flags enum, allowing multiple selections. |
| [KeepUnlistedValues](EnumEditorAttribute/KeepUnlistedValues.md) { get; set; } | Whether a value that is not in the enum, e.g. of a member that is removed from it, is kept, and shown as it is with an exclamation icon, so that the user sees what is stored, and can clear it or select another. Otherwise the editor clears it when a dialog loads its record, which then saves it as empty. When it is not set, the editor uses ComboboxEditor.defaults.keepUnlistedValues, which is false unless the application changes it. |
| [MaxSummaryItems](EnumEditorAttribute/MaxSummaryItems.md) { get; set; } | How many of the selected members the summary of a checklist, see [`CheckList`](./EnumEditorAttribute/CheckList.md), names before it counts the rest, see [`MaxSummaryItems`](./LookupEditorBaseAttribute/MaxSummaryItems.md), of which [`SummaryCountOnly`](./EnumEditorAttribute/SummaryCountOnly.md) names none and shows only how many are selected, and [`SummaryNamesAll`](./EnumEditorAttribute/SummaryNamesAll.md) names them all, which is what ComboboxEditor.defaults.maxSummaryItems, that the editor uses when it is not set, is by default. The other negative values are reserved for summaries to come. |
| [MinimumResultsForSearch](EnumEditorAttribute/MinimumResultsForSearch.md) { get; set; } | The minimum number of results that must be initially (after opening the dropdown for the first time) populated in order to keep the search field. This is useful for cases where local data is used with just a few results, in which case the search box is not very useful and wastes screen space. [`AlwaysShowSearch`](./EnumEditorAttribute/AlwaysShowSearch.md) shows it for any number of results, which is what the editor does when it is not set, unless ComboboxEditor.defaults.minimumResultsForSearch says otherwise, and [`NeverShowSearch`](./EnumEditorAttribute/NeverShowSearch.md), or any other negative value, hides it permanently. |
| [Multiple](EnumEditorAttribute/Multiple.md) { get; set; } | Allow multiple selection. Make sure your field is a List. You may also set CommaSeparated to use a string field. |
| [PlaceholderIcon](EnumEditorAttribute/PlaceholderIcon.md) { get; set; } | The icon of the placeholder, see [`PlaceholderIcon`](./LookupEditorBaseAttribute/PlaceholderIcon.md). |
| [SelectAll](EnumEditorAttribute/SelectAll.md) { get; set; } | Whether a checklist, see [`CheckList`](./EnumEditorAttribute/CheckList.md), has an item that selects all the members, or clears them when they are all selected, see [`SelectAll`](./LookupEditorBaseAttribute/SelectAll.md). Default is true. |
| const [AlwaysShowSearch](EnumEditorAttribute/AlwaysShowSearch.md) | The value of [`MinimumResultsForSearch`](./EnumEditorAttribute/MinimumResultsForSearch.md) that shows the search field for any number of results, see [`AlwaysShowSearch`](./LookupEditorBaseAttribute/AlwaysShowSearch.md). |
| const [Key](EnumEditorAttribute/Key.md) | Editor type key |
| const [NeverShowSearch](EnumEditorAttribute/NeverShowSearch.md) | The value of [`MinimumResultsForSearch`](./EnumEditorAttribute/MinimumResultsForSearch.md) that hides the search field permanently, see [`NeverShowSearch`](./LookupEditorBaseAttribute/NeverShowSearch.md). |
| const [SummaryCountOnly](EnumEditorAttribute/SummaryCountOnly.md) | The value of [`MaxSummaryItems`](./EnumEditorAttribute/MaxSummaryItems.md) that names none of the selected items, and shows only how many are selected, see [`SummaryCountOnly`](./LookupEditorBaseAttribute/SummaryCountOnly.md). |
| const [SummaryNamesAll](EnumEditorAttribute/SummaryNamesAll.md) | The value of [`MaxSummaryItems`](./EnumEditorAttribute/MaxSummaryItems.md) that names all the selected items, see [`SummaryNamesAll`](./LookupEditorBaseAttribute/SummaryNamesAll.md). |

## See Also

* class [CustomEditorAttribute](./CustomEditorAttribute.md)
* **Source:** *[EnumEditorAttribute.cs](https://github.com/serenity-is/Serenity/blob/ac5f71d272fadfb1e7800adb26671b0166a1459f/src/core/ComponentModel/PropertyGrid/EditorTypes/EnumEditorAttribute.cs)*