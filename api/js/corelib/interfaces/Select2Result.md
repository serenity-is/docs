[@serenity-is/corelib](../README.md) / Select2Result

# Interface: Select2Result

Defined in: [src/ui/editors/select2.tsx:76](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L76)

Result of a Select2 query.

## Properties

### context?

> `optional` **context**: `any`

Defined in: [src/ui/editors/select2.tsx:86](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L86)

Additional context.

***

### errorInfo?

> `optional` **errorInfo**: `any`

Defined in: [src/ui/editors/select2.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L80)

Error information.

***

### hasError?

> `optional` **hasError**: `boolean`

Defined in: [src/ui/editors/select2.tsx:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L78)

Whether the query failed.

***

### more?

> `optional` **more**: `boolean`

Defined in: [src/ui/editors/select2.tsx:84](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L84)

Whether there are more results.

***

### results

> **results**: [`Select2Item`](Select2Item.md)[]

Defined in: [src/ui/editors/select2.tsx:82](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L82)

The result items.
