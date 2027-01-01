[@serenity-is/corelib](../README.md) / ComboboxCommonOptions

# Interface: ComboboxCommonOptions

Defined in: [src/ui/editors/comboboxeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx)

Common options shared by combobox-based editors.

## Extended by

- [`ComboboxEditorOptions`](ComboboxEditorOptions.md)
- [`EnumEditorOptions`](EnumEditorOptions.md)
- [`SelectEditorOptions`](SelectEditorOptions.md)

## Properties

### allowClear?

> `optional` **allowClear**: `boolean`

Whether the selection can be cleared.

***

### autoComplete?

> `optional` **autoComplete**: `boolean`

Whether arbitrary values are allowed, besides the items.

***

### checkList?

> `optional` **checkList**: `boolean`

Shows a multiple editor as a checklist, instead of a combobox with a choice for each selected item: the results
have check boxes, of which the ones that are selected stay in the list, the first item selects all the results
that are shown, or clears them, and the selection is shown as one summary, e.g. "A, B, C +2". It has no effect on a
single editor.

***

### cssClassField?

> `optional` **cssClassField**: `string`

The field of an item, e.g. the column of a lookup, that holds its CSS class, e.g. "text-danger", which the editor
adds to the item in its results, as a class of the item itself does.

***

### delimited?

> `optional` **delimited**: `boolean`

Whether multiple items can be selected.

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

Whether the dropdown is as wide as its widest item, up to a limit that the styles give it, instead of as wide as
the control, which a narrow control, e.g. a quick filter, needs for the names of its items to fit. Default is
true for a checklist, see [checkList](#checklist), and false otherwise.

***

### iconField?

> `optional` **iconField**: `string`

Name of the item field containing the icon class.

***

### keepUnlistedValues?

> `optional` **keepUnlistedValues**: `boolean`

Whether a value that is not in the list of the editor, e.g. of an item that is not active any more, is kept, and
shown as it is with an exclamation icon, so that the user sees what is stored, and can clear it or select another.
Otherwise the editor clears it when it is set, e.g. while a dialog loads its record, which then saves it as empty.
There is no `selectedItem` for such a value. It is still cleared when the cascade or filter value changes. It has no
effect on an autocomplete editor, which accepts any value. When it is not set, it is
[ComboboxEditorDefaults.keepUnlistedValues](ComboboxEditorDefaults.md#keepunlistedvalues).

***

### maxSummaryItems?

> `optional` **maxSummaryItems**: `number`

How many of the selected items the summary of a checklist, see [checkList](#checklist), names before it counts the
rest, e.g. 3 for "A, B, C +2". Zero names none of them, and shows how many are selected, e.g. "4 selected", and
-1 names them all, and shows how many are selected at the end, e.g. "A, B, C, D (4)", of which the styles cut what
does not fit, see `SummaryCountOnly` and `SummaryNamesAll` of the attributes. The other negative values are
reserved for summaries to come, which name them all until then. When it is not set, or null, it is
[ComboboxEditorDefaults.maxSummaryItems](ComboboxEditorDefaults.md#maxsummaryitems), which is -1.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Minimum results required to show the search box. 0 shows it for any number of results, and a negative value,
e.g. -1, hides it permanently, see `AlwaysShowSearch` and `NeverShowSearch` of the attributes. When it is not set,
it is [ComboboxEditorDefaults.minimumResultsForSearch](ComboboxEditorDefaults.md#minimumresultsforsearch).

***

### multiple?

> `optional` **multiple**: `boolean`

Whether multiple items can be selected.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

The icon of the placeholder, e.g. the icon of the field or of the filter, which the editor shows when nothing is
selected.

***

### selectAll?

> `optional` **selectAll**: `boolean`

Whether a checklist, see [checkList](#checklist), has an item that selects all the results that are shown, or clears
them when they are all selected. Its text tells which: "Select all", "Select all matching" when something is
typed, or "Select shown" when there are more results than the ones that are loaded, e.g. of an asynchronous
source, whose results come in pages. Default is true.

***

### textKeyField?

> `optional` **textKeyField**: `string`

The field of an item, e.g. the column of a lookup, that holds its local text key, which the editor localizes, or
"text" when the text of an item is its key. When it is not set, the text of an item is shown as it is, which is
what a lookup or a list service does by default, as their texts are data, and may look like keys.
