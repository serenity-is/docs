[@serenity-is/sleekgrid](../README.md) / DragItem

# Interface: DragItem

Defined in: [src/core/draggable.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/draggable.ts)

Full drag-state payload passed to drag callbacks; extends [DragPosition](DragPosition.md)
with live deltas and DOM references.

## Extends

- [`DragPosition`](DragPosition.md)

## Properties

### cancelled?

> `optional` **cancelled**: `boolean`

Whether the drag ended without a drop, e.g. as the browser scrolls the page with the touch. Only clean up in
`onDragEnd` then.

***

### deltaX

> **deltaX**: `number`

Horizontal delta in pixels since drag start.

***

### deltaY

> **deltaY**: `number`

Vertical delta in pixels since drag start.

***

### dragHandle

> **dragHandle**: `HTMLElement`

Element on which the drag gesture started.

***

### dragSource

> **dragSource**: `Document` \| `HTMLElement`

Element or document that the draggable was bound to.

***

### dragTarget

> **dragTarget**: `HTMLElement`

Current DOM element under the pointer during the drag.

***

### range

> **range**: [`DragRange`](DragRange.md)

Logical grid range derived from pointer movement, if applicable.

#### Inherited from

[`DragPosition`](DragPosition.md).[`range`](DragPosition.md#range)

***

### startX

> **startX**: `number`

Scroll-adjusted X coordinate where the drag started.

#### Inherited from

[`DragPosition`](DragPosition.md).[`startX`](DragPosition.md#startx)

***

### startY

> **startY**: `number`

Scroll-adjusted Y coordinate where the drag started.

#### Inherited from

[`DragPosition`](DragPosition.md).[`startY`](DragPosition.md#starty)
