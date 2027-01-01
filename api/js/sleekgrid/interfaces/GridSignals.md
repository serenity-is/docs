[@serenity-is/sleekgrid](../README.md) / GridSignals

# Interface: GridSignals

Defined in: [src/core/grid-signals.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/grid-signals.ts)

Reactive signals surface for the grid's chrome and pinning state.
Backed by `@serenity-is/domwise` signals and used internally by the grid
and layout engine to drive visibility and pinning.

## Properties

### frozenBottomRows

> `readonly` **frozenBottomRows**: `Signal`\<`number`\>

Number of rows frozen at the bottom of the viewport.

***

### frozenTopRows

> `readonly` **frozenTopRows**: `Signal`\<`number`\>

Number of rows frozen at the top of the viewport.

***

### hideColumnHeader

> `readonly` **hideColumnHeader**: `Computed`\<`boolean`\>

Inverse of [GridSignals.showColumnHeader](#showcolumnheader); `true` when the header is hidden.

***

### hideFooterRow

> `readonly` **hideFooterRow**: `Computed`\<`boolean`\>

Inverse of [GridSignals.showFooterRow](#showfooterrow).

***

### hideHeaderRow

> `readonly` **hideHeaderRow**: `Computed`\<`boolean`\>

Inverse of [GridSignals.showHeaderRow](#showheaderrow).

***

### hideTopPanel

> `readonly` **hideTopPanel**: `Computed`\<`boolean`\>

Inverse of [GridSignals.showTopPanel](#showtoppanel).

***

### pinnedEndCols

> `readonly` **pinnedEndCols**: `Signal`\<`number`\>

Number of columns pinned to the end (right in LTR, left in RTL) side.

***

### pinnedStartCols

> `readonly` **pinnedStartCols**: `Signal`\<`number`\>

Number of columns pinned to the start (left in LTR, right in RTL) side.

***

### showColumnHeader

> `readonly` **showColumnHeader**: `Signal`\<`boolean`\>

Whether the column header row is visible.

***

### showFooterRow

> `readonly` **showFooterRow**: `Signal`\<`boolean`\>

Whether the footer row is visible.

***

### showHeaderRow

> `readonly` **showHeaderRow**: `Signal`\<`boolean`\>

Whether the header row (filter row) is visible.

***

### showTopPanel

> `readonly` **showTopPanel**: `Signal`\<`boolean`\>

Whether the top panel row is visible.
