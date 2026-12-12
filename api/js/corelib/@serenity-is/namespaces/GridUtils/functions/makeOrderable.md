[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / makeOrderable

# Function: makeOrderable()

> **makeOrderable**(`grid`, `handleMove`): `void`

Defined in: [src/ui/helpers/gridutils.tsx:235](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx#L235)

Makes the rows of a grid reorderable by dragging.

## Parameters

### grid

`ISleekGrid`

The sleek grid.

### handleMove

(`rows`, `insertBefore`) => `void`

Callback invoked with the moved row indexes and the insert-before index.

## Returns

`void`
