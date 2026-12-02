[@serenity-is/corelib](../README.md) / QuickSearchArgs

# Interface: QuickSearchArgs

Defined in: [src/ui/datagrid/quicksearchinput.tsx:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L19)

Arguments passed to quick search callbacks.

## Properties

### done()

> **done**: (`found?`) => `void`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L25)

Callback to signal that the search completed; pass false when no results were found.

#### Parameters

##### found?

`boolean`

#### Returns

`void`

***

### field?

> `optional` **field**: `string`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:21](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L21)

Name of the selected search field, if any.

***

### handled?

> `optional` **handled**: `boolean`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L27)

When set, the search was already handled by a callback.

***

### query

> **query**: `string`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L23)

The search query text.
