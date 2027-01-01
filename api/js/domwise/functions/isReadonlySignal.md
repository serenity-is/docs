[@serenity-is/domwise](../README.md) / isReadonlySignal

# Function: isReadonlySignal()

> **isReadonlySignal**\<`T`\>(`obj`): `obj` is [`Computed`](../interfaces/Computed.md)\<`T`\>

Defined in: [src/signal-util.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/src/signal-util.ts)

A type guard that checks if an object is a readonly (computed) signal, meaning it passes the `isSignalLike` check
but the `value` property is not writable.

## Type Parameters

### T

`T` = `any`

## Parameters

### obj

`any`

The object to check.

## Returns

`obj` is [`Computed`](../interfaces/Computed.md)\<`T`\>

`true` if the object is a readonly signal.
