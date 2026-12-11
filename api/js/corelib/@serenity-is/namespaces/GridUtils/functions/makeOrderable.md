[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / makeOrderable

# Function: makeOrderable()

> **makeOrderable**(`grid`, `handleMove`): `void`

Defined in: [src/ui/helpers/gridutils.tsx:234](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx#L234)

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
