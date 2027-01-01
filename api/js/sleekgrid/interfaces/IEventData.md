[@serenity-is/sleekgrid](../README.md) / IEventData

# Interface: IEventData\<TArgs, TEvent\>

Defined in: [src/core/event.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/event.ts)

Core event object passed to every grid event handler. Mirrors W3C/jQuery event
semantics with propagation and default-prevent controls.

## Type Parameters

### TArgs

`TArgs` = \{ \}

Payload specific to the event.

### TEvent

`TEvent` = \{ \}

Native DOM event wrapped by this object.

## Properties

### args

> **args**: `TArgs`

Payload supplied by the event emitter (e.g. `{row, cell, grid}`).

***

### defaultPrevented

> **defaultPrevented**: `boolean`

Whether [IEventData.preventDefault](#preventdefault) has been called.

***

### nativeEvent

> **nativeEvent**: `TEvent` \| `null` \| `undefined`

The wrapped native DOM event, if any.

## Methods

### getReturnValue()

> **getReturnValue**(): `any`

Returns the last non-`undefined` return value from the handlers that have run.

#### Returns

`any`

***

### getReturnValues()

> **getReturnValues**(): `any`[]

Returns all return values collected from handlers.

#### Returns

`any`[]

***

### isDefaultPrevented()

> **isDefaultPrevented**(): `boolean`

Returns `true` if [IEventData.preventDefault](#preventdefault) has been called or the native event is default-prevented.

#### Returns

`boolean`

***

### isImmediatePropagationStopped()

> **isImmediatePropagationStopped**(): `boolean`

Returns `true` if [IEventData.stopImmediatePropagation](#stopimmediatepropagation) has been called.

#### Returns

`boolean`

***

### isPropagationStopped()

> **isPropagationStopped**(): `boolean`

Returns `true` if [IEventData.stopPropagation](#stoppropagation) has been called.

#### Returns

`boolean`

***

### preventDefault()

> **preventDefault**(): `void`

Prevents the default action associated with the event.

#### Returns

`void`

***

### stopImmediatePropagation()

> **stopImmediatePropagation**(): `void`

Prevents remaining handlers from being executed. Also stops DOM propagation.

#### Returns

`void`

***

### stopPropagation()

> **stopPropagation**(): `void`

Stops the event from bubbling further, but remaining handlers on the same
emitter still run. Also calls `stopPropagation` on the native event when present.

#### Returns

`void`
