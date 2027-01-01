[@serenity-is/sleekgrid](../README.md) / CellNavigation

# Interface: CellNavigation

Defined in: [src/core/cellnavigation.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/cellnavigation.ts)

Contract for keyboard / programmatic navigation of the active cell.
Implemented by the grid so that editors, plugins and external code can move
focus without coupling to internal navigation logic.

## Extended by

- [`ISleekGrid`](ISleekGrid.md)

## Methods

### navigate()

> **navigate**(`dir`): `boolean`

Navigate the active cell in the specified direction.

#### Parameters

##### dir

[`CellNavigationDirection`](../type-aliases/CellNavigationDirection.md)

Navigation direction.

#### Returns

`boolean`

Whether navigation resulted in a change of the active cell.

***

### navigateBottom()

> **navigateBottom**(): `void`

Moves the active cell to the last row of the data set.

#### Returns

`void`

***

### navigateDown()

> **navigateDown**(): `boolean`

Moves the active cell one row down.

#### Returns

`boolean`

`true` if the active cell changed, `false` if already at the bottom or blocked.

***

### navigateLeft()

> **navigateLeft**(): `boolean`

Moves the active cell one column to the left.

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigateNext()

> **navigateNext**(): `boolean`

Moves the active cell to the next focusable cell (row-major order, wrapping rows).

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigatePageDown()

> **navigatePageDown**(): `void`

Scrolls one page down and moves the active cell accordingly.

#### Returns

`void`

***

### navigatePageUp()

> **navigatePageUp**(): `void`

Scrolls one page up and moves the active cell accordingly.

#### Returns

`void`

***

### navigatePrev()

> **navigatePrev**(): `boolean`

Moves the active cell to the previous focusable cell (reverse row-major order).

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigateRight()

> **navigateRight**(): `boolean`

Moves the active cell one column to the right.

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigateRowEnd()

> **navigateRowEnd**(): `boolean`

Moves the active cell to the last cell of the current row.

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigateRowStart()

> **navigateRowStart**(): `boolean`

Moves the active cell to the first cell of the current row.

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigateTop()

> **navigateTop**(): `void`

Moves the active cell to the first row of the data set.

#### Returns

`void`

***

### navigateToRow()

> **navigateToRow**(`row`): `boolean`

Moves the active cell to the specified row, keeping the current column if possible.

#### Parameters

##### row

`number`

Zero-based row index to navigate to.

#### Returns

`boolean`

`true` if the active cell changed.

***

### navigateUp()

> **navigateUp**(): `boolean`

Moves the active cell one row up.

#### Returns

`boolean`

`true` if the active cell changed.
