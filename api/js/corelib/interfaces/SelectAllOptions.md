[@serenity-is/corelib](../README.md) / SelectAllOptions

# Interface: SelectAllOptions

Defined in: [src/ui/editors/select2.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L58)

The texts of the item that selects all the results of a multiple select, or clears them, see
[Select2Options.selectAll](Select2Options.md#selectall). The item tells what it acts on: all the results, the ones that match what is typed,
or the ones that are shown, when there are more pages of results that are not loaded yet.

## Properties

### clearMatchingText?

> `optional` **clearMatchingText**: `string`

Defined in: [src/ui/editors/select2.tsx:66](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L66)

The text of the item when something is typed and all the results are selected, e.g. "Clear all matching".

***

### clearShownText?

> `optional` **clearShownText**: `string`

Defined in: [src/ui/editors/select2.tsx:70](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L70)

The text of the item when there are more results than the ones loaded, all selected, e.g. "Clear shown".

***

### clearText?

> `optional` **clearText**: `string`

Defined in: [src/ui/editors/select2.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L62)

The text of the item when all the results are selected, e.g. "Clear all".

***

### matchingText?

> `optional` **matchingText**: `string`

Defined in: [src/ui/editors/select2.tsx:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L64)

The text of the item when something is typed, e.g. "Select all matching".

***

### shownText?

> `optional` **shownText**: `string`

Defined in: [src/ui/editors/select2.tsx:68](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L68)

The text of the item when there are more results than the ones that are loaded, e.g. "Select shown".

***

### text?

> `optional` **text**: `string`

Defined in: [src/ui/editors/select2.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L60)

The text of the item, e.g. "Select all".
