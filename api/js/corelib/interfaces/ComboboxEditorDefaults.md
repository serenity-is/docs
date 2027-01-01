[@serenity-is/corelib](../README.md) / ComboboxEditorDefaults

# Interface: ComboboxEditorDefaults

Defined in: [src/ui/editors/comboboxeditor.tsx:132](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L132)

The defaults of the combobox editors, see [ComboboxEditor.defaults](../classes/ComboboxEditor.md#defaults), which an application can change once, e.g.
in its script initialization, before the editors are created. An option of an editor takes precedence over them.

## Properties

### emptyItemText

> **emptyItemText**: `string` \| () => `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:140](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L140)

The text of the empty item, which is the placeholder of an editor that has nothing selected, when the editor has
no placeholder of its own. Default is an empty string, which shows no text, but still lets the selection be
cleared, while `null` shows no placeholder, and does not let it be cleared. A callback is called each time it is
needed, so it can return a local text that is not loaded yet when the default is set, e.g. to show "--select--"
as before: `ComboboxEditor.defaults.emptyItemText = () => SelectEditorTexts.EmptyItemText`.

***

### keepUnlistedValues?

> `optional` **keepUnlistedValues**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L149)

The default of [ComboboxCommonOptions.keepUnlistedValues](ComboboxCommonOptions.md#keepunlistedvalues). Not set by default, which is false.

***

### maxSummaryItems

> **maxSummaryItems**: `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:147](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L147)

The default of [ComboboxCommonOptions.maxSummaryItems](ComboboxCommonOptions.md#maxsummaryitems). Default is -1, which names them all, with the count
of the selection after them.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:142](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L142)

The default of [ComboboxCommonOptions.minimumResultsForSearch](ComboboxCommonOptions.md#minimumresultsforsearch). Not set by default, so the select shows a search box for any number of results.
