[@serenity-is/corelib](../README.md) / PropertyItem

# Interface: PropertyItem

Defined in: [src/base/propertyitem.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts)

Describes a single field / column / form property as returned by server-side metadata.
Drives form generation, grid columns, editors, formatters and filtering. Each
property corresponds to a row field or an unbound UI field.

## Properties

### alignment?

> `optional` **alignment**: `string`

Horizontal alignment for the column (`"left" | "center" | "right"` or similar).

***

### allowHide?

> `optional` **allowHide**: `boolean`

Whether the user is allowed to hide the column via the column picker.

***

### category?

> `optional` **category**: `string`

Category group shown as a collapsible section in forms.

***

### clearWhenHidden?

> `optional` **clearWhenHidden**: `boolean`

Whether the value of the field is saved as empty while a condition hides it in forms, instead of being kept.

***

### collapsed?

> `optional` **collapsed**: `boolean`

Whether the category starts collapsed. Only meaningful when [collapsible](#collapsible) is true.

***

### collapsible?

> `optional` **collapsible**: `boolean`

Whether the [category](#category) section can be collapsed.

***

### columnGroups?

> `optional` **columnGroups**: [`ColumnGroupInfo`](ColumnGroupInfo.md)[]

The groups of columns that the column is in, from the outermost one, from the `ColumnGroupAttribute` of the property.

***

### cssClass?

> `optional` **cssClass**: `string`

CSS class applied to the grid cell / column.

***

### defaultValue?

> `optional` **defaultValue**: `any`

Default value applied to new records / empty editors.

***

### displayFormat?

> `optional` **displayFormat**: `string`

Display format string (e.g. date / number format) consumed by the formatter.

***

### editLink?

> `optional` **editLink**: `boolean`

When true the cell value is rendered as a link that opens the record's edit dialog.

***

### editLinkCssClass?

> `optional` **editLinkCssClass**: `string`

Extra CSS class for the edit link anchor.

***

### editLinkIdField?

> `optional` **editLinkIdField**: `string`

Field name that provides the ID for the edit link (defaults to the identity field).

***

### editLinkItemType?

> `optional` **editLinkItemType**: `string`

Row type key used for the edit link dialog (defaults to the current row type).

***

### editLinkQuiet?

> `optional` **editLinkQuiet**: `boolean`

Whether the edit link is a quiet one, which looks like the text of its cell until the row is hovered or
the link has the focus (`true`), a full link (`false`), or as the grid decides (not set), see
`DataGrid.getEditLinks`.

***

### editorAddons?

> `optional` **editorAddons**: `object`[]

Addons rendered alongside the editor (e.g. buttons). Each entry specifies a type key or [EditorAddon](../type-aliases/EditorAddon.md) callback and optional params.

#### Type Declaration

##### params?

`any`

##### type

`string` \| [`EditorAddon`](../type-aliases/EditorAddon.md)

***

### editorCssClass?

> `optional` **editorCssClass**: `string`

Extra CSS class(es) applied to the editor element.

***

### editorParams?

> `optional` **editorParams**: `any`

Options passed to the editor constructor.

***

### editorType?

> `optional` **editorType**: `string` \| \{ new (`props?`): `any`; \} \| `PromiseLike`\<\{ new (`props?`): `any`; \}\>

Editor type key (e.g. `"String"`, `"Date"`) or a constructor / lazy import for a custom editor.

***

### filteringIdField?

> `optional` **filteringIdField**: `string`

Field that provides the ID value for filtering (useful for lookup display fields).

***

### filteringParams?

> `optional` **filteringParams**: `any`

Options passed to the filtering editor.

***

### filteringType?

> `optional` **filteringType**: `string`

Filter editor type key that determines the filtering UI for this field (e.g. `"String"`, `"Date"`).

***

### filterOnly?

> `optional` **filterOnly**: `boolean`

When true the field appears only in filter dialogs / panels and not in the grid itself.

***

### fit?

> `optional` **fit**: `"flexible"` \| `"rigid"` \| `"manual"`

How the column takes part when the columns are fit to the width of the grid, see `Column.fit`. By its data type
when it is empty.

***

### focusable?

> `optional` **focusable**: `boolean`

Whether the column can receive focus / be navigated via keyboard.

***

### formatterParams?

> `optional` **formatterParams**: `any`

Options passed to the formatter.

***

### formatterType?

> `optional` **formatterType**: `string` \| \{ new (`props?`): \{ `format`(`ctx`): `string`; \}; \} \| `PromiseLike`\<\{ new (`props?`): \{ `format`(`ctx`): `string`; \}; \}\>

Formatter type key or constructor / lazy import used to render the cell value.

***

### formCssClass?

> `optional` **formCssClass**: `string`

CSS class applied to the form field container (`<div class="field">`).

***

### groupOrder?

> `optional` **groupOrder**: `number`

Order index for grouping; controls group-by precedence when multiple columns are grouped.

***

### headerCssClass?

> `optional` **headerCssClass**: `string`

CSS class applied to the column header.

***

### hideOnInsert?

> `optional` **hideOnInsert**: `boolean`

Hides the field in insert (create) mode.

***

### hideOnUpdate?

> `optional` **hideOnUpdate**: `boolean`

Hides the field in update (edit) mode.

***

### hint?

> `optional` **hint**: `string`

Tooltip / hint shown on hover or beside the label.

***

### insertable?

> `optional` **insertable**: `boolean`

Whether the field can be set on insert. When false the field is read-only during creation.

***

### insertPermission?

> `optional` **insertPermission**: `string`

Permission key required to set the field on insert.

***

### labelWidth?

> `optional` **labelWidth**: `string`

Width of the form label for this field (e.g. `"150px"`).

***

### localizable?

> `optional` **localizable**: `boolean`

Whether the field supports per-language values (requires Localizations).

***

### maxFitRatio?

> `optional` **maxFitRatio**: `number`

Ratio of its width that the column grows to at most while it is fit, instead of the limit of the grid.

***

### maxLength?

> `optional` **maxLength**: `number`

Maximum string length for validation.

***

### maxWidth?

> `optional` **maxWidth**: `number`

Maximum column width in pixels.

***

### minFitRatio?

> `optional` **minFitRatio**: `number`

Ratio of its width that the column shrinks to at most while it is fit, instead of the limit of the grid.

***

### minWidth?

> `optional` **minWidth**: `number`

Minimum column width in pixels.

***

### name

> **name**: `string`

Field / property key (usually the row field name).

***

### notFilterable?

> `optional` **notFilterable**: `boolean`

When true the column cannot be used as a filter criterion.

***

### ~~oneWay?~~

> `optional` **oneWay**: `boolean`

#### Deprecated

use [skipOnSave](#skiponsave) instead — kept for backward compatibility.

***

### pin?

> `optional` **pin**: `"start"` \| `"end"` \| `boolean`

Pin / freeze the column to the start (left) or end (right) of the grid, or `true` for start.

***

### placeholder?

> `optional` **placeholder**: `string`

Placeholder text for the editor input.

***

### quickFilter?

> `optional` **quickFilter**: `boolean`

Whether the field appears in the quick-filter bar above the grid.

***

### quickFilterCssClass?

> `optional` **quickFilterCssClass**: `string`

Extra CSS class for the quick-filter item.

***

### quickFilterParams?

> `optional` **quickFilterParams**: `any`

Options for the quick-filter editor.

***

### quickFilterPinned?

> `optional` **quickFilterPinned**: `boolean`

When true the quick filter stays visible while the bar is collapsed, e.g. on a phone.

***

### quickFilterSeparator?

> `optional` **quickFilterSeparator**: `boolean`

When true a separator is rendered before this quick filter in the bar.

***

### readOnly?

> `optional` **readOnly**: `boolean`

Whether the field is read-only in the UI (still submitted unless [skipOnSave](#skiponsave) is set).

***

### readOnlyWhen?

> `optional` **readOnlyWhen**: [`PropertyCondition`](PropertyCondition.md)[]

Conditions on other fields that make the field read only in forms when they are all met.

***

### readPermission?

> `optional` **readPermission**: `string`

Permission key required to read / view the field. Clients may hide the field when the user lacks it.

***

### recordViews?

> `optional` **recordViews**: [`RecordViewInfo`](RecordViewInfo.md)[]

The record views of the property, client side components that show something about the record of the property,
e.g. a hover card of the customer of an order on its customer name, from the `RecordViewTypeAttribute`s of the
property. The host of the property, e.g. a grid, shows the ones whose placement it supports.

***

### required?

> `optional` **required**: `boolean`

Whether a value is required.

***

### requiredWhen?

> `optional` **requiredWhen**: [`PropertyCondition`](PropertyCondition.md)[]

Conditions on other fields that make the field required in forms when they are all met.

***

### resizable?

> `optional` **resizable**: `boolean`

Whether the column is user-resizable.

***

### showSelection?

> `optional` **showSelection**: `boolean`

Whether to show a selection checkbox column behavior for this column.

***

### skipOnLoad?

> `optional` **skipOnLoad**: `boolean`

When true the field is not populated on load (e.g. sensitive data).

***

### skipOnSave?

> `optional` **skipOnSave**: `boolean`

When true the field value is not sent back on save.

***

### sortable?

> `optional` **sortable**: `boolean`

Whether the column can be sorted.

***

### sortOrder?

> `optional` **sortOrder**: `number`

Default sort order index (lower values are sorted first). Negative or undefined means no default sort.

***

### summaryType?

> `optional` **summaryType**: [`SummaryType`](../enumerations/SummaryType.md)

Aggregation used for group / footer summaries. See [SummaryType](../enumerations/SummaryType.md).

***

### tab?

> `optional` **tab**: `string`

Tab name the field belongs to when the form uses tabs.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Whether the column participates in tab-stop navigation.

***

### title?

> `optional` **title**: `string`

Display title / column header / form label. Falls back to `name` when omitted.

***

### unbound?

> `optional` **unbound**: `boolean`

True for unbound fields that do not map to a row column (e.g. calculated UI-only fields).

***

### updatable?

> `optional` **updatable**: `boolean`

Whether the field can be updated after creation.

***

### updatePermission?

> `optional` **updatePermission**: `string`

Permission key required to update the field.

***

### validationRules?

> `optional` **validationRules**: [`ClientValidationRule`](ClientValidationRule.md)[]

Validation rules the forms check for the field, from its validation attributes on the server, e.g. a range.

***

### visible?

> `optional` **visible**: `boolean`

Whether the column / field is visible by default. Hidden columns can still be shown via column picker.

***

### visibleWhen?

> `optional` **visibleWhen**: [`PropertyCondition`](PropertyCondition.md)[]

Conditions on other fields that must all be met for the field to be visible in forms. They only hide, never show a field hidden otherwise.

***

### width?

> `optional` **width**: `number`

Preferred column width in pixels.

***

### widthSet?

> `optional` **widthSet**: `boolean`

True when [width](#width) was explicitly set (vs. auto-calculated).
