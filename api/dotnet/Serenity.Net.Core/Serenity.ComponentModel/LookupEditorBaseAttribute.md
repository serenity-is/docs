# LookupEditorBaseAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Base class for lookup based editor types.

```csharp
[AttributeUsage(AttributeTargets.All)]
public abstract class LookupEditorBaseAttribute : CustomEditorAttribute
```

| parameter | description |
| --- | --- |
| editorType | Type of the editor. |

## Public Members

| name | description |
| --- | --- |
| [AllowClear](LookupEditorBaseAttribute/AllowClear.md) { get; set; } | Whether the selection can be cleared. When it is not set, the editor allows it when it has a placeholder, e.g. an empty item text, and not otherwise. It is a plain boolean, as a nullable one is not a valid argument of an attribute, and an option that is not set is told apart by not being in the options. |
| [Async](LookupEditorBaseAttribute/Async.md) { get; set; } | Loads the lookup in async mode, default false. |
| [AutoComplete](LookupEditorBaseAttribute/AutoComplete.md) { get; set; } | Allows dynamically creating new options from text input by the user in the search box. This option should only be used for free text inputs, not ID / Text pairs. When this option is enabled, InplaceAdd cannot be used. A newly created option will have the same ID / Text as the user-entered text. |
| [CascadeField](LookupEditorBaseAttribute/CascadeField.md) { get; set; } | Cascade filtering field (items will be filtered on this key, e.g. CountryID). Make sure you have the [LookupInclude] attribute on this field of the lookup row, otherwise you'll have empty results as this field won't be available on the client side. |
| [CascadeFrom](LookupEditorBaseAttribute/CascadeFrom.md) { get; set; } | ID (can be relative) of the editor that this editor will cascade from, e.g. Country. |
| [CascadeValue](LookupEditorBaseAttribute/CascadeValue.md) { get; set; } | Cascade filtering value, usually set by the CascadeFrom editor, e.g. the integer value of CountryID. If null or empty, and CascadeField is set, all items are filtered. |
| [CheckList](LookupEditorBaseAttribute/CheckList.md) { get; set; } | Shows a multiple editor as a checklist, instead of a combobox with a choice for each selected item: the results have check boxes, of which the ones that are selected stay in the list, the first item selects all the results that are shown, or clears them, and the selection is shown as one summary, e.g. "A, B, C +2". It has no effect on a single editor. |
| [CssClassField](LookupEditorBaseAttribute/CssClassField.md) { get; set; } | The field of an item that holds its CSS class, e.g. "text-danger", which the editor adds to the item in its results. |
| [Delimited](LookupEditorBaseAttribute/Delimited.md) { get; set; } | Use comma separated string instead of an array to serialize values. |
| [DialogType](LookupEditorBaseAttribute/DialogType.md) { get; set; } | This property is meaningful when InplaceAdd is true. By default, the dialog type name is determined by LookupKey, e.g. if the lookup key is "Northwind.CustomerCity", a dialog class named "Northwind.CustomerCityDialog" is used. If the dialog type is different than the lookup key, set this to the class name, e.g. "MyModule.MyDialog". |
| [FilterField](LookupEditorBaseAttribute/FilterField.md) { get; set; } | Optional filtering field (items will be filtered on this key, e.g. GroupID). Make sure you have the [LookupInclude] attribute on this field of the lookup row, otherwise you'll have empty results as this field won't be available on the client side. |
| [FilterValue](LookupEditorBaseAttribute/FilterValue.md) { get; set; } | Optional filtering value, e.g. the integer value of GroupID. If null or empty string no filtering occurs. |
| [InplaceAdd](LookupEditorBaseAttribute/InplaceAdd.md) { get; set; } | Enables inplace add / edit functionality. |
| [InplaceAddPermission](LookupEditorBaseAttribute/InplaceAddPermission.md) { get; set; } | Permission required to use inplace add / edit. |
| [KeepUnlistedValues](LookupEditorBaseAttribute/KeepUnlistedValues.md) { get; set; } | Whether a value that is not in the lookup, e.g. of an item that is not active any more, is kept, and shown as it is with an exclamation icon, so that the user sees what is stored, and can clear it or select another. Otherwise the editor clears it when a dialog loads its record, which then saves it as empty. The value is still cleared when the cascade or filter value changes. When it is not set, the editor uses ComboboxEditor.defaults.keepUnlistedValues, which is false unless the application changes it. |
| [LookupKey](LookupEditorBaseAttribute/LookupKey.md) { get; set; } | Lookup key, e.g. Northwind.CustomerCity. |
| [MaxSummaryItems](LookupEditorBaseAttribute/MaxSummaryItems.md) { get; set; } | How many of the selected items the summary of a checklist, see [`CheckList`](./LookupEditorBaseAttribute/CheckList.md), names before it counts the rest, e.g. 3 for "A, B, C +2". [`SummaryCountOnly`](./LookupEditorBaseAttribute/SummaryCountOnly.md) names none of them, and shows how many are selected, e.g. "4 selected", and [`SummaryNamesAll`](./LookupEditorBaseAttribute/SummaryNamesAll.md) names them all, and shows how many are selected at the end, e.g. "A, B, C, D (4)", of which the styles cut what does not fit. When it is not set, the editor uses ComboboxEditor.defaults.maxSummaryItems, which is [`SummaryNamesAll`](./LookupEditorBaseAttribute/SummaryNamesAll.md) unless the application changes it. The other negative values are reserved for summaries to come. |
| [MinimumResultsForSearch](LookupEditorBaseAttribute/MinimumResultsForSearch.md) { get; set; } | The minimum number of results that must be initially (after opening the dropdown for the first time) populated in order to keep the search field. This is useful for cases where local data is used with just a few results, in which case the search box is not very useful and wastes screen space. [`AlwaysShowSearch`](./LookupEditorBaseAttribute/AlwaysShowSearch.md) shows it for any number of results, which is what the editor does when it is not set, unless ComboboxEditor.defaults.minimumResultsForSearch says otherwise, and [`NeverShowSearch`](./LookupEditorBaseAttribute/NeverShowSearch.md), or any other negative value, hides it permanently. |
| [Multiple](LookupEditorBaseAttribute/Multiple.md) { get; set; } | Allow multiple selection. Make sure your field is a List. You may also set CommaSeparated to use a string field. |
| [OpenDialogAsPanel](LookupEditorBaseAttribute/OpenDialogAsPanel.md) { get; set; } | Opens dialogs as a panel (default value is null, which uses the panel attribute on the dialog class). |
| [PlaceholderIcon](LookupEditorBaseAttribute/PlaceholderIcon.md) { get; set; } | The icon of the placeholder, e.g. the icon of the field or of the filter, which the editor shows when nothing is selected. |
| [SelectAll](LookupEditorBaseAttribute/SelectAll.md) { get; set; } | Whether a checklist, see [`CheckList`](./LookupEditorBaseAttribute/CheckList.md), has an item that selects all the results that are shown, or clears them when they are all selected. Default is true. Its text tells which: "Select all", "Select all matching" when something is typed, or "Select shown" when there are more results than the ones loaded, e.g. of an asynchronous lookup, whose results come in pages. |
| [TextKeyField](LookupEditorBaseAttribute/TextKeyField.md) { get; set; } | The field of an item that holds its local text key, which the editor localizes, or "text" when the text of an item is its key. When it is not set, the text of an item is shown as it is, as it is data for a lookup. |
| const [AlwaysShowSearch](LookupEditorBaseAttribute/AlwaysShowSearch.md) | The value of [`MinimumResultsForSearch`](./LookupEditorBaseAttribute/MinimumResultsForSearch.md) that shows the search field for any number of results. |
| const [NeverShowSearch](LookupEditorBaseAttribute/NeverShowSearch.md) | The value of [`MinimumResultsForSearch`](./LookupEditorBaseAttribute/MinimumResultsForSearch.md) that hides the search field permanently, as any negative value does. |
| const [SummaryCountOnly](LookupEditorBaseAttribute/SummaryCountOnly.md) | The value of [`MaxSummaryItems`](./LookupEditorBaseAttribute/MaxSummaryItems.md) that names none of the selected items in the summary of a checklist, and shows only how many are selected, e.g. "4 selected". |
| const [SummaryNamesAll](LookupEditorBaseAttribute/SummaryNamesAll.md) | The value of [`MaxSummaryItems`](./LookupEditorBaseAttribute/MaxSummaryItems.md) that names all the selected items in the summary of a checklist, and shows how many are selected after them, e.g. "A, B, C, D (4)", which is also the default of the client. |

## Protected Members

| name | description |
| --- | --- |
| [LookupEditorBaseAttribute](LookupEditorBaseAttribute/LookupEditorBaseAttribute.md)(…) | Base class for lookup based editor types. |

## Remarks

Initializes a new instance of the [`LookupEditorBaseAttribute`](./LookupEditorBaseAttribute.md) class.

## See Also

* class [CustomEditorAttribute](./CustomEditorAttribute.md)
* **Source:** *[LookupEditorBaseAttribute.cs](https://github.com/serenity-is/Serenity/blob/ac5f71d272fadfb1e7800adb26671b0166a1459f/src/core/ComponentModel/PropertyGrid/EditorTypes/LookupEditorBaseAttribute.cs)*