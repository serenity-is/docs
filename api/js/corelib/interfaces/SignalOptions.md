[@serenity-is/corelib](../README.md) / SignalOptions

# Interface: SignalOptions\<T\>

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

Options for creating a signal via [signal](../variables/signal.md) / [computed](../variables/computed.md).
Re-exported from `@preact/signals-core`.

## Type Parameters

### T

`T`

Type of the signal's value.

## Properties

### name?

> `optional` **name**: `string`

Optional debug name for the signal.

***

### unwatched()?

> `optional` **unwatched**: (`this`) => `void`

Called when the signal loses its last subscriber.

#### Parameters

##### this

[`SignalLike`](SignalLike.md)\<`T`\>

#### Returns

`void`

***

### watched()?

> `optional` **watched**: (`this`) => `void`

Called when the signal gains its first subscriber.

#### Parameters

##### this

[`SignalLike`](SignalLike.md)\<`T`\>

#### Returns

`void`
