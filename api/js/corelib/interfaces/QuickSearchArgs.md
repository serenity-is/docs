[@serenity-is/corelib](../README.md) / QuickSearchArgs

# Interface: QuickSearchArgs

Defined in: [src/ui/datagrid/quicksearchinput.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx)

Arguments passed to quick search callbacks.

## Properties

### done()

> **done**: (`found?`) => `void`

Callback to signal that the search completed; pass false when no results were found.

#### Parameters

##### found?

`boolean`

#### Returns

`void`

***

### field?

> `optional` **field**: `string`

Name of the selected search field, if any.

***

### handled?

> `optional` **handled**: `boolean`

When set, the search was already handled by a callback.

***

### query

> **query**: `string`

The search query text.
