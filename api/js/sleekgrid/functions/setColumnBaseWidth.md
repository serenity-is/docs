[@serenity-is/sleekgrid](../README.md) / setColumnBaseWidth

# Function: setColumnBaseWidth()

> **setColumnBaseWidth**(`column`, `width`, `opt?`): `void`

Defined in: [src/core/column-fit.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column-fit.ts)

Sets the width of a column so that fitting with `forceFitLimits` starts from it, also when the column had just that
width from the last fitting. A `fitWidth` that was measured before is dropped. Call `columnsResized` of the grid after setting the widths.

## Parameters

### column

[`Column`](../interfaces/Column.md)

The column.

### width

`number`

The width in pixels.

### opt?

`object`

#### fixed?

`boolean`

Whether fitting keeps the width, like the one of a column the user resized, `false` by default.

## Returns

`void`
