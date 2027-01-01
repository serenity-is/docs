[@serenity-is/sleekgrid](../README.md) / resolveForceFitLimits

# Function: resolveForceFitLimits()

> **resolveForceFitLimits**(`value`): [`ForceFitLimits`](../interfaces/ForceFitLimits.md) \| `null`

Defined in: [src/core/column-fit.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column-fit.ts)

Returns the limits of fitting the columns that a `forceFitLimits` option gives, or `null` for none, when it is
`"none"` or empty, which fits the columns the classic way.

## Parameters

### value

[`ForceFitLimits`](../interfaces/ForceFitLimits.md) \| `"none"`

The `forceFitLimits` option of a grid.

## Returns

[`ForceFitLimits`](../interfaces/ForceFitLimits.md) \| `null`
