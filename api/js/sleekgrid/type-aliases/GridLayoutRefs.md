[@serenity-is/sleekgrid](../README.md) / GridLayoutRefs

# Type Alias: GridLayoutRefs

> **GridLayoutRefs** = `object`

Defined in: [src/layouts/layout-refs.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/layouts/layout-refs.tsx)

Aggregated refs for all bands and derived pinning/frozen indices.

## Properties

### config

> **config**: `object`

Writable config inputs; setters trigger [createGridSignalsAndRefs](createGridSignalsAndRefs.md) recalculation.

#### colCount?

> `optional` **colCount**: `number`

Total column count driving index calculations.

#### dataLength?

> `optional` **dataLength**: `number`

Total data row count driving frozen calculations.

#### frozenBottomRows?

> `optional` **frozenBottomRows**: `number`

Desired bottom-frozen row count.

#### frozenLimit?

> `optional` **frozenLimit**: `number` \| `null`

Maximum total frozen rows, or `null` to allow all.

#### frozenTopRows?

> `optional` **frozenTopRows**: `number`

Desired top-frozen row count.

#### pinnedEndCols?

> `optional` **pinnedEndCols**: `number`

Desired end-pinned column count.

#### pinnedLimit?

> `optional` **pinnedLimit**: `number` \| `null`

Maximum total pinned columns, or `null` to allow all.

#### pinnedStartCols?

> `optional` **pinnedStartCols**: `number`

Desired start-pinned column count.

***

### end

> `readonly` **end**: [`GridBandRefs`](../interfaces/GridBandRefs.md)

Band refs for the pinned-end side.

***

### frozenBottomFirst

> `readonly` **frozenBottomFirst**: `number`

First bottom-frozen row index or `Infinity` when none.

***

### frozenBottomRows

> `readonly` **frozenBottomRows**: `number`

Number of bottom-frozen rows.

***

### frozenTopLast

> `readonly` **frozenTopLast**: `number`

Last top-frozen row index or `-Infinity` when none.

***

### frozenTopRows

> `readonly` **frozenTopRows**: `number`

Number of top-frozen rows.

***

### main

> `readonly` **main**: [`GridBandRefs`](../interfaces/GridBandRefs.md)

Band refs for the main (center, scrollable) band.

***

### pinnedEndCols

> `readonly` **pinnedEndCols**: `number`

Number of columns pinned to the end.

***

### pinnedEndFirst

> `readonly` **pinnedEndFirst**: `number`

First pinned-end column index or `Infinity` when none.

***

### pinnedStartCols

> `readonly` **pinnedStartCols**: `number`

Number of columns pinned to the start (derived, bounded by `config`).

***

### pinnedStartLast

> `readonly` **pinnedStartLast**: `number`

Last pinned-start column index or `-Infinity` when none.

***

### start

> `readonly` **start**: [`GridBandRefs`](../interfaces/GridBandRefs.md)

Band refs for the pinned-start side.

***

### topPanel?

> `optional` **topPanel**: `HTMLElement`

Top panel container element, if rendered.
