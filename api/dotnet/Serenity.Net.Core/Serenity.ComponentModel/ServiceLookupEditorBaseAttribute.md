# ServiceLookupEditorBaseAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Base class for service lookup based editor types.

```csharp
[AttributeUsage(AttributeTargets.All)]
public abstract class ServiceLookupEditorBaseAttribute : CustomEditorAttribute
```

| parameter | description |
| --- | --- |
| editorType | Type of the editor. |

## Public Members

| name | description |
| --- | --- |
| [ActionName](ServiceLookupEditorBaseAttribute/ActionName.md) { get; set; } | Gets / sets the action name, e.g. List / ListLookup etc. to use. If this is null, the service will be determined from the endpoint's ListLookup or List actions, or defaults to "List" method if no endpoint is available. |
| [AllowClear](ServiceLookupEditorBaseAttribute/AllowClear.md) { get; set; } | Whether the selection can be cleared. When it is not set, the editor allows it when it has a placeholder, e.g. an empty item text, and not otherwise. It is a plain boolean, as a nullable one is not a valid argument of an attribute, and an option that is not set is told apart by not being in the options. |
| [AutoComplete](ServiceLookupEditorBaseAttribute/AutoComplete.md) { get; set; } | Allows dynamically creating new options from text input by the user in the search box. This option should only be used for free text inputs, not ID / Text pairs. When this option is enabled, InplaceAdd cannot be used. A newly created option will have the same ID / Text as the user-entered text. |
| [Capabilities](ServiceLookupEditorBaseAttribute/Capabilities.md) { get; set; } | Gets or sets the supported ListRequest capabilities. When not explicitly set, capabilities are inferred from the endpoint when possible. |
| [CascadeField](ServiceLookupEditorBaseAttribute/CascadeField.md) { get; set; } | Cascade filtering field (items will be filtered on this key, e.g. CountryID) |
| [CascadeFrom](ServiceLookupEditorBaseAttribute/CascadeFrom.md) { get; set; } | ID (can be relative) of the editor that this editor will cascade from, e.g. Country. |
| [CascadeValue](ServiceLookupEditorBaseAttribute/CascadeValue.md) { get; set; } | Cascade filtering value, usually set by the CascadeFrom editor, e.g. the integer value of CountryID. If null or empty, and CascadeField is set, all items are filtered. |
| [CheckList](ServiceLookupEditorBaseAttribute/CheckList.md) { get; set; } | Shows a multiple editor as a checklist, instead of a combobox with a choice for each selected item: the results have check boxes, of which the ones that are selected stay in the list, the first item selects all the results that are shown, or clears them, and the selection is shown as one summary, e.g. "A, B, C +2". It has no effect on a single editor. |
| [ColumnSelection](ServiceLookupEditorBaseAttribute/ColumnSelection.md) { get; set; } | Column selection, defaults to KeyOnly. |
| [ContainsField](ServiceLookupEditorBaseAttribute/ContainsField.md) { get; set; } | Gets or sets the `containsField` option. |
| [CssClassField](ServiceLookupEditorBaseAttribute/CssClassField.md) { get; set; } | The field of an item that holds its CSS class, e.g. "text-danger", which the editor adds to the item in its results. |
| [Delimited](ServiceLookupEditorBaseAttribute/Delimited.md) { get; set; } | Use comma separated string instead of an array to serialize values. |
| [DialogType](ServiceLookupEditorBaseAttribute/DialogType.md) { get; set; } | This property is meaningful when InplaceAdd is true. By default, the dialog type name is determined by the service, e.g. if the service is "Northwind/CustomerCity/List", a dialog class named "Northwind.CustomerCityDialog" is used. If the dialog type is different than the service, set this to the class name, e.g. "MyModule.MyDialog". |
| [EndpointType](ServiceLookupEditorBaseAttribute/EndpointType.md) { get; set; } | Gets or sets the endpoint type. If this is set, the service URL will be determined from the endpoint's route using [`ActionName`](./ServiceLookupEditorBaseAttribute/ActionName.md) method, or List or ListLookup actions if ActionName is not set. |
| [ExcludeColumns](ServiceLookupEditorBaseAttribute/ExcludeColumns.md) { get; set; } | Exclude columns list. |
| [FilterField](ServiceLookupEditorBaseAttribute/FilterField.md) { get; set; } | Optional filtering field (items will be filtered on this key, e.g. GroupID) |
| [FilterValue](ServiceLookupEditorBaseAttribute/FilterValue.md) { get; set; } | Optional filtering value, e.g. the integer value of GroupID. If null or empty string no filtering occurs. |
| [IconField](ServiceLookupEditorBaseAttribute/IconField.md) { get; set; } | Name of the icon field. |
| [IdField](ServiceLookupEditorBaseAttribute/IdField.md) { get; set; } | Name of the ID field. |
| [IncludeColumns](ServiceLookupEditorBaseAttribute/IncludeColumns.md) { get; set; } | Include columns list, defaults to ID, text, and [LookupInclude] columns. |
| [IncludeDeleted](ServiceLookupEditorBaseAttribute/IncludeDeleted.md) { get; set; } | Include deleted, defaults to false. Only effective when the current user has the undelete permission for the target entity. |
| [InplaceAdd](ServiceLookupEditorBaseAttribute/InplaceAdd.md) { get; set; } | Enables inplace add / edit functionality. |
| [InplaceAddPermission](ServiceLookupEditorBaseAttribute/InplaceAddPermission.md) { get; set; } | Permission required to use inplace add / edit. |
| [ItemType](ServiceLookupEditorBaseAttribute/ItemType.md) { get; set; } | Gets or sets the item/row type passed to the constructor. |
| [KeepUnlistedValues](ServiceLookupEditorBaseAttribute/KeepUnlistedValues.md) { get; set; } | Whether a value that is not in what the service returns, e.g. of an item that is not active any more, is kept, and shown as it is with an exclamation icon, so that the user sees what is stored, and can clear it or select another. Otherwise the editor clears it when a dialog loads its record, which then saves it as empty. The value is still cleared when the cascade or filter value changes. When it is not set, the editor uses ComboboxEditor.defaults.keepUnlistedValues, which is false unless the application changes it. |
| [MaxSummaryItems](ServiceLookupEditorBaseAttribute/MaxSummaryItems.md) { get; set; } | How many of the selected items the summary of a checklist, see [`CheckList`](./ServiceLookupEditorBaseAttribute/CheckList.md), names before it counts the rest, e.g. 3 for "A, B, C +2". [`SummaryCountOnly`](./ServiceLookupEditorBaseAttribute/SummaryCountOnly.md) names none of them, and shows how many are selected, e.g. "4 selected", and [`SummaryNamesAll`](./ServiceLookupEditorBaseAttribute/SummaryNamesAll.md) names them all, and shows how many are selected at the end, e.g. "A, B, C, D (4)", of which the styles cut what does not fit. When it is not set, the editor uses ComboboxEditor.defaults.maxSummaryItems, which is [`SummaryNamesAll`](./ServiceLookupEditorBaseAttribute/SummaryNamesAll.md) unless the application changes it. The other negative values are reserved for summaries to come. |
| [MinimumResultsForSearch](ServiceLookupEditorBaseAttribute/MinimumResultsForSearch.md) { get; set; } | The minimum number of results that must be initially (after opening the dropdown for the first time) populated in order to keep the search field. This is useful for cases where local data is used with just a few results, in which case the search box is not very useful and wastes screen space. [`AlwaysShowSearch`](./ServiceLookupEditorBaseAttribute/AlwaysShowSearch.md) shows it for any number of results, which is what the editor does when it is not set, unless ComboboxEditor.defaults.minimumResultsForSearch says otherwise, and [`NeverShowSearch`](./ServiceLookupEditorBaseAttribute/NeverShowSearch.md), or any other negative value, hides it permanently. |
| [Multiple](ServiceLookupEditorBaseAttribute/Multiple.md) { get; set; } | Allow multiple selection. Make sure your field is a List. You may also set CommaSeparated to use a string field. |
| [OpenDialogAsPanel](ServiceLookupEditorBaseAttribute/OpenDialogAsPanel.md) { get; set; } | Opens dialogs as a panel (default value is null, which uses the panel attribute on the dialog class). |
| [PageSize](ServiceLookupEditorBaseAttribute/PageSize.md) { get; set; } | Page size used while loading records, default 100. A value of zero or less leaves the page size to the editor, removing one that was set before, as a nullable property is not a valid argument of an attribute. |
| [PlaceholderIcon](ServiceLookupEditorBaseAttribute/PlaceholderIcon.md) { get; set; } | The icon of the placeholder, e.g. the icon of the field or of the filter, which the editor shows when nothing is selected. |
| [QuickSearchFields](ServiceLookupEditorBaseAttribute/QuickSearchFields.md) { get; set; } | Quick search fields list. |
| [SelectAll](ServiceLookupEditorBaseAttribute/SelectAll.md) { get; set; } | Whether a checklist, see [`CheckList`](./ServiceLookupEditorBaseAttribute/CheckList.md), has an item that selects all the results that are shown, or clears them when they are all selected. Default is true. Its text tells which: "Select all", "Select all matching" when something is typed, or "Select shown" when there are more results than the ones loaded, e.g. of an asynchronous lookup, whose results come in pages. |
| [Service](ServiceLookupEditorBaseAttribute/Service.md) { get; set; } | List service URL, e.g. Northwind/Customer/List. It can be an absolute or relative URL to ~/Services. |
| [Sort](ServiceLookupEditorBaseAttribute/Sort.md) { get; set; } | Sort order for records, defaults to the text field. |
| [TextField](ServiceLookupEditorBaseAttribute/TextField.md) { get; set; } | Name of the text field. |
| [TextKeyField](ServiceLookupEditorBaseAttribute/TextKeyField.md) { get; set; } | The field of an item that holds its local text key, which the editor localizes, or "text" when the text of an item is its key. When it is not set, the text of an item is shown as it is, as it is data for a lookup. |
| const [AlwaysShowSearch](ServiceLookupEditorBaseAttribute/AlwaysShowSearch.md) | The value of [`MinimumResultsForSearch`](./ServiceLookupEditorBaseAttribute/MinimumResultsForSearch.md) that shows the search field for any number of results, see [`AlwaysShowSearch`](./LookupEditorBaseAttribute/AlwaysShowSearch.md). |
| const [NeverShowSearch](ServiceLookupEditorBaseAttribute/NeverShowSearch.md) | The value of [`MinimumResultsForSearch`](./ServiceLookupEditorBaseAttribute/MinimumResultsForSearch.md) that hides the search field permanently, see [`NeverShowSearch`](./LookupEditorBaseAttribute/NeverShowSearch.md). |
| const [SummaryCountOnly](ServiceLookupEditorBaseAttribute/SummaryCountOnly.md) | The value of [`MaxSummaryItems`](./ServiceLookupEditorBaseAttribute/MaxSummaryItems.md) that names none of the selected items, and shows only how many are selected, see [`SummaryCountOnly`](./LookupEditorBaseAttribute/SummaryCountOnly.md). |
| const [SummaryNamesAll](ServiceLookupEditorBaseAttribute/SummaryNamesAll.md) | The value of [`MaxSummaryItems`](./ServiceLookupEditorBaseAttribute/MaxSummaryItems.md) that names all the selected items, see [`SummaryNamesAll`](./LookupEditorBaseAttribute/SummaryNamesAll.md). |

## Protected Members

| name | description |
| --- | --- |
| [ServiceLookupEditorBaseAttribute](ServiceLookupEditorBaseAttribute/ServiceLookupEditorBaseAttribute.md)(…) | Base class for service lookup based editor types. |

## Remarks

Initializes a new instance of the [`ServiceLookupEditorBaseAttribute`](./ServiceLookupEditorBaseAttribute.md) class.

## See Also

* class [CustomEditorAttribute](./CustomEditorAttribute.md)
* **Source:** *[ServiceLookupEditorBaseAttribute.cs](https://github.com/serenity-is/Serenity/blob/ac5f71d272fadfb1e7800adb26671b0166a1459f/src/core/ComponentModel/PropertyGrid/EditorTypes/ServiceLookupEditorBaseAttribute.cs)*