[@serenity-is/sleekgrid](../README.md) / EventEmitter

# Class: EventEmitter\<TArgs, TEvent\>

Defined in: [src/core/event.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts)

Lightweight publish–subscribe implementation used for all SleekGrid events.

## Type Parameters

### TArgs

`TArgs` = `any`

Payload type.

### TEvent

`TEvent` = \{ \}

Wrapped native event type.

## Constructors

### Constructor

> **new EventEmitter**\<`TArgs`, `TEvent`\>(): `EventEmitter`\<`TArgs`, `TEvent`\>

#### Returns

`EventEmitter`\<`TArgs`, `TEvent`\>

## Methods

### clear()

> **clear**(): `void`

Removes all registered handlers.

#### Returns

`void`

***

### notify()

> **notify**(`args?`, `e?`, `scope?`): [`EventData`](../type-aliases/EventData.md)\<`TArgs`, `TEvent`\>

Fires the event, invoking all subscribers in order until propagation is stopped.

#### Parameters

##### args?

`TArgs`

Payload passed to handlers as `e.args`.

##### e?

`TEvent`

Optional native DOM event to wrap.

##### scope?

`object`

`this` value for handlers; defaults to the emitter itself.

#### Returns

[`EventData`](../type-aliases/EventData.md)\<`TArgs`, `TEvent`\>

The [EventData](../type-aliases/EventData.md) object created for this notification (carries return values and propagation flags).

***

### subscribe()

> **subscribe**(`fn`): `void`

Registers an event handler to be invoked when the event is fired.
Handlers receive `(eventData, args)` and run in insertion order.

#### Parameters

##### fn

[`EventCallback`](../type-aliases/EventCallback.md)\<`TArgs`, `TEvent`\>

Handler to register.

#### Returns

`void`

***

### unsubscribe()

> **unsubscribe**(`fn`): `void`

Removes a previously registered handler.

#### Parameters

##### fn

[`EventCallback`](../type-aliases/EventCallback.md)\<`TArgs`, `TEvent`\>

Handler to remove; must be the exact function reference passed to [EventEmitter.subscribe](#subscribe).

#### Returns

`void`
