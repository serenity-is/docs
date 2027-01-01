[@serenity-is/corelib](../README.md) / ToastContainerOptions

# Type Alias: ToastContainerOptions

> **ToastContainerOptions** = `object`

Defined in: [src/base/toastr2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/toastr2.tsx)

Options that control the toast container element.
Shared by individual toast calls and the global [Toastr](../classes/Toastr.md) defaults.

## Properties

### containerId?

> `optional` **containerId**: `string`

DOM id for the container that holds toasts. Defaults to `"toast-container"`.

***

### positionClass?

> `optional` **positionClass**: `string`

CSS class applied to the container for positioning (e.g. `"toast-top-right"`).

***

### target?

> `optional` **target**: `string`

CSS selector for the parent element the container is appended to. Defaults to `"body"`.
