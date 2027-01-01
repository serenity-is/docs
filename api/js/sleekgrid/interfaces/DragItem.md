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

> **dragHandle**: `HTMLElement` \| `null`

Element on which the drag gesture started.

***

### dragSource

> **dragSource**: `HTMLElement` \| `Document` \| `null`

Element or document that the draggable was bound to.

***

### dragTarget

> **dragTarget**: `HTMLElement`

Current DOM element under the pointer during the drag.

## Inherited Members

From [`DragPosition`](DragPosition.md): [`range`](DragPosition.md#range), [`startX`](DragPosition.md#startx), [`startY`](DragPosition.md#starty)
