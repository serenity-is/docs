[@serenity-is/corelib](../README.md) / ComboboxSearchQuery

# Interface: ComboboxSearchQuery

Defined in: [src/ui/editors/combobox.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts)

Query passed to a combobox search callback.

## Properties

### checkMore?

> `optional` **checkMore**: `boolean`

Whether to check for more results.

***

### idList?

> `optional` **idList**: `string`[]

List of ids to initialize the selection from.

***

### initSelection?

> `optional` **initSelection**: `boolean`

Whether this is an initial selection query.

***

### searchTerm?

> `optional` **searchTerm**: `string`

The search term.

***

### signal?

> `optional` **signal**: `AbortSignal`

Abort signal for cancelling the query.

***

### skip?

> `optional` **skip**: `number`

Number of items to skip.

***

### take?

> `optional` **take**: `number`

Number of items to take.
