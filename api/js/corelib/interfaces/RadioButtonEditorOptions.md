[@serenity-is/corelib](../README.md) / RadioButtonEditorOptions

# Interface: RadioButtonEditorOptions

Defined in: [src/ui/editors/radiobuttoneditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx)

Options for the [RadioButtonEditor](../classes/RadioButtonEditor.md).

## Properties

### enumKey?

> `optional` **enumKey**: `string`

Key of the enum to load radio options from.

***

### enumType?

> `optional` **enumType**: `any`

The enum type to load radio options from.

***

### lookupKey?

> `optional` **lookupKey**: `string`

Key of the lookup to load radio options from.

***

### segmented?

> `optional` **segmented**: `boolean`

Shows the options as a segmented control, a row of joined buttons one of which is on, instead of radio buttons
with their texts. It is for a few options with short texts, as they are side by side. The value is the same.
