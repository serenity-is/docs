[@serenity-is/sleekgrid](../README.md) / ViewRange

# Interface: ViewRange

Defined in: [src/core/viewrange.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/viewrange.ts)

Describes the current view/buffer window that is (or should be) rendered.
Row bounds are view indices; column bounds are pixel offsets into the virtual canvas.

## Properties

### bottom?

> `optional` **bottom**: `number`

Bottom row index of the range (exclusive or inclusive depending on caller; typically exclusive).

***

### leftPx?

> `optional` **leftPx**: `number`

Left pixel offset of the visible buffer window.

***

### rightPx?

> `optional` **rightPx**: `number`

Right pixel offset of the visible buffer window.

***

### top?

> `optional` **top**: `number`

Top row index of the range (inclusive).
