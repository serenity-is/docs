[@serenity-is/sleekgrid](../README.md) / EditorClass

# Interface: EditorClass

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Constructor type for cell editors.

## Constructors

### Constructor

> **new EditorClass**(`options`): [`Editor`](Editor.md)

Instantiates the editor for the given options.

#### Parameters

##### options

[`EditorOptions`](EditorOptions.md)

#### Returns

[`Editor`](Editor.md)

## Properties

### suppressClearOnEdit?

> `optional` **suppressClearOnEdit**: `boolean`

When `true`, the editor is not cleared on first key press; the existing
value is preserved and the key is forwarded to the editor.
