[@serenity-is/corelib](../README.md) / Select2Result

# Interface: Select2Result

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

Result of a Select2 query.

## Properties

### context?

> `optional` **context**: `any`

Additional context.

***

### errorInfo?

> `optional` **errorInfo**: `any`

Error information.

***

### hasError?

> `optional` **hasError**: `boolean`

Whether the query failed.

***

### more?

> `optional` **more**: `boolean`

Whether there are more results.

***

### results

> **results**: [`Select2Item`](Select2Item.md)[]

The result items.
