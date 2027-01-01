[@serenity-is/corelib](../README.md) / ComboboxEditorOptions

# Interface: ComboboxEditorOptions

Defined in: [src/ui/editors/comboboxeditor.tsx:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L125)

Options for the [ComboboxEditor](../classes/ComboboxEditor.md).

## Extends

- [`ComboboxFilterOptions`](ComboboxFilterOptions.md).[`ComboboxInplaceAddOptions`](ComboboxInplaceAddOptions.md).[`ComboboxCommonOptions`](ComboboxCommonOptions.md)

## Extended by

- [`LookupEditorOptions`](LookupEditorOptions.md)
- [`ServiceLookupEditorOptions`](ServiceLookupEditorOptions.md)

## Properties

### allowClear?

> `optional` **allowClear**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:21](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L21)

Whether the selection can be cleared.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`allowClear`](ComboboxCommonOptions.md#allowclear)

***

### autoComplete?

> `optional` **autoComplete**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L23)

Whether arbitrary values are allowed, besides the items.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`autoComplete`](ComboboxCommonOptions.md#autocomplete)

***

### cascadeField?

> `optional` **cascadeField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:99](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L99)

Field used for cascading.

#### Inherited from

[`ComboboxFilterOptions`](ComboboxFilterOptions.md).[`cascadeField`](ComboboxFilterOptions.md#cascadefield)

***

### cascadeFrom?

> `optional` **cascadeFrom**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:97](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L97)

Id of the parent editor to cascade from.

#### Inherited from

[`ComboboxFilterOptions`](ComboboxFilterOptions.md).[`cascadeFrom`](ComboboxFilterOptions.md#cascadefrom)

***

### cascadeValue?

> `optional` **cascadeValue**: `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:101](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L101)

Value used for cascading.

#### Inherited from

[`ComboboxFilterOptions`](ComboboxFilterOptions.md).[`cascadeValue`](ComboboxFilterOptions.md#cascadevalue)

***

### checkList?

> `optional` **checkList**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L51)

Shows a multiple editor as a checklist, instead of a combobox with a choice for each selected item: the results
have check boxes, of which the ones that are selected stay in the list, the first item selects all the results
that are shown, or clears them, and the selection is shown as one summary, e.g. "A, B, C +2". It has no effect on a
single editor.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`checkList`](ComboboxCommonOptions.md#checklist)

***

### cssClassField?

> `optional` **cssClassField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:67](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L67)

The field of an item, e.g. the column of a lookup, that holds its CSS class, e.g. "text-danger", which the editor
adds to the item in its results, as a class of the item itself does.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`cssClassField`](ComboboxCommonOptions.md#cssclassfield)

***

### delimited?

> `optional` **delimited**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L25)

Whether multiple items can be selected.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`delimited`](ComboboxCommonOptions.md#delimited)

***

### dialogType?

> `optional` **dialogType**: `string` \| [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Defined in: [src/ui/editors/comboboxeditor.tsx:117](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L117)

Dialog type used for in-place add.

#### Inherited from

[`ComboboxInplaceAddOptions`](ComboboxInplaceAddOptions.md).[`dialogType`](ComboboxInplaceAddOptions.md#dialogtype)

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L80)

Whether the dropdown is as wide as its widest item, up to a limit that the styles give it, instead of as wide as
the control, which a narrow control, e.g. a quick filter, needs for the names of its items to fit. Default is
true for a checklist, see [checkList](ComboboxCommonOptions.md#checklist), and false otherwise.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`dropdownAutoWidth`](ComboboxCommonOptions.md#dropdownautowidth)

***

### filterField?

> `optional` **filterField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L103)

Field used for filtering.

#### Inherited from

[`ComboboxFilterOptions`](ComboboxFilterOptions.md).[`filterField`](ComboboxFilterOptions.md#filterfield)

***

### filterValue?

> `optional` **filterValue**: `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L105)

Value used for filtering.

#### Inherited from

[`ComboboxFilterOptions`](ComboboxFilterOptions.md).[`filterValue`](ComboboxFilterOptions.md#filtervalue)

***

### iconField?

> `optional` **iconField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:44](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L44)

Name of the item field containing the icon class.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`iconField`](ComboboxCommonOptions.md#iconfield)

***

### inplaceAdd?

> `optional` **inplaceAdd**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L113)

Whether in-place add is enabled.

#### Inherited from

[`ComboboxInplaceAddOptions`](ComboboxInplaceAddOptions.md).[`inplaceAdd`](ComboboxInplaceAddOptions.md#inplaceadd)

***

### inplaceAddPermission?

> `optional` **inplaceAddPermission**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L115)

Permission required for in-place add.

#### Inherited from

[`ComboboxInplaceAddOptions`](ComboboxInplaceAddOptions.md).[`inplaceAddPermission`](ComboboxInplaceAddOptions.md#inplaceaddpermission)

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

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`keepUnlistedValues`](ComboboxCommonOptions.md#keepunlistedvalues)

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

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`maxSummaryItems`](ComboboxCommonOptions.md#maxsummaryitems)

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L31)

Minimum results required to show the search box. 0 shows it for any number of results, and a negative value,
e.g. -1, hides it permanently, see `AlwaysShowSearch` and `NeverShowSearch` of the attributes. When it is not set,
it is [ComboboxEditorDefaults.minimumResultsForSearch](ComboboxEditorDefaults.md#minimumresultsforsearch).

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`minimumResultsForSearch`](ComboboxCommonOptions.md#minimumresultsforsearch)

***

### multiple?

> `optional` **multiple**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L33)

Whether multiple items can be selected.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`multiple`](ComboboxCommonOptions.md#multiple)

***

### openDialogAsPanel?

> `optional` **openDialogAsPanel**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:119](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L119)

Whether the in-place add dialog opens as a panel.

#### Inherited from

[`ComboboxInplaceAddOptions`](ComboboxInplaceAddOptions.md).[`openDialogAsPanel`](ComboboxInplaceAddOptions.md#opendialogaspanel)

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L56)

The icon of the placeholder, e.g. the icon of the field or of the filter, which the editor shows when nothing is
selected.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`placeholderIcon`](ComboboxCommonOptions.md#placeholdericon)

***

### selectAll?

> `optional` **selectAll**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L74)

Whether a checklist, see [checkList](ComboboxCommonOptions.md#checklist), has an item that selects all the results that are shown, or clears
them when they are all selected. Its text tells which: "Select all", "Select all matching" when something is
typed, or "Select shown" when there are more results than the ones that are loaded, e.g. of an asynchronous
source, whose results come in pages. Default is true.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`selectAll`](ComboboxCommonOptions.md#selectall)

***

### textKeyField?

> `optional` **textKeyField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L62)

The field of an item, e.g. the column of a lookup, that holds its local text key, which the editor localizes, or
"text" when the text of an item is its key. When it is not set, the text of an item is shown as it is, which is
what a lookup or a list service does by default, as their texts are data, and may look like keys.

#### Inherited from

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`textKeyField`](ComboboxCommonOptions.md#textkeyfield)
