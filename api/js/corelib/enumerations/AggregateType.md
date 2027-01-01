[@serenity-is/corelib](../README.md) / AggregateType

# Enumeration: AggregateType

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

The kind of a value that is calculated from the rows of a list request. The values of the ones that are
also in `SummaryType` are the same.

## Enumeration Members

### Avg

> **Avg**: `2`

The average of the values of the field, without the null ones.

***

### Count

> **Count**: `0`

The number of the rows, or of the rows whose field is not null when a field is given.

***

### DistinctCount

> **DistinctCount**: `5`

The number of the different values of the field, without null.

***

### Max

> **Max**: `4`

The largest value of the field.

***

### Min

> **Min**: `3`

The smallest value of the field.

***

### Sum

> **Sum**: `1`

The sum of the values of the field.
