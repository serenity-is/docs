[@serenity-is/corelib](../README.md) / triggerLayoutOnShow

# Function: ~~triggerLayoutOnShow()~~

> **triggerLayoutOnShow**(`element`): `void`

Defined in: [src/compat/layout.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts)

Triggers a `layout` event each time the element becomes visible.

## Parameters

### element

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like collection (first element is used). No-op if the element is missing.

## Returns

`void`

## Deprecated

Use a CSS layout, or a `ResizeObserver`.
Compat shim for `triggerLayoutOnShow`. Uses [executeEverytimeWhenVisible](executeEverytimeWhenVisible.md) to fire `Fluent.trigger(element, 'layout')` on visibility transitions.
