[@serenity-is/sleekgrid](../README.md) / EditController

# Interface: EditController

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Active edit controller implemented by the grid; managed by [EditorLock](../classes/EditorLock.md).

## Methods

### cancelCurrentEdit()

> **cancelCurrentEdit**(): `boolean`

Cancels the current edit if any.

#### Returns

`boolean`

`true` if cancelled or no edit was active.

***

### commitCurrentEdit()

> **commitCurrentEdit**(): `boolean`

Commits the current edit if any.

#### Returns

`boolean`

`true` if committed or no edit was active, `false` if validation failed.
