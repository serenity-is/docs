[@serenity-is/corelib](../../../../README.md) / [Fluent](../README.md) / toggleClass

# Function: toggleClass()

> **toggleClass**(`element`, `value`, `add?`): `void`

Defined in: [src/base/fluent.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/fluent.ts)

Toggles one or more classes on the element.

## Parameters

### element

`Element`

Target element.

### value

`string` \| `boolean` \| (`string` \| `boolean`)[]

Class name(s) to toggle. Falsy entries are ignored.

### add?

`boolean`

When `true`, forces addition; when `false`, forces removal; when omitted, each class is toggled.

## Returns

`void`

`void`.
