[@serenity-is/sleekgrid](../README.md) / getColumnBaseWidth

# Function: getColumnBaseWidth()

> **getColumnBaseWidth**(`column`): `number`

Defined in: [src/core/column-fit.ts:21](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column-fit.ts#L21)

Returns the width of a column before fitting with `forceFitLimits`, or its width when it was not fitted
or its width changed since. Save this one when keeping column widths, so a fitted width does not become
the base of the next fitting.

## Parameters

### column

[`Column`](../interfaces/Column.md)

The column.

## Returns

`number`
