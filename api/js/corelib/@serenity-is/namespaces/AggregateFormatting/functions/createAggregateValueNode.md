[@serenity-is/corelib](../../../../README.md) / [AggregateFormatting](../README.md) / createAggregateValueNode

# Function: createAggregateValueNode()

> **createAggregateValueNode**(`column`, `value`, `ctx?`): `HTMLElement`

Defined in: [src/slick/aggregateformatting.tsx:72](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregateformatting.tsx#L72)

Creates an element that shows the value of an aggregate, formatted as the cells of a totals row show
it, e.g. to put it in the content a pager shows next to its controls. Use [formatAggregateValue](formatAggregateValue.md)
when the formatted value goes into a node of your own.

## Parameters

### column

`Column`

The column the aggregate belongs to.

### value

`any`

The value of the aggregate for that column.

### ctx?

`Partial`\<`FormatterContext`\>

The formatter context to take the grid, escaping and sanitizer from, when available.

## Returns

`HTMLElement`

An element with the formatted value.
