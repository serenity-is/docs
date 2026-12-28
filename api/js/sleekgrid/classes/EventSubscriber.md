[@serenity-is/sleekgrid](../README.md) / EventSubscriber

# Class: EventSubscriber

Defined in: [src/core/event.ts:279](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts#L279)

Aggregates subscriptions across multiple emitters and allows bulk unsubscribe.
Useful for plugins/components that subscribe to many grid events and need
a single `unsubscribeAll()` on destroy.

## Constructors

### Constructor

> **new EventSubscriber**(): `EventSubscriber`

#### Returns

`EventSubscriber`

## Methods

### subscribe()

> **subscribe**\<`TArgs`, `TEvent`\>(`event`, `handler`): `this`

Defined in: [src/core/event.ts:288](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts#L288)

Subscribes `handler` to `event` and tracks the pair for later bulk cleanup.

#### Type Parameters

##### TArgs

`TArgs`

##### TEvent

`TEvent`

#### Parameters

##### event

[`EventEmitter`](EventEmitter.md)\<`TArgs`, `TEvent`\>

Emitter to subscribe to.

##### handler

[`EventCallback`](../type-aliases/EventCallback.md)\<`TArgs`, `TEvent`\>

Handler to register.

#### Returns

`this`

`this` for chaining.

***

### unsubscribe()

> **unsubscribe**\<`TArgs`, `TEvent`\>(`event`, `handler`): `this`

Defined in: [src/core/event.ts:304](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts#L304)

Unsubscribes a previously tracked handler.

#### Type Parameters

##### TArgs

`TArgs`

##### TEvent

`TEvent`

#### Parameters

##### event

[`EventEmitter`](EventEmitter.md)\<`TArgs`, `TEvent`\>

Emitter the handler was subscribed to.

##### handler

[`EventCallback`](../type-aliases/EventCallback.md)\<`TArgs`, `TEvent`\>

Handler to remove.

#### Returns

`this`

`this` for chaining.

***

### unsubscribeAll()

> **unsubscribeAll**(): `EventSubscriber`

Defined in: [src/core/event.ts:322](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts#L322)

Unsubscribes all tracked handlers.

#### Returns

`EventSubscriber`

`this` for chaining.
