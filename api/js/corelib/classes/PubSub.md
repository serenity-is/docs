[@serenity-is/corelib](../README.md) / PubSub

# Class: PubSub\<TEvent\>

Defined in: [src/base/pubsub.ts:3](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts#L3)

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

Defined in: [src/base/pubsub.ts:28](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts#L28)

#### Returns

`void`

***

### notify()

> **notify**(`e`, `opt?`): `void`

Defined in: [src/base/pubsub.ts:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts#L19)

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

Defined in: [src/base/pubsub.ts:7](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts#L7)

#### Parameters

##### fn

(`e`) => `void`

#### Returns

`void`

***

### unsubscribe()

> **unsubscribe**(`fn`): `void`

Defined in: [src/base/pubsub.ts:11](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/pubsub.ts#L11)

#### Parameters

##### fn

(`e`) => `void`

#### Returns

`void`
