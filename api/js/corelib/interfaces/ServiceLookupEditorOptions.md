[@serenity-is/corelib](../README.md) / ServiceLookupEditorOptions

# Interface: ServiceLookupEditorOptions

Defined in: [src/ui/editors/servicelookupeditor.ts:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L10)

Options for the [ServiceLookupEditor](../classes/ServiceLookupEditor.md).

## Extends

- [`ComboboxEditorOptions`](ComboboxEditorOptions.md)

## Properties

### allowClear?

> `optional` **allowClear**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:21](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L21)

Whether the selection can be cleared.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`allowClear`](ComboboxEditorOptions.md#allowclear)

***

### autoComplete?

> `optional` **autoComplete**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L23)

Whether arbitrary values are allowed, besides the items.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`autoComplete`](ComboboxEditorOptions.md#autocomplete)

***

### capabilities?

> `optional` **capabilities**: [`ListRequestCapabilities`](../enumerations/ListRequestCapabilities.md)

Defined in: [src/ui/editors/servicelookupeditor.ts:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L32)

Supported ListRequest capabilities. When omitted, all standard properties are sent.

***

### cascadeField?

> `optional` **cascadeField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:99](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L99)

Field used for cascading.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cascadeField`](ComboboxEditorOptions.md#cascadefield)

***

### cascadeFrom?

> `optional` **cascadeFrom**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:97](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L97)

Id of the parent editor to cascade from.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cascadeFrom`](ComboboxEditorOptions.md#cascadefrom)

***

### cascadeValue?

> `optional` **cascadeValue**: `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:101](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L101)

Value used for cascading.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cascadeValue`](ComboboxEditorOptions.md#cascadevalue)

***

### checkList?

> `optional` **checkList**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L51)

Shows a multiple editor as a checklist, instead of a combobox with a choice for each selected item: the results
have check boxes, of which the ones that are selected stay in the list, the first item selects all the results
that are shown, or clears them, and the selection is shown as one summary, e.g. "A, B, C +2". It has no effect on a
single editor.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`checkList`](ComboboxEditorOptions.md#checklist)

***

### columnSelection?

> `optional` **columnSelection**: [`ColumnSelection`](../enumerations/ColumnSelection.md)

Defined in: [src/ui/editors/servicelookupeditor.ts:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L24)

Column selection mode.

***

### containsField?

> `optional` **containsField**: `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:40](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L40)

Field used for contains-text search.

***

### criteria?

> `optional` **criteria**: `any`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:44](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L44)

Criteria applied to the request.

***

### cssClassField?

> `optional` **cssClassField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:67](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L67)

The field of an item, e.g. the column of a lookup, that holds its CSS class, e.g. "text-danger", which the editor
adds to the item in its results, as a class of the item itself does.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cssClassField`](ComboboxEditorOptions.md#cssclassfield)

***

### delimited?

> `optional` **delimited**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L25)

Whether multiple items can be selected.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`delimited`](ComboboxEditorOptions.md#delimited)

***

### dialogType?

> `optional` **dialogType**: `string` \| [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Defined in: [src/ui/editors/comboboxeditor.tsx:117](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L117)

Dialog type used for in-place add.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`dialogType`](ComboboxEditorOptions.md#dialogtype)

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L80)

Whether the dropdown is as wide as its widest item, up to a limit that the styles give it, instead of as wide as
the control, which a narrow control, e.g. a quick filter, needs for the names of its items to fit. Default is
true for a checklist, see [checkList](ComboboxCommonOptions.md#checklist), and false otherwise.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`dropdownAutoWidth`](ComboboxEditorOptions.md#dropdownautowidth)

***

### equalityFilter?

> `optional` **equalityFilter**: `any`

Defined in: [src/ui/editors/servicelookupeditor.ts:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L42)

Equality filter applied to the request.

***

### excludeColumns?

> `optional` **excludeColumns**: `string`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:28](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L28)

Columns to exclude.

***

### filterField?

> `optional` **filterField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L103)

Field used for filtering.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`filterField`](ComboboxEditorOptions.md#filterfield)

***

### filterValue?

> `optional` **filterValue**: `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L105)

Value used for filtering.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`filterValue`](ComboboxEditorOptions.md#filtervalue)

***

### iconField?

> `optional` **iconField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:44](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L44)

Name of the item field containing the icon class.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`iconField`](ComboboxEditorOptions.md#iconfield)

***

### idField?

> `optional` **idField**: `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L14)

Id field name.

***

### includeColumns?

> `optional` **includeColumns**: `string`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L26)

Columns to include.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Defined in: [src/ui/editors/servicelookupeditor.ts:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L30)

Whether to include deleted rows.

***

### inplaceAdd?

> `optional` **inplaceAdd**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L113)

Whether in-place add is enabled.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`inplaceAdd`](ComboboxEditorOptions.md#inplaceadd)

***

### inplaceAddPermission?

> `optional` **inplaceAddPermission**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L115)

Permission required for in-place add.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`inplaceAddPermission`](ComboboxEditorOptions.md#inplaceaddpermission)

***

### keepUnlistedValues?

> `optional` **keepUnlistedValues**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L42)

Whether a value that is not in the list of the editor, e.g. of an item that is not active any more, is kept, and
shown as it is with an exclamation icon, so that the user sees what is stored, and can clear it or select another.
Otherwise the editor clears it when it is set, e.g. while a dialog loads its record, which then saves it as empty.
There is no `selectedItem` for such a value. It is still cleared when the cascade or filter value changes. It has no
effect on an autocomplete editor, which accepts any value. When it is not set, it is
[ComboboxEditorDefaults.keepUnlistedValues](ComboboxEditorDefaults.md#keepunlistedvalues).

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`keepUnlistedValues`](ComboboxEditorOptions.md#keepunlistedvalues)

***

### maxSummaryItems?

> `optional` **maxSummaryItems**: `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:89](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L89)

How many of the selected items the summary of a checklist, see [checkList](ComboboxCommonOptions.md#checklist), names before it counts the
rest, e.g. 3 for "A, B, C +2". Zero names none of them, and shows how many are selected, e.g. "4 selected", and
-1 names them all, and shows how many are selected at the end, e.g. "A, B, C, D (4)", of which the styles cut what
does not fit, see `SummaryCountOnly` and `SummaryNamesAll` of the attributes. The other negative values are
reserved for summaries to come, which name them all until then. When it is not set, or null, it is
[ComboboxEditorDefaults.maxSummaryItems](ComboboxEditorDefaults.md#maxsummaryitems), which is -1.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`maxSummaryItems`](ComboboxEditorOptions.md#maxsummaryitems)

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `any`

Defined in: [src/ui/editors/servicelookupeditor.ts:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L20)

Minimum results required to show the search box.

#### Overrides

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`minimumResultsForSearch`](ComboboxEditorOptions.md#minimumresultsforsearch)

***

### multiple?

> `optional` **multiple**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L33)

Whether multiple items can be selected.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`multiple`](ComboboxEditorOptions.md#multiple)

***

### openDialogAsPanel?

> `optional` **openDialogAsPanel**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:119](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L119)

Whether the in-place add dialog opens as a panel.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`openDialogAsPanel`](ComboboxEditorOptions.md#opendialogaspanel)

***

### pageSize?

> `optional` **pageSize**: `number`

Defined in: [src/ui/editors/servicelookupeditor.ts:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L18)

Page size for paged searches.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L56)

The icon of the placeholder, e.g. the icon of the field or of the filter, which the editor shows when nothing is
selected.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`placeholderIcon`](ComboboxEditorOptions.md#placeholdericon)

***

### quickSearchFields?

> `optional` **quickSearchFields**: `string`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L38)

Additional fields searched by the client-side ContainsText fallback.
The editor's itemText output is always searched unless ContainsField is set.
This fallback cannot reproduce server-side QuickSearch behavior exactly.

***

### selectAll?

> `optional` **selectAll**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L74)

Whether a checklist, see [checkList](ComboboxCommonOptions.md#checklist), has an item that selects all the results that are shown, or clears
them when they are all selected. Its text tells which: "Select all", "Select all matching" when something is
typed, or "Select shown" when there are more results than the ones that are loaded, e.g. of an asynchronous
source, whose results come in pages. Default is true.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`selectAll`](ComboboxEditorOptions.md#selectall)

***

### service?

> `optional` **service**: `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L12)

Service endpoint to load items from.

***

### sort?

> `optional` **sort**: `string`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L22)

Sort order for results.

***

### textField?

> `optional` **textField**: `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L16)

Text field name.

***

### textKeyField?

> `optional` **textKeyField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L62)

The field of an item, e.g. the column of a lookup, that holds its local text key, which the editor localizes, or
"text" when the text of an item is its key. When it is not set, the text of an item is shown as it is, which is
what a lookup or a list service does by default, as their texts are data, and may look like keys.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`textKeyField`](ComboboxEditorOptions.md#textkeyfield)
