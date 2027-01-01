[@serenity-is/sleekgrid](../README.md) / EditCommand

# Interface: EditCommand

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Command produced by an editor commit; supports undo/redo when the grid's
`editCommandHandler` queues it.

## Properties

### cell

> **cell**: `number`

Cell/column index that was edited.

***

### editor

> **editor**: [`Editor`](Editor.md)

Editor instance that produced the change.

***

### execute()

> **execute**: () => `void`

Applies the edit.

#### Returns

`void`

***

### prevSerializedValue

> **prevSerializedValue**: `any`

Previous serialized value before the edit.

***

### row

> **row**: `number`

Row index that was edited.

***

### serializedValue

> **serializedValue**: `any`

New serialized value from the editor.

***

### undo()

> **undo**: () => `void`

Reverts the edit.

#### Returns

`void`
