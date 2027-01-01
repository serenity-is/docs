[@serenity-is/corelib](../README.md) / windowHooks

# Variable: windowHooks

> `const` **windowHooks**: `object`

Defined in: [src/base/services.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/services.ts)

Overrides for the location and the history that [getWindowLocation](../functions/getWindowLocation.md) and [getWindowHistory](../functions/getWindowHistory.md) return,
e.g. for tests, which replace them so that navigation is recorded instead of done, and the history goes back at
once. Unlike a spy on those functions, a hook also reaches the calls inside corelib itself, e.g. of the router.
A hook that returns `undefined` falls back to the window's own object.

## Properties

### history()

> **history**: (`opt?`) => `History`

Returns the history to use instead of the window's, or `undefined`.

#### Parameters

##### opt?

`object`

###### top?

`boolean`

#### Returns

`History`

***

### location()

> **location**: (`opt?`) => `Location`

Returns the location to use instead of the window's, or `undefined`.

#### Parameters

##### opt?

`object`

###### top?

`boolean`

#### Returns

`Location`
