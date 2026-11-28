[@serenity-is/corelib](../README.md) / ComboboxInplaceAddOptions

# Interface: ComboboxInplaceAddOptions

Defined in: [src/ui/editors/comboboxeditor.tsx:101](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L101)

Options for in-place add functionality in combobox editors.

## Extended by

- [`ComboboxEditorOptions`](ComboboxEditorOptions.md)

## Properties

### dialogType?

> `optional` **dialogType**: `string` \| [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Defined in: [src/ui/editors/comboboxeditor.tsx:107](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L107)

Dialog type used for in-place add.

***

### inplaceAdd?

> `optional` **inplaceAdd**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L103)

Whether in-place add is enabled.

***

### inplaceAddPermission?

> `optional` **inplaceAddPermission**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L105)

Permission required for in-place add.

***

### openDialogAsPanel?

> `optional` **openDialogAsPanel**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:109](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L109)

Whether the in-place add dialog opens as a panel.
