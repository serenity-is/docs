[@serenity-is/corelib](../../../../README.md) / [Fluent](../README.md) / toClassName

# Function: toClassName()

> **toClassName**(`value`): `string`

Defined in: [src/base/fluent.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/fluent.ts)

Normalizes a class value (string, boolean flag, or nested array) to a space-separated class string.

## Parameters

### value

`string` \| `boolean` \| (`string` \| `boolean`)[]

Value to normalize. Non-string primitives are stringified; booleans and `null` / `undefined` yield `""`; arrays are recursively flattened and falsy entries dropped.

## Returns

`string`

The concatenated class string (may be empty).
