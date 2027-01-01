[@serenity-is/corelib](../README.md) / Select2QueryOptions

# Interface: Select2QueryOptions

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

Options passed to a Select2 query callback.

## Properties

### callback()?

> `optional` **callback**: (`data`) => `void`

Callback invoked with the results.

#### Parameters

##### data

[`Select2Result`](Select2Result.md)

#### Returns

`void`

***

### context?

> `optional` **context**: `any`

Additional context.

***

### element?

> `optional` **element**: [`Select2Element`](../type-aliases/Select2Element.md)

The element the query is for.

***

### matcher()?

> `optional` **matcher**: (`term`, `text`, `data?`) => `boolean`

Custom matcher function.

#### Parameters

##### term

`string`

##### text

`string`

##### data?

`any`

#### Returns

`boolean`

***

### page?

> `optional` **page**: `number`

The page number.

***

### term?

> `optional` **term**: `string`

The search term.
