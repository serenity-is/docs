[@serenity-is/sleekgrid](../README.md) / ViewportInfo

# Interface: ViewportInfo

Defined in: [src/core/viewportinfo.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/viewportinfo.ts)

Computed layout metrics for the grid viewport. Calculated during `computeViewportInfo()`
and used to size canvases, set scroll extents and decide virtualization bounds.

## Properties

### footerRowHeight

> **footerRowHeight**: `number`

Height of the footer row in pixels.

***

### groupingPanelHeight

> **groupingPanelHeight**: `number`

Height of the grouping panel in pixels.

***

### hasHScroll

> **hasHScroll**: `boolean`

Whether a horizontal scrollbar is currently present.

***

### hasVScroll

> **hasVScroll**: `boolean`

Whether a vertical scrollbar is currently present.

***

### headerHeight

> **headerHeight**: `number`

Height of the column header row in pixels.

***

### headerRowHeight

> **headerRowHeight**: `number`

Height of the header-row (filter row) in pixels.

***

### height

> **height**: `number`

Height of the scrollable viewport in pixels.

***

### numVisibleRows

> **numVisibleRows**: `number`

Number of rows estimated to fit in the current viewport (`ceil(height/rowHeight)+1`).

***

### realScrollHeight

> **realScrollHeight**: `number`

Actual scrollable height applied to the canvas (capped for very large data sets).

***

### topPanelHeight

> **topPanelHeight**: `number`

Height of the top panel in pixels.

***

### virtualHeight

> **virtualHeight**: `number`

Total virtual height of all rows (`rowHeight * rowCount`), before capping.

***

### width

> **width**: `number`

Width of the scrollable viewport in pixels.
