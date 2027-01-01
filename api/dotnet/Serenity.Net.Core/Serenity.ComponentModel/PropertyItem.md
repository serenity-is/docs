# PropertyItem class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Corresponds to a property item (e.g. a field in a property grid with a label and editor, or a column specification in a grid).

```csharp
public class PropertyItem
```

## Public Members

| name | description |
| --- | --- |
| [PropertyItem](PropertyItem/PropertyItem.md)() | The default constructor. |
| [Alignment](PropertyItem/Alignment.md) { get; set; } | Gets or sets the alignment of the column. Only applies to column, not editors. |
| [AllowHide](PropertyItem/AllowHide.md) { get; set; } | Gets or sets the allow hide flag for columns. |
| [Category](PropertyItem/Category.md) { get; set; } | Gets or sets the category of the property in form. Only meaningful for forms. |
| [ClearWhenHidden](PropertyItem/ClearWhenHidden.md) { get; set; } | Gets or sets whether the value of the property is saved as empty while a condition hides it in forms, instead of being kept, see [`ClearWhenHidden`](./VisibleWhenAttribute/ClearWhenHidden.md). |
| [Collapsed](PropertyItem/Collapsed.md) { get; set; } | Gets or sets the initial collapsed status of the category this property is in. |
| [Collapsible](PropertyItem/Collapsible.md) { get; set; } | Gets or sets the collapsible flag for the category this property is in. Should only be set for the first field in the category. |
| [ColumnGroups](PropertyItem/ColumnGroups.md) { get; set; } | Gets or sets the groups of columns that the column is in, from the outermost one, see [`ColumnGroupAttribute`](./ColumnGroupAttribute.md). Only used for columns. |
| [CssClass](PropertyItem/CssClass.md) { get; set; } | Gets or sets the CSS class that should be applied to the grid column, e.g. data cells for this property. Only used in grids. |
| [DefaultValue](PropertyItem/DefaultValue.md) { get; set; } | Gets or sets the default value of the property in new record forms. |
| [DisplayFormat](PropertyItem/DisplayFormat.md) { get; set; } | Gets or sets the display format to be passed to the formatter of a column. Note that display format has no effect on editors. |
| [EditLink](PropertyItem/EditLink.md) { get; set; } | Gets or sets the edit link flag. Determines if the column should have an edit link to open the related dialog. |
| [EditLinkCssClass](PropertyItem/EditLinkCssClass.md) { get; set; } | Gets or sets the edit link CSS class. |
| [EditLinkIdField](PropertyItem/EditLinkIdField.md) { get; set; } | Gets or sets the edit link identifier (e.g. ID) field. If edit link is in CompanyName field, EditLinkId field might be CompanyId. |
| [EditLinkItemType](PropertyItem/EditLinkItemType.md) { get; set; } | Gets or sets the type of the edit link item type if it is different than the item type of the grid. |
| [EditLinkQuiet](PropertyItem/EditLinkQuiet.md) { get; set; } | Gets or sets whether the edit link is a quiet one (true), a full link (false), or as the grid decides (null). See [`Quiet`](./EditLinkAttribute/Quiet.md). |
| [EditorAddons](PropertyItem/EditorAddons.md) { get; set; } | Gets or sets the editor addons that should be attached to the editor while it is being created. |
| [EditorCssClass](PropertyItem/EditorCssClass.md) { get; set; } | Gets or sets the CSS class to apply to the editor element. |
| [EditorParams](PropertyItem/EditorParams.md) { get; set; } | Gets or sets the editor parameters that should be passed to the editor while it is being created. |
| [EditorType](PropertyItem/EditorType.md) { get; set; } | Gets or sets the type of the editor used in form. |
| [ExtensionData](PropertyItem/ExtensionData.md) { get; set; } | Gets or sets the extension data, used for JSON.NET serialization / deserialization of dynamic properties. |
| [FilteringIdField](PropertyItem/FilteringIdField.md) { get; set; } | Gets or sets the filtering identifier field. If the column is CompanyName, its FilteringIdField might be CompanyId. |
| [FilteringParams](PropertyItem/FilteringParams.md) { get; set; } | Gets or sets the filtering parameters. |
| [FilteringType](PropertyItem/FilteringType.md) { get; set; } | Gets or sets the type of the filtering for the column. |
| [FilterOnly](PropertyItem/FilterOnly.md) { get; set; } | Gets or sets the filter only flag, e.g. this property should not be used for forms/grids, it is here only to set filtering options. |
| [Fit](PropertyItem/Fit.md) { get; set; } | Gets or sets how the column takes part when the columns are fit to the width of the grid, "flexible", "rigid" or "manual", or null to decide by its data type. See [`ColumnFit`](./ColumnFit.md). |
| [Focusable](PropertyItem/Focusable.md) { get; set; } | Gets or sets the focusable flag of a column. |
| [FormatterParams](PropertyItem/FormatterParams.md) { get; set; } | Gets or sets the formatter parameters for columns. |
| [FormatterType](PropertyItem/FormatterType.md) { get; set; } | Gets or sets the type of the formatter for columns. |
| [FormCssClass](PropertyItem/FormCssClass.md) { get; set; } | Gets or sets the form CSS class for the property. This class is applied to containing "div.field" not the editor. Only used in forms. |
| [GroupOrder](PropertyItem/GroupOrder.md) { get; set; } | Gets or sets the grouping order of a column, e.g. in which position this column is grouped by default in the grid. Only applies to grids, not forms. |
| [HeaderCssClass](PropertyItem/HeaderCssClass.md) { get; set; } | Gets or sets the header CSS class for the grid column. Only used in grids. |
| [HideOnInsert](PropertyItem/HideOnInsert.md) { get; set; } | Gets or sets the hide on insert flag which controls visibility of the property in new record forms. |
| [HideOnUpdate](PropertyItem/HideOnUpdate.md) { get; set; } | Gets or sets the hide on update flag which controls visibility of the property in edit record forms. |
| [Hint](PropertyItem/Hint.md) { get; set; } | Gets or sets the hint. This is only used for forms and it is shown when the label is hovered. |
| [Insertable](PropertyItem/Insertable.md) { get; set; } | Gets or sets the insertable flag of the property. If this is false, the property won't be serialized back in new record forms. Does not apply to grids. |
| [InsertPermission](PropertyItem/InsertPermission.md) { get; set; } | Gets or sets the insert permission. If user doesn't have this permission, field won't be serialized back in new record forms and it will be readonly. |
| [LabelWidth](PropertyItem/LabelWidth.md) { get; set; } | Gets or sets the width of the label in forms. |
| [Localizable](PropertyItem/Localizable.md) { get; set; } | Gets or sets the localizable flag of the property. Only fields with this flag are shown in localization tab of entity dialog. |
| [MaxFitRatio](PropertyItem/MaxFitRatio.md) { get; set; } | Gets or sets the ratio of its width that the column grows to at most while it is fit. |
| [MaxLength](PropertyItem/MaxLength.md) { get; set; } | Gets or sets the maximum length of the editor in a form. |
| [MaxWidth](PropertyItem/MaxWidth.md) { get; set; } | Gets or sets the maximum width of a column. |
| [MinFitRatio](PropertyItem/MinFitRatio.md) { get; set; } | Gets or sets the ratio of its width that the column shrinks to at most while it is fit. |
| [MinWidth](PropertyItem/MinWidth.md) { get; set; } | Gets or sets the minimum width of a column. |
| [Name](PropertyItem/Name.md) { get; set; } | Gets or sets the property name. |
| [NotFilterable](PropertyItem/NotFilterable.md) { get; set; } | Gets or sets the not filterable that disables filtering by the property in advanced filter dialog. |
| [Pin](PropertyItem/Pin.md) { get; set; } | Gets or sets the pinning side (start/end) of the column. |
| [Placeholder](PropertyItem/Placeholder.md) { get; set; } | Gets or sets the placeholder for the editor when it has an empty value. Only useful for forms. |
| [QuickFilter](PropertyItem/QuickFilter.md) { get; set; } | Gets or sets the quick filter flag. Only used for columns. |
| [QuickFilterCssClass](PropertyItem/QuickFilterCssClass.md) { get; set; } | Gets or sets the quick filter CSS class. |
| [QuickFilterParams](PropertyItem/QuickFilterParams.md) { get; set; } | Gets or sets the quick filter parameters. |
| [QuickFilterPinned](PropertyItem/QuickFilterPinned.md) { get; set; } | Gets or sets a value indicating whether the quick filter stays visible while the quick filter bar is collapsed, e.g. on a phone. |
| [QuickFilterSeparator](PropertyItem/QuickFilterSeparator.md) { get; set; } | Gets or sets the quick filter separator flag. |
| [ReadOnly](PropertyItem/ReadOnly.md) { get; set; } | Gets or sets the read only flag of the property in forms. |
| [ReadOnlyWhen](PropertyItem/ReadOnlyWhen.md) { get; set; } | Gets or sets the conditions on other fields that make the property read only in forms when they are all met, see [`ReadOnlyWhenAttribute`](./ReadOnlyWhenAttribute.md). |
| [ReadPermission](PropertyItem/ReadPermission.md) { get; set; } | Gets or sets the read permission. If user doesn't have this permission, they won't see it in grid / form. |
| [RecordViews](PropertyItem/RecordViews.md) { get; set; } | Gets or sets the record views of the property, e.g. a hover card, see [`RecordViewTypeAttribute`](./RecordViewTypeAttribute.md). |
| [Required](PropertyItem/Required.md) { get; set; } | Gets or sets the required flag of the property in forms. |
| [RequiredWhen](PropertyItem/RequiredWhen.md) { get; set; } | Gets or sets the conditions on other fields that make the property required in forms when they are all met, see [`RequiredWhenAttribute`](./RequiredWhenAttribute.md). |
| [Resizable](PropertyItem/Resizable.md) { get; set; } | Gets or sets the resizable flag of a column. |
| [ShowSelection](PropertyItem/ShowSelection.md) { get; set; } | Gets or sets the apply selected CSS flag of a column. |
| [SkipOnLoad](PropertyItem/SkipOnLoad.md) { get; set; } | Gets or sets the ignore on load flag, which, when true, the field won't be read from the entity on load. |
| [SkipOnSave](PropertyItem/SkipOnSave.md) { get; set; } | Gets or sets the ignore on save flag, which, when true, the field won't be serialized back to the entity on save. |
| [Sortable](PropertyItem/Sortable.md) { get; set; } | Gets or sets the sortable flag of a column. |
| [SortOrder](PropertyItem/SortOrder.md) { get; set; } | Gets or sets the sort order of a column, e.g. in which position this column is sorted by default in the grid. Only applies to grids, not forms. |
| [SummaryType](PropertyItem/SummaryType.md) { get; set; } | Gets or sets the type of the summary. Only applies to grids. |
| [Tab](PropertyItem/Tab.md) { get; set; } | Gets or sets the tab for the property. Used only in forms. |
| [Tabbable](PropertyItem/Tabbable.md) { get; set; } | Gets or sets the tabbable flag of a column. |
| [Title](PropertyItem/Title.md) { get; set; } | Gets or sets the title, e.g. label of a form field, or caption of a grid column. |
| [Unbound](PropertyItem/Unbound.md) { get; set; } | Gets or sets the unbound flag, which when true the generated field won't have a field name and the grid / form won't try to load or save any value for it. |
| [Updatable](PropertyItem/Updatable.md) { get; set; } | Gets or sets the updatable flag of the property. If it is false, property won't be serialized back in edit forms and it will be readonly. |
| [UpdatePermission](PropertyItem/UpdatePermission.md) { get; set; } | Gets or sets the update permission. If user doesn't have this permission, field won't be serialized back in edit record forms and it will be readonly. |
| [ValidationRules](PropertyItem/ValidationRules.md) { get; set; } | Gets or sets the validation rules the forms check for the property, from its validation attributes, see [`GetClientRule`](./ValidationRules/GetClientRule.md), with the implied text keys of their own messages. |
| [Visible](PropertyItem/Visible.md) { get; set; } | Gets or sets the visible flag. Only used for columns. |
| [VisibleWhen](PropertyItem/VisibleWhen.md) { get; set; } | Gets or sets the conditions on other fields that must all be met for the property to be visible in forms, see [`VisibleWhenAttribute`](./VisibleWhenAttribute.md). |
| [Width](PropertyItem/Width.md) { get; set; } | Gets or sets the width of the column. Does not apply to forms. |
| [WidthSet](PropertyItem/WidthSet.md) { get; set; } | Gets or sets the width explicitly set flag. If property has a [Width] attribute this property is true. If property column width is automatically calculated by Serenity based on field metadata, it is false. |
| [ShouldSerializeEditorParams](PropertyItem/ShouldSerializeEditorParams.md)() | Should the EditorParams property be serialized by JSON.NET, used to reduce JSON size. |
| [ShouldSerializeEditorType](PropertyItem/ShouldSerializeEditorType.md)() | Should the EditorType property be serialized by JSON.NET, used to reduce JSON size. |
| [ShouldSerializeFilteringParams](PropertyItem/ShouldSerializeFilteringParams.md)() | Should the FilteringParams property be serialized by JSON.NET, used to reduce JSON size. |
| [ShouldSerializeFilteringType](PropertyItem/ShouldSerializeFilteringType.md)() | Should the FilteringType property be serialized by JSON.NET, used to reduce JSON size. |
| [ShouldSerializeFormatterParams](PropertyItem/ShouldSerializeFormatterParams.md)() | Should the FormatterParams property be serialized by JSON.NET, used to reduce JSON size. |
| [ShouldSerializeQuickFilterParams](PropertyItem/ShouldSerializeQuickFilterParams.md)() | Should the QuickFilterParams property be serialized by JSON.NET, used to reduce JSON size. |

## See Also

* **Source:** *[PropertyItem.cs](https://github.com/serenity-is/Serenity/blob/92b6218abb4bb74b967a112ecbe55392302f30c6/src/core/ComponentModel/PropertyGrid/PropertyItem.cs)*