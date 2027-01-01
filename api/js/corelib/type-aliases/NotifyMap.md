[@serenity-is/corelib](../README.md) / NotifyMap

# Type Alias: NotifyMap

> **NotifyMap** = `object`

Defined in: [src/base/toastr2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/toastr2.tsx)

Internal descriptor for a toast notification passed to [Toastr.notify](../classes/Toastr.md).

## Properties

### iconClass

> **iconClass**: `string`

CSS class for the toast icon corresponding to the type.

***

### message?

> `optional` **message**: [`RenderableContent`](RenderableContent.md)

Optional message content for the toast.

***

### title?

> `optional` **title**: [`RenderableContent`](RenderableContent.md)

Optional title content for the toast.

***

### type

> **type**: `string`

Toast type key (`"success"` | `"info"` | `"warning"` | `"error"`).
