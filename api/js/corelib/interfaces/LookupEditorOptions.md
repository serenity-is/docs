[@serenity-is/corelib](../README.md) / LookupEditorOptions

# Interface: LookupEditorOptions

Defined in: [src/ui/editors/lookupeditor.ts:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/lookupeditor.ts#L12)

Options for the [LookupEditor](../classes/LookupEditor.md).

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

### async?

> `optional` **async**: `boolean`

Defined in: [src/ui/editors/lookupeditor.ts:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/lookupeditor.ts#L16)

Whether items are loaded asynchronously.

***

### autoComplete?

> `optional` **autoComplete**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L23)

Whether arbitrary values are allowed, besides the items.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`autoComplete`](ComboboxEditorOptions.md#autocomplete)

***

### cascadeField?

> `optional` **cascadeField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L90)

Field used for cascading.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cascadeField`](ComboboxEditorOptions.md#cascadefield)

***

### cascadeFrom?

> `optional` **cascadeFrom**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:88](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L88)

Id of the parent editor to cascade from.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cascadeFrom`](ComboboxEditorOptions.md#cascadefrom)

***

### cascadeValue?

> `optional` **cascadeValue**: `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L92)

Value used for cascading.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`cascadeValue`](ComboboxEditorOptions.md#cascadevalue)

***

### checkList?

> `optional` **checkList**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L42)

Shows a multiple editor as a checklist, instead of a combobox with a choice for each selected item: the results
have check boxes, of which the ones that are selected stay in the list, the first item selects all the results
that are shown, or clears them, and the selection is shown as one summary, e.g. "A, B, C +2". It has no effect on a
single editor.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`checkList`](ComboboxEditorOptions.md#checklist)

***

### cssClassField?

> `optional` **cssClassField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L58)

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

Defined in: [src/ui/editors/comboboxeditor.tsx:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L108)

Dialog type used for in-place add.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`dialogType`](ComboboxEditorOptions.md#dialogtype)

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L71)

Whether the dropdown is as wide as its widest item, up to a limit that the styles give it, instead of as wide as
the control, which a narrow control, e.g. a quick filter, needs for the names of its items to fit. Default is
true for a checklist, see [checkList](ComboboxCommonOptions.md#checklist), and false otherwise.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`dropdownAutoWidth`](ComboboxEditorOptions.md#dropdownautowidth)

***

### filterField?

> `optional` **filterField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L94)

Field used for filtering.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`filterField`](ComboboxEditorOptions.md#filterfield)

***

### filterValue?

> `optional` **filterValue**: `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L96)

Value used for filtering.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`filterValue`](ComboboxEditorOptions.md#filtervalue)

***

### iconField?

> `optional` **iconField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L35)

Name of the item field containing the icon class.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`iconField`](ComboboxEditorOptions.md#iconfield)

***

### inplaceAdd?

> `optional` **inplaceAdd**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L104)

Whether in-place add is enabled.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`inplaceAdd`](ComboboxEditorOptions.md#inplaceadd)

***

### inplaceAddPermission?

> `optional` **inplaceAddPermission**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L106)

Permission required for in-place add.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`inplaceAddPermission`](ComboboxEditorOptions.md#inplaceaddpermission)

***

### lookupKey?

> `optional` **lookupKey**: `string`

Defined in: [src/ui/editors/lookupeditor.ts:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/lookupeditor.ts#L14)

Key of the lookup to load items from.

***

### maxSummaryItems?

> `optional` **maxSummaryItems**: `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L80)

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

> `optional` **minimumResultsForSearch**: `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L31)

Minimum results required to show the search box. 0 shows it for any number of results, and a negative value,
e.g. -1, hides it permanently, see `AlwaysShowSearch` and `NeverShowSearch` of the attributes. When it is not set,
it is [ComboboxEditorDefaults.minimumResultsForSearch](ComboboxEditorDefaults.md#minimumresultsforsearch).

#### Inherited from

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

Defined in: [src/ui/editors/comboboxeditor.tsx:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L110)

Whether the in-place add dialog opens as a panel.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`openDialogAsPanel`](ComboboxEditorOptions.md#opendialogaspanel)

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L47)

The icon of the placeholder, e.g. the icon of the field or of the filter, which the editor shows when nothing is
selected.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`placeholderIcon`](ComboboxEditorOptions.md#placeholdericon)

***

### selectAll?

> `optional` **selectAll**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:65](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L65)

Whether a checklist, see [checkList](ComboboxCommonOptions.md#checklist), has an item that selects all the results that are shown, or clears
them when they are all selected. Its text tells which: "Select all", "Select all matching" when something is
typed, or "Select shown" when there are more results than the ones that are loaded, e.g. of an asynchronous
source, whose results come in pages. Default is true.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`selectAll`](ComboboxEditorOptions.md#selectall)

***

### textKeyField?

> `optional` **textKeyField**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:53](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L53)

The field of an item, e.g. the column of a lookup, that holds its local text key, which the editor localizes, or
"text" when the text of an item is its key. When it is not set, the text of an item is shown as it is, which is
what a lookup or a list service does by default, as their texts are data, and may look like keys.

#### Inherited from

[`ComboboxEditorOptions`](ComboboxEditorOptions.md).[`textKeyField`](ComboboxEditorOptions.md#textkeyfield)
