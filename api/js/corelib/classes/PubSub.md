[@serenity-is/corelib](../README.md) / PubSub

# Class: PubSub\<TEvent\>

Defined in: [src/base/pubsub.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts)

A simple publisher-subscriber implementation.

## Type Parameters

### TEvent

`TEvent` = \{ \}

## Constructors

### Constructor

> **new PubSub**\<`TEvent`\>(): `PubSub`\<`TEvent`\>

#### Returns

`PubSub`\<`TEvent`\>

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

###### isCancelled

(`e`) => `boolean`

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
