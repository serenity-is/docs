[@serenity-is/corelib](../../../../README.md) / [AggregateFormatting](../README.md) / formatAggregateValue

# Function: formatAggregateValue()

> **formatAggregateValue**(`column`, `value`, `ctx?`): `FormatterResult`

Defined in: [src/slick/aggregateformatting.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregateformatting.tsx#L27)

Formats the value of an aggregate, e.g. a total, as the cells of a totals row show it, so that a text
like the totals of a pager uses the same formatting. It uses the formatter of the column, and falls
back to a number formatted by its display format.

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

`FormatterResult`

The formatted value, which may be markup when the column formatter returns an element.
