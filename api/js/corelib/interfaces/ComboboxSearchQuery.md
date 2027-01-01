[@serenity-is/corelib](../README.md) / ComboboxSearchQuery

# Interface: ComboboxSearchQuery

Defined in: [src/ui/editors/combobox.ts:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L41)

Query passed to a combobox search callback.

## Properties

### checkMore?

> `optional` **checkMore**: `boolean`

Defined in: [src/ui/editors/combobox.ts:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L51)

Whether to check for more results.

***

### idList?

> `optional` **idList**: `string`[]

Defined in: [src/ui/editors/combobox.ts:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L45)

List of ids to initialize the selection from.

***

### initSelection?

> `optional` **initSelection**: `boolean`

Defined in: [src/ui/editors/combobox.ts:53](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L53)

Whether this is an initial selection query.

***

### searchTerm?

> `optional` **searchTerm**: `string`

Defined in: [src/ui/editors/combobox.ts:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L43)

The search term.

***

### signal?

> `optional` **signal**: `AbortSignal`

Defined in: [src/ui/editors/combobox.ts:55](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L55)

Abort signal for cancelling the query.

***

### skip?

> `optional` **skip**: `number`

Defined in: [src/ui/editors/combobox.ts:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L47)

Number of items to skip.

***

### take?

> `optional` **take**: `number`

Defined in: [src/ui/editors/combobox.ts:49](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L49)

Number of items to take.
