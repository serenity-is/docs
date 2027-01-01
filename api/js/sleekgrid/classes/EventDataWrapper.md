[@serenity-is/sleekgrid](../README.md) / EventDataWrapper

# Class: EventDataWrapper\<TArgs, TEvent\>

Defined in: [src/core/event.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts)

Wraps a native DOM event and a payload object, exposing propagation controls.
Property access for common DOM fields (e.g. `clientX`, `key`, `target`) and arg keys
(`grid`, `row`, `cell`) is dynamically proxied via getters installed by
`initializeEventDataProps()`.

## Type Parameters

### TArgs

`TArgs`

Event payload type.

### TEvent

`TEvent` = \{ \}

Wrapped native event type.

## Implements

- [`IEventData`](../interfaces/IEventData.md)\<`TArgs`, `TEvent`\>

## Constructors

### Constructor

> **new EventDataWrapper**\<`TArgs`, `TEvent`\>(`event?`, `args?`): `EventDataWrapper`\<`TArgs`, `TEvent`\>

#### Parameters

##### event?

`TEvent`

##### args?

`TArgs`

#### Returns

`EventDataWrapper`\<`TArgs`, `TEvent`\>

## Accessors

### args

#### Get Signature

> **get** **args**(): `TArgs`

Payload supplied by the event emitter (e.g. `{row, cell, grid}`).

##### Returns

`TArgs`

Payload supplied by the event emitter (e.g. `{row, cell, grid}`).

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`args`](../interfaces/IEventData.md#args)

***

### defaultPrevented

#### Get Signature

> **get** **defaultPrevented**(): `boolean`

Whether [IEventData.preventDefault](../interfaces/IEventData.md#preventdefault) has been called.

##### Returns

`boolean`

Whether [IEventData.preventDefault](../interfaces/IEventData.md#preventdefault) has been called.

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`defaultPrevented`](../interfaces/IEventData.md#defaultprevented)

***

### nativeEvent

#### Get Signature

> **get** **nativeEvent**(): `TEvent`

The wrapped native DOM event, if any.

##### Returns

`TEvent`

The wrapped native DOM event, if any.

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`nativeEvent`](../interfaces/IEventData.md#nativeevent)

## Methods

### addReturnValue()

> **addReturnValue**(`value`): `void`

#### Parameters

##### value

`any`

#### Returns

`void`

***

### getReturnValue()

> **getReturnValue**(): `any`

Returns the last non-`undefined` return value from the handlers that have run.

#### Returns

`any`

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`getReturnValue`](../interfaces/IEventData.md#getreturnvalue)

***

### getReturnValues()

> **getReturnValues**(): `any`[]

Returns all return values collected from handlers.

#### Returns

`any`[]

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`getReturnValues`](../interfaces/IEventData.md#getreturnvalues)

***

### isDefaultPrevented()

> **isDefaultPrevented**(): `boolean`

Returns `true` if [IEventData.preventDefault](../interfaces/IEventData.md#preventdefault) has been called or the native event is default-prevented.

#### Returns

`boolean`

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`isDefaultPrevented`](../interfaces/IEventData.md#isdefaultprevented)

***

### isImmediatePropagationStopped()

> **isImmediatePropagationStopped**(): `boolean`

Returns whether [EventDataWrapper.stopImmediatePropagation](#stopimmediatepropagation) was called on this event object.

#### Returns

`boolean`

`true` if immediate propagation was stopped.

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`isImmediatePropagationStopped`](../interfaces/IEventData.md#isimmediatepropagationstopped)

***

### isPropagationStopped()

> **isPropagationStopped**(): `boolean`

Returns whether [EventDataWrapper.stopPropagation](#stoppropagation) was called on this event object.

#### Returns

`boolean`

`true` if propagation was stopped.

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`isPropagationStopped`](../interfaces/IEventData.md#ispropagationstopped)

***

### preventDefault()

> **preventDefault**(): `void`

Prevents the default action associated with the event.

#### Returns

`void`

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`preventDefault`](../interfaces/IEventData.md#preventdefault)

***

### stopImmediatePropagation()

> **stopImmediatePropagation**(): `void`

Prevents remaining handlers from being executed and stops DOM propagation.

#### Returns

`void`

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`stopImmediatePropagation`](../interfaces/IEventData.md#stopimmediatepropagation)

***

### stopPropagation()

> **stopPropagation**(): `void`

Stops event from propagating up the DOM tree and marks it as propagation-stopped.

#### Returns

`void`

#### Implementation of

[`IEventData`](../interfaces/IEventData.md).[`stopPropagation`](../interfaces/IEventData.md#stoppropagation)
