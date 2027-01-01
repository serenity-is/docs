[@serenity-is/corelib](../README.md) / PubSub

# Class: PubSub\<TEvent\>

Defined in: [src/base/pubsub.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts)

A simple publisher-subscriber implementation.

## Type Parameters

### TEvent

`TEvent` = \{ \}

## Methods

### clear()

> **clear**(): `void`

#### Returns

`void`

***

### notify()

> **notify**(`e`, `opt?`): `void`

#### Parameters

##### e

`TEvent`

##### opt?

`object`

###### isCancelled()

(`e`) => `boolean`

###### Parameters

###### e

`TEvent`

###### Returns

`boolean`

#### Returns

`void`

***

### subscribe()

> **subscribe**(`fn`): `void`

#### Parameters

##### fn

(`e`) => `void`

#### Returns

`void`

***

### unsubscribe()

> **unsubscribe**(`fn`): `void`

#### Parameters

##### fn

(`e`) => `void`

#### Returns

`void`
