[@serenity-is/sleekgrid](../README.md) / EditorHost

# Interface: EditorHost

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Minimal grid/host surface required by cell editors to navigate and resolve editors.

## Extended by

- [`ISleekGrid`](ISleekGrid.md)

## Properties

### onCompositeEditorChange

> **onCompositeEditorChange**: [`EventEmitter`](../classes/EventEmitter.md)\<`any`\>

Emits when a composite-editor field value changes; editors forward changes through this.

## Methods

### getActiveCell()

> **getActiveCell**(): [`RowCell`](RowCell.md)

Returns the currently active cell, or `null` when no cell is active.

#### Returns

[`RowCell`](RowCell.md)

***

### getEditorFactory()

> **getEditorFactory**(): [`EditorFactory`](EditorFactory.md)

Resolves the editor factory for a given column/row.

#### Returns

[`EditorFactory`](EditorFactory.md)

***

### navigateNext()

> **navigateNext**(): `boolean`

Moves focus to the next focusable cell.

#### Returns

`boolean`

`true` if focus moved.

***

### navigatePrev()

> **navigatePrev**(): `boolean`

Moves focus to the previous focusable cell.

#### Returns

`boolean`

`true` if focus moved.
