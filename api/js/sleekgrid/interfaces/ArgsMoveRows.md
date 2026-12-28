[@serenity-is/sleekgrid](../README.md) / ArgsMoveRows

# Interface: ArgsMoveRows

Defined in: [src/plugins/rowmovemanager.ts:25](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowmovemanager.ts#L25)

Payload for row-move events ([RowMoveManager.onBeforeMoveRows](../classes/RowMoveManager.md#onbeforemoverows) / [RowMoveManager.onMoveRows](../classes/RowMoveManager.md#onmoverows)).

## Properties

### insertBefore

> **insertBefore**: `number`

Defined in: [src/plugins/rowmovemanager.ts:29](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowmovemanager.ts#L29)

Insertion index before which the rows should be placed.

***

### rows

> **rows**: `number`[]

Defined in: [src/plugins/rowmovemanager.ts:27](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowmovemanager.ts#L27)

Data rows being moved (view indices, in display order).
