[@serenity-is/corelib](../README.md) / Signal

# Interface: Signal\<T\>

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

A writable signal whose `value` can be set.

## Extends

- [`SignalLike`](SignalLike.md)\<`T`\>

## Type Parameters

### T

`T`

The type of the signal's value.

## Accessors

### value

#### Set Signature

> **set** **value**(`value`): `void`

Current value; reading may track a dependency when inside an effect/computed.

##### Parameters

###### value

`T`

#### Overrides

[`SignalLike`](SignalLike.md).[`value`](SignalLike.md#value)

## Inherited Members

From [`SignalLike`](SignalLike.md): [`peek`](SignalLike.md#peek), [`subscribe`](SignalLike.md#subscribe)
