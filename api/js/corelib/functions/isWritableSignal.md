[@serenity-is/corelib](../README.md) / isWritableSignal

# Function: isWritableSignal()

> **isWritableSignal**\<`T`\>(`obj`): `obj` is [`Signal`](../interfaces/Signal.md)\<`T`\>

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

A type guard that checks if an object is a writable signal, meaning it passes the `isSignalLike` check
and the `value` property has a setter or is writable.

## Type Parameters

### T

`T`

## Parameters

### obj

`any`

The object to check.

## Returns

`obj` is [`Signal`](../interfaces/Signal.md)\<`T`\>

`true` if the object is a writable signal.
