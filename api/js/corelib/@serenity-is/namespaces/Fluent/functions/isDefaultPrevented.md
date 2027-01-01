[@serenity-is/corelib](../../../../README.md) / [Fluent](../README.md) / isDefaultPrevented

# Function: isDefaultPrevented()

> **isDefaultPrevented**(`event`): `boolean`

Defined in: [src/base/fluent.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/fluent.ts)

Tests whether `preventDefault()` was called on the event, supporting both native and jQuery-wrapped events.

## Parameters

### event

`object`

Event object, possibly with a jQuery `isDefaultPrevented()` method.

#### defaultPrevented?

`boolean`

#### isDefaultPrevented()?

() => `boolean`

##### Returns

`boolean`

## Returns

`boolean`

`true` when `defaultPrevented` is `true` or `isDefaultPrevented()` returns `true`.
