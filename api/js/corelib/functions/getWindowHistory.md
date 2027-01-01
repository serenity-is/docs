[@serenity-is/corelib](../README.md) / getWindowHistory

# Function: getWindowHistory()

> **getWindowHistory**(`opt?`): `History`

Defined in: [src/base/services.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/services.ts)

Returns the window history object.
Applications should use the history through this function instead of referencing
`window.history` directly, so tests can replace it, e.g. to make `back()` take
effect at once, as jsdom runs it asynchronously.

## Parameters

### opt?

`object`

pass `{ top: true }` to get the top window's history.

#### top?

`boolean`

## Returns

`History`

The requested History.
