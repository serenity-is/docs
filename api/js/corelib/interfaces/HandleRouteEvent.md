[@serenity-is/corelib](../README.md) / HandleRouteEvent

# Interface: HandleRouteEvent

Defined in: [src/compat/router.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/router.ts)

Event payload for the `handleroute` event dispatched by [ClassicRouter](../classes/ClassicRouter.md).
Extends the native Event with parsed hash-route information.

## Extends

- `Event`

## Properties

### index

> **index**: `number`

Zero-based index of [route](#route) within [parts](#parts).

***

### isInitial

> **isInitial**: `boolean`

`true` during the initial few resolves after page load; may affect handler behavior.

***

### parts

> **parts**: `string`[]

All route parts split by `"/+/"` from the full hash.

***

### route

> **route**: `string`

The route segment being handled for the current index (e.g., `"new"` or `"edit/5"`).
