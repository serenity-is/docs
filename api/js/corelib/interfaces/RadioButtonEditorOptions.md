[@serenity-is/corelib](../README.md) / RadioButtonEditorOptions

# Interface: RadioButtonEditorOptions

Defined in: [src/ui/editors/radiobuttoneditor.tsx:11](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx#L11)

Options for the [RadioButtonEditor](../classes/RadioButtonEditor.md).

## Properties

### enumKey?

> `optional` **enumKey**: `string`

Defined in: [src/ui/editors/radiobuttoneditor.tsx:13](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx#L13)

Key of the enum to load radio options from.

***

### enumType?

> `optional` **enumType**: `any`

Defined in: [src/ui/editors/radiobuttoneditor.tsx:15](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx#L15)

The enum type to load radio options from.

***

### lookupKey?

> `optional` **lookupKey**: `string`

Defined in: [src/ui/editors/radiobuttoneditor.tsx:17](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx#L17)

Key of the lookup to load radio options from.

***

### segmented?

> `optional` **segmented**: `boolean`

Defined in: [src/ui/editors/radiobuttoneditor.tsx:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx#L22)

Shows the options as a segmented control, a row of joined buttons one of which is on, instead of radio buttons
with their texts. It is for a few options with short texts, as they are side by side. The value is the same.
