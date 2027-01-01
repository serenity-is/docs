[@serenity-is/corelib](../README.md) / executeOnceWhenVisible

# Function: executeOnceWhenVisible()

> **executeOnceWhenVisible**(`el`, `callback`): `number` \| `null`

Defined in: [src/compat/layouttimer.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layouttimer.ts)

Executes a callback once when the element becomes visible.
If the element is already visible (positive `offsetWidth` / `offsetHeight`), the callback is invoked immediately and `null` is returned.
Otherwise registers via [LayoutTimer.onShown](../@serenity-is/namespaces/LayoutTimer/functions/onShown.md) and auto-unregisters after the first fire.

## Parameters

### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like collection (first element is used).

### callback

`Function`

Function to invoke when visible.

## Returns

`number` \| `null`

The [LayoutTimer](../@serenity-is/namespaces/LayoutTimer/README.md) registration key, or `null` if already visible / element missing.
[DEPRECATED] Prefer `IntersectionObserver` or `ResizeObserver`. Kept for legacy `triggerLayoutOnShow` compatibility.
