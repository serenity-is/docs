[@serenity-is/sleekgrid](../README.md) / GridBandRefs

# Interface: GridBandRefs

Defined in: [src/layouts/layout-refs.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/layouts/layout-refs.tsx)

DOM and layout state for a single horizontal band (`start`/`main`/`end`).

## Properties

### canvas

> **canvas**: `object`

Canvas elements per vertical pane.

#### body

> **body**: `HTMLElement`

Main body viewport canvas.

#### bottom?

> `optional` **bottom**: `HTMLElement`

Bottom-frozen pane canvas, if enabled.

#### top?

> `optional` **top**: `HTMLElement`

Top-frozen pane canvas, if enabled.

***

### canvasWidth

> **canvasWidth**: `number`

Measured canvas width for this band in pixels.

***

### cellOffset

> `readonly` **cellOffset**: `number`

Column index offset for cells inside this band (e.g. pinned count).

***

### footerRowCols?

> `optional` **footerRowCols**: `HTMLElement`

Footer row column container, if rendered.

***

### headerCols?

> `optional` **headerCols**: `HTMLElement`

Header column container for this band, if rendered.

***

### headerGroups?

> `optional` **headerGroups**: `HTMLElement`

Container of the header rows of the column groups for this band, over the column headers, if rendered.

***

### headerRowCols?

> `optional` **headerRowCols**: `HTMLElement`

Header-row (filter row) column container, if rendered.

***

### key

> **key**: [`BandKey`](../type-aliases/BandKey.md)

Band identifier.
