[@serenity-is/sleekgrid](../README.md) / ArgsMoveRows

# Interface: ArgsMoveRows

Defined in: [src/plugins/rowmovemanager.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowmovemanager.ts)

Payload for row-move events ([RowMoveManager.onBeforeMoveRows](../classes/RowMoveManager.md#onbeforemoverows) / [RowMoveManager.onMoveRows](../classes/RowMoveManager.md#onmoverows)).

## Properties

### insertBefore

> **insertBefore**: `number`

Insertion index before which the rows should be placed.

***

### rows

> **rows**: `number`[]

Data rows being moved (view indices, in display order).
