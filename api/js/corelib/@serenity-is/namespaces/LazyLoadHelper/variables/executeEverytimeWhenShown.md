[@serenity-is/corelib](../../../../README.md) / [LazyLoadHelper](../README.md) / executeEverytimeWhenShown

# Variable: executeEverytimeWhenShown()

> `const` **executeEverytimeWhenShown**: (`el`, `callback`, `callNowIfVisible`) => `number` \| `null` = `executeEverytimeWhenVisible`

Defined in: [src/ui/helpers/lazyloadhelper.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/lazyloadhelper.ts)

Executes the given callback every time the element becomes visible.

Executes a callback every time the element becomes visible.
Unlike [executeOnceWhenVisible](../../../../functions/executeOnceWhenVisible.md), the registration persists and fires on each hidden-to-visible transition.

## Parameters

### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like collection (first element is used).

### callback

`Function`

Function to invoke each time the element is shown.

### callNowIfVisible

`boolean`

When `true` and the element is already visible, invokes the callback immediately before registering.

## Returns

`number` \| `null`

The [LayoutTimer](../../LayoutTimer/README.md) registration key, or `null` if the element is missing.
[DEPRECATED] Prefer `IntersectionObserver` / `ResizeObserver`. Kept for legacy `triggerLayoutOnShow` compatibility.
