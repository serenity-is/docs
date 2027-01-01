[@serenity-is/corelib](../README.md) / GroupByResult

# Type Alias: GroupByResult\<TItem\>

> **GroupByResult**\<`TItem`\> = `object`

Defined in: [src/compat/arrays-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/arrays-compat.ts)

Result returned by [groupBy](../functions/groupBy.md).

## Remarks

Provides both dictionary (`byKey`) and ordered (`inOrder`) access to groups.

## Type Parameters

### TItem

`TItem`

Element type of the source array.

## Properties

### byKey

> **byKey**: `object`

Dictionary mapping stringified key to its [GroupByElement](GroupByElement.md).

#### Index Signature

\[`key`: `string`\]: [`GroupByElement`](GroupByElement.md)\<`TItem`\>

***

### inOrder

> **inOrder**: [`GroupByElement`](GroupByElement.md)\<`TItem`\>[]

Groups in order of first encounter in the source array.
